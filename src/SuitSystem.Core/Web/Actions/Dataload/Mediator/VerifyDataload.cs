using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class VerifyDataload : RequestHandler<VerifyDataload.Request, DataloadPreVerifyModel>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyDataload(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private DataloadPreVerifyModel PreVerify(string fileName, string filterTaxYear, string filterPropertyTypeCode, string filterSubjurisdictionCode, bool ignoreCache)
        {
            if (!ignoreCache)
            {
                var cachedData = _mediator.Send(new TryLoadCachedDataloadPreVerifyData.Request(fileName)).Result;
                if (!(cachedData is null))
                {
                    return cachedData;
                }
            }

            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadPreVerifyModel
                {
                    Alert = Alert.Failure("File '"+fileName+"' not found.")
                };
            }
            var newFileHash = filePath.GetFileHash();
            var existingFileHash = Path.Combine(_mediator.Send(new GetDataloadExistingFilesArchiveFilePath.Request()).Result, fileName).GetFileHash();

            var jsonResultFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, fileName + "." + newFileHash + ".ex" + existingFileHash + ".json");

            var result = new DataloadPreVerifyModel
            {
                FileName = fileName,
                Validation = new ValidationModel
                {
                    Properties = new List<PropertyValidationModel>
                    {
                        new PropertyValidationModel
                        {
                            Property = nameof(DataloadPreVerifyModel.DataloadFileDate),
                            Rules = new RulesModel
                            {
                                MinDate = new DateTime(Core.Constants.Years.MinDateYear, 1, 1),
                                MaxDate = _mediator.CurrentDate().Date
                            }
                        }
                    }
                }
            };

            if (!_mediator.FileExists(filePath))
            {
                result.Alert = Alert.Failure("Could not find file " + fileName);
                return result;
            }

            var jurisdictionCache = _mediator.GetJurisdictionCache();
            Jurisdiction jurisdiction = null;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            try
            {
                var subjurisdictionSums = new Dictionary<string, DataloadPreVerifySubjurisdictionSum>();
                var propertyTypeSums = new Dictionary<string, DataloadPreVerifyPropertyTypeSum>();
                var yearSums = new Dictionary<int, DataloadPreVerifyYearSumModel>();
                var errorMessages = new List<DataloadPreVerifyResultItemModel>();
                var newSumsAndCounts = new DataloadSumsAndCounts { Label = "File" };
                var existingSumsAndCounts = new DataloadSumsAndCounts { Label = "Existing" };
                var sumsAndCountsLookup = new Dictionary<string, DataloadSumsAndCounts>
                {
                    { "File", newSumsAndCounts },
                    { "Existing", existingSumsAndCounts }
                };
                result.SumsAndCounts = new List<DataloadSumsAndCounts>
                {
                    existingSumsAndCounts,
                    newSumsAndCounts
                };

                DataloadAccountTaxRecord fileItem = null;
                foreach (var pair in StreamFromNewAndExistingFiles(fileName, dataloadDirectory))
                {
                    if (jurisdiction is null)
                    {
                        jurisdiction = jurisdictionCache.TryGet((pair.FromNewFile ?? pair.FromOldFile).JurisdictionCode);
                        result.DataloadFileDate = DateTime.TryParse(pair.FromNewFile?.FileDate, out var d) ? d : _mediator.CurrentDateTime();
                        if (!(jurisdiction is null))
                        {
                            result.JurisdictionId = jurisdiction.Id;
                            result.JurisdictionContractSortName = jurisdiction.ContractSortName;
                            result.DataloadFileName = jurisdiction.Key.PadRight(6, '0') + result.DataloadFileDate.Year % 10;
                        }
                        else
                        {
                            jurisdiction = new Jurisdiction { JurisdictionCode = "L2387" };
                        }
                    }

                    if (filterTaxYear is null && filterPropertyTypeCode is null && filterSubjurisdictionCode is null)
                    {
                        UpdateErrorMessages(pair, errorMessages);
                    }

                    if (filterTaxYear is null && filterPropertyTypeCode is null && filterSubjurisdictionCode is null)
                    {
                        UpdateSumsAndCounts(pair, sumsAndCountsLookup);
                    }

                    if (filterTaxYear is null && filterPropertyTypeCode is null)
                    {
                        UpdateSubjurisdictionSums(pair, subjurisdictionSums, jurisdiction);
                    }

                    if (filterTaxYear is null && filterSubjurisdictionCode is null)
                    {
                        UpdatePropertyTypeSums(pair, propertyTypeSums, jurisdiction);
                    }

                    if (filterPropertyTypeCode is null && filterSubjurisdictionCode is null)
                    {
                        UpdateYearSums(pair, yearSums, jurisdiction);
                    }

                    if (!(pair.FromNewFile is null))
                    {
                        fileItem = pair.FromNewFile;
                    }
                }

                if (!(fileItem is null))
                {
                    result.MostRecentDataloadFileName = ((jurisdiction.DataLoadFileName?.Trim() ?? "") + "/" + (jurisdiction.OneOffDataLoadFileName?.Trim() ?? "")).Trim('/');
                    // ReSharper disable once PossibleNullReferenceException
                    // ReSharper disable once PossibleInvalidOperationException
                    result.MostRecentDataloadFileDate = (jurisdiction.DataLoadFileDate ?? jurisdiction.OneOffDataLoadFileDate) is null ? "" : (jurisdiction.DataLoadFileDate ?? jurisdiction.OneOffDataLoadFileDate).Value.ToString("d");

                    AddSubjurisdictionNames(subjurisdictionSums, subjurisdictionCache, errorMessages, jurisdiction);
                    GetPropertyTypeNames(propertyTypeSums);

                    foreach (var value in subjurisdictionSums.Values)
                    {
                        result.TotalBaseTaxDecimal += value.TotalBaseTaxDecimal;
                        result.TotalMaintenanceOperationsTaxDecimal += value.TotalMaintenanceOperationsTaxDecimal;
                        result.TotalInterestSinkingTaxDecimal += value.TotalInterestSinkingTaxDecimal;

                        result.TotalExistingBaseTaxDecimal += value.TotalExistingBaseTaxDecimal;
                        result.TotalExistingMaintenanceOperationsTaxDecimal += value.TotalExistingMaintenanceOperationsTaxDecimal;
                        result.TotalExistingInterestSinkingTaxDecimal += value.TotalExistingInterestSinkingTaxDecimal;
                    }

                    result.SumsByYear = yearSums.Values.OrderByDescending(x => x.TaxYear).ToList();

                    newSumsAndCounts.NewAccounts = newSumsAndCounts.Accounts.Where(x => !existingSumsAndCounts.Accounts.Contains(x)).ToHashSet();
                }

                result.PreVerifyErrorMessages = errorMessages
                    .GroupBy(x => new
                    {
                        x.AccountNumber,
                        x.Severity
                    })
                    .Select(x =>
                    {
                        var first = x.First();
                        return new DataloadPreVerifyResultItemModel
                        {
                            Message = CombineErrorMessages(x.Select(y => y.Message).ToList()),
                            Severity = first.Severity,
                            AccountNumber = first.AccountNumber
                        };
                    })
                    .OrderBy(x => x.AccountNumber)
                    .ToList();

                result.SubjurisdictionSums = subjurisdictionSums.Values.OrderBy(x => x.SubjurisdictionCode).ToList();
                result.PropertyTypeSums = propertyTypeSums.Values.OrderBy(x => x.PropertyTypeDescription).ToList();
            }
            catch (Exception e)
            {
                result.Alert = Alert.Failure(e.Message, 500);
                aeridyAndDevLogger.Error(fileName + " failed pre-verify.", e);
                return result;
            }

            result.Alert = result.PreVerifyErrorMessages.Any() ? Alert.Warning("Pre-verify found some potential issues.", 422) : Alert.Success("Pre-verify found no issues.");

            result.AllowLoad = result.PreVerifyErrorMessages.All(x => x.Severity != "Error");

            CalculateSumsAndMinimizeTaxRecords(result);
            result.YearsInFile = result.SumsAndCounts.Last().TaxYearRange;

            Serialize(result, jsonResultFilePath);
            return result;
        }

        private static string CombineErrorMessages(List<string> messages)
        {
            messages = messages.OrderBy(x => x).ToList();
            var owners = messages
                .Where(x => x.Contains(GetDataloadTaxRecordsFromMapoutFile.TwoOwnersHaveTheSameAccountNumberMessage))
                .SelectMany(x => x
                    .Replace(GetDataloadTaxRecordsFromMapoutFile.TwoOwnersHaveTheSameAccountNumberMessage, "")
                    .Split(new[] { GetDataloadTaxRecordsFromMapoutFile.TwoOwnersVs }, StringSplitOptions.RemoveEmptyEntries)
                )
                .Select(x => x.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            var ownerMessage = "The following owners have the same account number: " + string.Join(", ", owners);
            messages = messages
                .Where(x => !x.Contains(GetDataloadTaxRecordsFromMapoutFile.TwoOwnersHaveTheSameAccountNumberMessage))
                .Distinct()
                .ToList();
            if (owners.Any())
            {
                messages.Add(ownerMessage);
            }

            return messages.OrderBy(x => x).Join(" (AND) ");
        }

        private static void CalculateSumsAndMinimizeTaxRecords(DataloadPreVerifyModel result)
        {
            if (!(result.SumsAndCounts is null))
            {
                foreach (var sum in result.SumsAndCounts)
                {
                    sum.NumAccounts = sum.Accounts.Count;
                    sum.NumBankruptcies = sum.Bankruptcies.Count;
                    sum.NumOwners = sum.Owners.Count;
                    sum.NumSuits = sum.Suits.Count;
                }
            }

            if (!(result.SubjurisdictionSums is null))
            {
                foreach (var sum in result.SubjurisdictionSums)
                {
                    sum.TotalLegalDescriptions = sum.TaxRecords.Values.Select(x => (x.Legal ?? "") + (x.ExistingLegal ?? "")).Distinct().Count();
                    sum.TotalOwners = sum.TaxRecords.Values.Select(x => (x.Owner ?? "") + (x.ExistingOwner ?? "")).Distinct().Count();
                    sum.TotalTaxRecords = sum.TaxRecords.Count;
                    sum.TaxRecords = sum.TaxRecordsWhereBaseTaxChanged
                        .Concat(sum.TaxRecordsWhereLegalDescriptionChanged)
                        .Concat(sum.TaxRecordsWhereOwnerChanged)
                        .GroupBy(x => x.AccountNumber + "|" + x.SubjurisdictionCode + "|" + x.TaxYear)
                        .ToDictionary(x => x.Key, x => x.First());
                }
            }

            if (!(result.PropertyTypeSums is null))
            {
                foreach (var sum in result.PropertyTypeSums)
                {
                    sum.TotalLegalDescriptions = sum.TaxRecords.Values.Select(x => (x.Legal ?? "") + (x.ExistingLegal ?? "")).Distinct().Count();
                    sum.TotalOwners = sum.TaxRecords.Values.Select(x => (x.Owner ?? "") + (x.ExistingOwner ?? "")).Distinct().Count();
                    sum.TotalTaxRecords = sum.TaxRecords.Count;

                    sum.TaxRecords = sum.TaxRecordsWhereBaseTaxChanged
                        .Concat(sum.TaxRecordsWhereLegalDescriptionChanged)
                        .Concat(sum.TaxRecordsWhereOwnerChanged)
                        .GroupBy(x => x.AccountNumber + "|" + x.SubjurisdictionCode + "|" + x.TaxYear)
                        .ToDictionary(x => x.Key, x => x.First());
                }
            }

            if (!(result.SumsByYear is null))
            {
                foreach (var sum in result.SumsByYear)
                {
                    sum.TotalLegalDescriptions = sum.TaxRecords.Values.Select(x => (x.Legal ?? "") + (x.ExistingLegal ?? "")).Distinct().Count();
                    sum.TotalOwners = sum.TaxRecords.Values.Select(x => (x.Owner ?? "") + (x.ExistingOwner ?? "")).Distinct().Count();
                    sum.TotalTaxRecords = sum.TaxRecords.Count;
                    sum.NewTaxRecords = sum.TaxRecords.Values.Where(x => x.EnterprisePropertyAccountId is null && x.FileLineIds.Count > 0).ToList();
                    sum.TaxRecords = sum.TaxRecordsWhereBaseTaxChanged
                        .Concat(sum.TaxRecordsWhereLegalDescriptionChanged)
                        .Concat(sum.TaxRecordsWhereOwnerChanged)
                        .GroupBy(x => x.AccountNumber + "|" + x.SubjurisdictionCode + "|" + x.TaxYear)
                        .ToDictionary(x => x.Key, x => x.First());
                }
            }
        }

        private void Serialize(DataloadPreVerifyModel result, string jsonResultFilePath)
        {
            JsonReaderWriter.SerializeToFile(result, jsonResultFilePath);
            DeleteFileAsync.QueueDeletionAndDeletePreviouslyQueued(jsonResultFilePath, _mediator.CurrentUser().LoginName, _mediator.CurrentDateTime().AddMinutes(30), _ravenDbMessageRepository, _mediator);
        }

        private IEnumerable<TaxRecordPair> StreamFromNewAndExistingFiles(string fileName, string directory)
        {
            var newFilePath = Path.Combine(directory, fileName);
            DataloadAccountTaxRecord first = null;
            foreach (var record in _mediator.Send(new GetDataloadTaxRecordsFromMapoutFile.Request(_mediator.Send(new ReadFromMapoutFile.Request(newFilePath)).Result, newFilePath)).Result)
            {
                if (first is null)
                {
                    first = record;
                }

                yield return new TaxRecordPair
                {
                    FromNewFile = record
                };
            }

            if (!(first is null))
            {
                var jurisdictionCode = first.JurisdictionCode;
                var oldFilePath = Path.Combine(_mediator.Send(new GetDataloadExistingFilesArchiveFilePath.Request()).Result, "mapout" + jurisdictionCode + ".txt");
                if (_mediator.FileExists(oldFilePath))
                {
                    foreach (var record in _mediator.Send(new GetDataloadTaxRecordsFromMapoutFile.Request(_mediator.Send(new ReadFromMapoutFile.Request(oldFilePath)).Result, oldFilePath)).Result)
                    {
                        yield return new TaxRecordPair
                        {
                            FromOldFile = record
                        };
                    }
                }
            }
        }

        private static void UpdateYearSums(TaxRecordPair pair, IDictionary<int, DataloadPreVerifyYearSumModel> yearSums, Jurisdiction jurisdiction)
        {
            var taxYear = (pair.FromNewFile ?? pair.FromOldFile).TaxYear;
            if (!int.TryParse(taxYear, out var taxYearInt))
            {
                return; // only happens with a bad line
            }

            if (!yearSums.TryGetValue(taxYearInt, out var sum))
            {
                sum = new DataloadPreVerifyYearSumModel
                {
                    TaxYear = taxYear
                };
                yearSums.Add(taxYearInt, sum);
            }

            if (!(pair.FromNewFile is null))
            {
                var account = pair.FromNewFile;

                sum.TotalBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    sum.TotalMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    sum.TotalInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            if (!(pair.FromOldFile is null))
            {
                var account = pair.FromOldFile;
                sum.TotalExistingBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    sum.TotalExistingMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    sum.TotalExistingInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            UpdateTaxRecordModelInfo(pair, sum, jurisdiction);
        }

        private static string GetOwner(DataloadAccountTaxRecord account)
        {
            var address = GetAddress(account);
            return GetOwner(account, address);
        }

        private static void UpdateSumsAndCounts(TaxRecordPair pair, IReadOnlyDictionary<string, DataloadSumsAndCounts> sumsAndCounts)
        {
            if (!(pair.FromNewFile is null))
            {
                var account = pair.FromNewFile;
                var address = GetAddress(account);
                var newSumsAndCounts = sumsAndCounts["File"];
                newSumsAndCounts.Addresses.Add(address.ToLower());
                newSumsAndCounts.Owners.Add(GetOwner(account, address).ToLower());
                newSumsAndCounts.Accounts.Add(account.AccountNumber);
                if (!account.CauseNumber.IsNullOrEmpty(true))
                {
                    newSumsAndCounts.Suits.Add(account.CauseNumber);
                }

                if (!account.Bankruptcy.IsNullOrEmpty(true))
                {
                    newSumsAndCounts.Bankruptcies.Add(account.Bankruptcy);
                }

                newSumsAndCounts.TaxYears.Add(account.TaxYear);
                newSumsAndCounts.NumTaxRecords++;
                newSumsAndCounts.TotalBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    newSumsAndCounts.TotalMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    newSumsAndCounts.TotalInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            if (!(pair.FromOldFile is null))
            {
                var account = pair.FromOldFile;
                var address = GetAddress(account);
                var existingSumsAndCounts = sumsAndCounts["Existing"];
                existingSumsAndCounts.Addresses.Add(address.ToLower());
                existingSumsAndCounts.Owners.Add(GetOwner(account, address).ToLower());
                existingSumsAndCounts.Accounts.Add(account.AccountNumber);
                if (!account.CauseNumber.IsNullOrEmpty(true))
                {
                    existingSumsAndCounts.Suits.Add(account.CauseNumber);
                }

                if (!account.Bankruptcy.IsNullOrEmpty(true))
                {
                    existingSumsAndCounts.Bankruptcies.Add(account.Bankruptcy);
                }

                existingSumsAndCounts.TaxYears.Add(account.TaxYear);

                existingSumsAndCounts.NumTaxRecords++;
                existingSumsAndCounts.TotalBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    existingSumsAndCounts.TotalMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    existingSumsAndCounts.TotalInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }
        }

        private static string GetOwner(DataloadAccountTaxRecord account, string address)
        {
            return GetOwnerName(account) + "|" + address;
        }

        private static string GetOwnerName(DataloadAccountTaxRecord account)
        {
            return ((account.Name1 ?? "") + "-#-" + (account.Name2 ?? "")).Trim();
        }

        private static string GetAddress(DataloadAccountTaxRecord account)
        {
            return account.MailingStreet + "|" + account.MailingCity + "|" + account.MailingState + "|" + account.MailingZipCode;
        }

        private static void UpdateErrorMessages(TaxRecordPair pair, List<DataloadPreVerifyResultItemModel> errorMessages)
        {
            if (pair.FromNewFile is null)
            {
                return;
            }

            var account = pair.FromNewFile;
            if (!account.ErrorMessages.Any())
            {
                return;
            }

            errorMessages.AddRange(account.ErrorMessages.Select(GetDataloadPreVerifyResultItemModel));
        }

        private static DataloadPreVerifyResultItemModel GetDataloadPreVerifyResultItemModel(DataloadErrorMessage x)
        {
            return new DataloadPreVerifyResultItemModel
            {
                AccountNumber = x.AccountNumber, // use original account number
                Severity = x.Severity,
                Message = x.Description
            };
        }

        private static void GetPropertyTypeNames(Dictionary<string, DataloadPreVerifyPropertyTypeSum> sums)
        {
            foreach (var value in sums.Values)
            {
                var propertyAccountType = PropertyAccountType.GetFor(value.PropertyTypeCode);
                value.PropertyTypeDescription = !(propertyAccountType is null) ? propertyAccountType.Description : "";
            }
        }

        private static void AddSubjurisdictionNames(Dictionary<string, DataloadPreVerifySubjurisdictionSum> sums, SubjurisdictionCache subjurisdictionCache, ICollection<DataloadPreVerifyResultItemModel> errorMessages, Jurisdiction jurisdiction)
        {
            foreach (var value in sums.Values)
            {
                var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdiction.JurisdictionCode, value.SubjurisdictionCode);
                var subjurisdiction = subjurisdictionCache.TryGet(subjurisdictionKey);
                string subjurisdictionName;
                if (!(subjurisdiction is null))
                {
                    subjurisdictionName = subjurisdiction.ContractSortName;
                }
                else
                {
                    var message = "Unknown subjurisdiction code '" + value.SubjurisdictionCode + "'";
                    if (errorMessages.All(x => x.Message != message))
                    {
                        errorMessages.Add(new DataloadPreVerifyResultItemModel
                        {
                            Message = message,
                            Severity = "Error"
                        });
                    }

                    subjurisdictionName = "*** Unknown subjurisdiction code ***";
                }

                value.SubjurisdictionName = subjurisdictionName;
            }
        }

        private static void UpdatePropertyTypeSums(TaxRecordPair pair, IDictionary<string, DataloadPreVerifyPropertyTypeSum> sums, Jurisdiction jurisdiction)
        {
            var keyAccount = pair.FromNewFile ?? pair.FromOldFile;
            var propertyAccountType = PropertyAccountType.GetFor(keyAccount.PropertyType);
            var dataloadFileCode = !(propertyAccountType is null) ? propertyAccountType.DataloadFileCode : keyAccount.PropertyType;
            if (!sums.TryGetValue(dataloadFileCode, out var sum))
            {
                sum = new DataloadPreVerifyPropertyTypeSum
                {
                    PropertyTypeCode = dataloadFileCode
                };
                sums.Add(dataloadFileCode, sum);
            }

            if (!(pair.FromNewFile is null))
            {
                var account = pair.FromNewFile;

                sum.TotalBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    sum.TotalMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    sum.TotalInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            if (!(pair.FromOldFile is null))
            {
                var account = pair.FromOldFile;
                sum.TotalExistingBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    sum.TotalExistingMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    sum.TotalExistingInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            UpdateTaxRecordModelInfo(pair, sum, jurisdiction);
        }

        private static void UpdateSubjurisdictionSums(TaxRecordPair pair, IDictionary<string, DataloadPreVerifySubjurisdictionSum> sums, Jurisdiction jurisdiction)
        {
            var keyAccount = pair.FromNewFile ?? pair.FromOldFile;

            if (!sums.TryGetValue(keyAccount.SubjurisdictionCode, out var sum))
            {
                sum = new DataloadPreVerifySubjurisdictionSum
                {
                    SubjurisdictionCode = keyAccount.SubjurisdictionCode
                };
                sums.Add(keyAccount.SubjurisdictionCode, sum);
            }

            if (!(pair.FromNewFile is null))
            {
                var account = pair.FromNewFile;
                sum.TotalBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    sum.TotalMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    sum.TotalInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            if (!(pair.FromOldFile is null))
            {
                var account = pair.FromOldFile;
                sum.TotalExistingBaseTaxDecimal += account.BaseTax;
                if (!(account.MaintenanceOperationsTax is null))
                {
                    sum.TotalExistingMaintenanceOperationsTaxDecimal += account.MaintenanceOperationsTax.Value;
                }

                if (!(account.InterestSinkingTax is null))
                {
                    sum.TotalExistingInterestSinkingTaxDecimal += account.InterestSinkingTax.Value;
                }
            }

            UpdateTaxRecordModelInfo(pair, sum, jurisdiction);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void UpdateTaxRecordModelInfo(TaxRecordPair pair, IHaveTaxRecordModels sum, Jurisdiction jurisdiction)
        {
            var keyAccount = pair.FromNewFile ?? pair.FromOldFile;

            var taxRecordKey = keyAccount.AccountNumber + "|" + keyAccount.SubjurisdictionCode + "|" + keyAccount.TaxYear;
            if (!sum.TaxRecords.TryGetValue(taxRecordKey, out var tax))
            {
                tax = new DataloadPreVerifyTaxRecordModel();
                sum.TaxRecords.Add(taxRecordKey, tax);
            }

            if (!(pair.FromNewFile is null))
            {
                var account = pair.FromNewFile;
                if (tax.BaseTax == 0)
                {
                    tax.Owner = GetOwner(account);
                    tax.Legal = account.LegalDescription is null ? "" : account.LegalDescription.Trim();
                    tax.AccountNumber = account.AccountNumber;
                    tax.SubjurisdictionCode = account.SubjurisdictionCode;
                    tax.TaxYear = account.TaxYear;
                }

                tax.BaseTax += account.BaseTax;
                tax.FileLineIds.Add(account.FileLineId);
            }

            if (!(pair.FromOldFile is null))
            {
                var account = pair.FromOldFile;

                if (tax.ExistingBaseTax == 0)
                {
                    tax.ExistingOwner = GetOwner(account);
                    tax.ExistingLegal = account.LegalDescription is null ? "" : account.LegalDescription.Trim();
                    tax.EnterprisePropertyAccountId = new EnterprisePropertyAccountId(jurisdiction.Key, keyAccount.AccountNumber).ToString();
                }

                tax.ExistingBaseTax += account.BaseTax;
            }
        }

        protected override DataloadPreVerifyModel Handle(Request request)
        {
            return PreVerify(request.FileName, request.TaxYear, request.PropertyTypeCode, request.SubjurisdictionCode, request.IgnoreCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPreVerifyModel>
        {
            public Request(string fileName, string taxYear = null, string propertyTypeCode = null, string subjurisdictionCode = null, bool ignoreCache = false)
            {
                FileName = fileName;
                TaxYear = taxYear;
                PropertyTypeCode = propertyTypeCode;
                SubjurisdictionCode = subjurisdictionCode;
                IgnoreCache = ignoreCache;
            }

            public string FileName { get; }
            public string TaxYear { get; }
            public string PropertyTypeCode { get; }
            public string SubjurisdictionCode { get; }
            public bool IgnoreCache { get; }
        }

        private class TaxRecordPair
        {
            public DataloadAccountTaxRecord FromNewFile { get; set; }
            public DataloadAccountTaxRecord FromOldFile { get; set; }
        }
    }
}