using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.TaxCalculation;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class WriteMassMailReportCsgAccountsFile : RequestHandler<WriteMassMailReportCsgAccountsFile.Request, Tuple<string, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteMassMailReportCsgAccountsFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static Dictionary<string, OwnerTotal> BuildOwnerTotals(Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByAccountAndOwnerEnterpriseIds, int numberOfAccountsPerLetter)
        {
            var ownerTotals = totalDuesByAccountAndOwnerEnterpriseIds
                .GroupBy(x => x.Key.Item2)
                .ToDictionary(x => x.Key,
                    x =>
                    {
                        var item = new OwnerTotal
                        {
                            AccountSequenceNumber = 0,
                            LetterSequenceNumber = 1
                        };
                        var sets = x.InSetsOf(numberOfAccountsPerLetter != 0 ? numberOfAccountsPerLetter : 25).ToArray();
                        item.AccountIndexLookup = new Dictionary<string, int>();
                        foreach (var i in Enumerable.Range(0, sets.Length))
                        {
                            var grp = sets[i];
                            foreach (var account in grp)
                            {
                                item.AccountIndexLookup[account.Key.Item1] = i;
                            }
                        }

                        item.CurrentTotalDue = sets.Select(y => y.Sum(z => z.Value.CurrentMonth.TotalDue)).ToArray();
                        item.NextTotalDue = sets.Select(y => y.Sum(z => z.Value.NextMonth.TotalDue)).ToArray();
                        item.ThirdTotalDue = sets.Select(y => y.Sum(z => z.Value.ThirdMonth.TotalDue)).ToArray();
                        return item;
                    });
            return ownerTotals;
        }

        private IEnumerable<Record> CreateRecords(Jurisdiction jurisdiction, RavenWorkOrder workOrder, IEnumerable<EnterprisePropertyAccount> accounts, IDictionary<string, MassMailLetterSummary> subjurisdictionIdToLetterDetails, DateTime currentDueDate, DateTime nextDueDate, DateTime thirdDueDate, Dictionary<string, OwnerTotal> ownerTotals, Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByAccountEnterpriseId, SubjurisdictionCache subjurisdictionCache, Dictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, bool includeTargetYearInAccountsFile, int targetYear)
        {
            var sources = new SharedState
            {
                EnvelopeNumber = 0,
                PreviousId = 0,
                PreviousOwnerKey = "",
                CurrentDueDate = currentDueDate,
                NextDueDate = nextDueDate,
                ThirdDueDate = thirdDueDate,
                WorkOrder = workOrder,
                SubjurisdictionIdToLetterDetails = subjurisdictionIdToLetterDetails,
                OwnerTotals = ownerTotals,
                TotalDuesByAccountEnterpriseId = totalDuesByAccountEnterpriseId,
                SubjurisdictionCache = subjurisdictionCache,
                AccountSubjurisdictionTotalDues = accountSubjurisdictionTotalDues,
                Mediator = _mediator,
                IncludeTargetYearInAccountsFile = includeTargetYearInAccountsFile,
                TargetYear = targetYear.ToString(),
                LetterNameByEnterprisePropertyAccountId = new Dictionary<string, string>()
            };

            var numberOfAccountsPerLetter = workOrder.NumberOfAccountsPerLetter != 0 ? workOrder.NumberOfAccountsPerLetter : 25;

            var columnsInOrder = MassMailAccountFileColumn.GetAll().OrderBy(y => y.ColumnOrder).ToArray();
            var headers = columnsInOrder.Select(x => x.Key).ToArray();

            var records = accounts
                .OrderBy(x => x.OwnerAddress?.ZipCode)
                .ThenBy(x => x.OwnerAddress?.ZipPlus)
                .ThenBy(x => x.OwnerKey)
                .ThenBy(x => x.EnterprisePropertyAccountId)
                .GroupBy(x => x.OwnerKey)
                .Select(x => PopulateLetterNameByEnterprisePropertyAccountId(x.ToList(), sources, numberOfAccountsPerLetter))
                .SelectMany(x => x)
                .Select(x =>
                {
                    var objects = columnsInOrder.Select(y => y.GetValue(sources, x)).ToArray();
                    return new Record(objects, headers);
                });
            return records;
        }

        private static IList<EnterprisePropertyAccount> PopulateLetterNameByEnterprisePropertyAccountId(IList<EnterprisePropertyAccount> orderedPropertyAccountsForOwner, SharedState sources, int numberOfAccountsPerLetter)
        {
            if (sources.WorkOrder.LetterName.EmptyToNull() is null)
            {
                // when the Jurisdiction LetterName is null, use: 
                // the names of the subjurisdictions owed by any account on that letter (note, not envelope)
                foreach (var letterGroup in orderedPropertyAccountsForOwner.InSetsOf(numberOfAccountsPerLetter))
                {
                    var subjurisdictions = letterGroup
                        .SelectMany(a => sources.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId])
                        .Select(x => x.SubjurisdictionKey)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Distinct()
                        .Select(subjurisdictionKey => sources.SubjurisdictionCache.Get(subjurisdictionKey))
                        .OrderBy(subjurisdiction => subjurisdiction.DisplayOrderNumber)
                        .Select(subjurisdiction => subjurisdiction.ContractLongName)
                        .ToList();
                    var letterName = subjurisdictions.CombineAsEnglishSentence();
                    foreach (var row in letterGroup)
                    {
                        sources.LetterNameByEnterprisePropertyAccountId.Add(row.EnterprisePropertyAccountId, letterName);
                    }
                }
            }

            return orderedPropertyAccountsForOwner;
        }

        private static string GetSubjurisdictionName(string enterprisePropertyAccountId, SubjurisdictionCache subjurisdictionCache, int index, IDictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, int envelopeNumber, IReadOnlyList<SubjurisdictionTotal> accountSubjurisdictionTotalDues, int letterSequenceNumber, IMediator mediator)
        {
            string subjurisdictionName;
            if (accountSubjurisdictionTotalDues.Count > index)
            {
                var subjurisdictionKey = accountSubjurisdictionTotalDues[index].SubjurisdictionKey;
                var subjurisdiction = subjurisdictionCache.Get(subjurisdictionKey);
                subjurisdictionName = subjurisdiction.ContractLongName;
                if (!subjurisdictionKeyToLetterDetails.TryGetValue(subjurisdictionKey, out var letterDetails))
                {
                    letterDetails = new MassMailLetterSummary
                    {
                        Subjurisdiction = mediator.ToSubjurisdictionModel(subjurisdiction)
                    };
                    subjurisdictionKeyToLetterDetails.Add(subjurisdictionKey, letterDetails);
                }

                letterDetails.EnvelopeNumbers.Add(envelopeNumber);
                letterDetails.LetterNumbers.Add(envelopeNumber * 100 + letterSequenceNumber);
                letterDetails.TotalBaseTax += accountSubjurisdictionTotalDues[index].BaseTax;
                letterDetails.TotalTaxPenaltyAndInterest += accountSubjurisdictionTotalDues[index].CurrentTotalDue;
                letterDetails.EnterprisePropertyAccountIds.Add(enterprisePropertyAccountId);
            }
            else
                subjurisdictionName = "";

            return subjurisdictionName;
        }

        private static string GetSubjurisdictionTotalDue(int index, IReadOnlyList<SubjurisdictionTotal> accountSubjurisdictionTotals)
        {
            return accountSubjurisdictionTotals.Count > index ? accountSubjurisdictionTotals[index].CurrentTotalDue.ToString("F2") : "0.00";
        }

        private Tuple<string, Notification> GenerateReport(DateTime firstMonthCalculationDate, Jurisdiction jurisdiction, string directory, RavenWorkOrder workOrder, IList<EnterprisePropertyAccount> accounts, IDictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, int currentYear, decimal? amountDueRangeFrom, decimal? amountDueRangeTo, bool aggregateTaxDueByOwner, DateTime fileNameDateTime, bool includeTargetYearInAccountsFile)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
            var currentDueDate = firstMonthCalculationDate;
            var nextDueDate = currentDueDate.AddMonths(1);
            var thirdDueDate = nextDueDate.AddMonths(1);
            var accountSubjurisdictionTotalDues = new Dictionary<string, List<SubjurisdictionTotal>>();
            Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByAccountKeyAndOwnerEnterpriseId;
            var accountTotals = GetTotalDuesByAccountAndOwnerEnterpriseIds(accounts, currentDueDate, accountSubjurisdictionTotalDues, workOrder.NumberOfMonths, subjurisdictionCache);

            if (amountDueRangeFrom >= 0 || amountDueRangeTo >= 0)
            {
                if (aggregateTaxDueByOwner)
                {
                    var grouped = accountTotals.GroupBy(x => x.Item1.OwnerKey);
                    var filtered = grouped
                        .Where(x => AccountGroupIsMatch(x, y => amountDueRangeFrom is null || y.Sum(z => z.Item2.CurrentMonth.TotalDue) >= amountDueRangeFrom, y => "Owner current total due " + y.Sum(z => z.Item2.CurrentMonth.TotalDue) + " is less than " + amountDueRangeFrom))
                        .Where(x => AccountGroupIsMatch(x, y => amountDueRangeTo is null || y.Sum(z => z.Item2.CurrentMonth.TotalDue) <= amountDueRangeTo, y => "Owner current total due " + y.Sum(z => z.Item2.CurrentMonth.TotalDue) + " is greater than " + amountDueRangeTo))
                        .SelectMany(x => x)
                        .ToList();

                    totalDuesByAccountKeyAndOwnerEnterpriseId = filtered.ToDictionary(x => new Tuple<string, string>(x.Item1.EnterprisePropertyAccountId, x.Item1.OwnerKey), x => x.Item2);
                    accounts = filtered.Select(x => x.Item1).ToList();
                }
                else
                {
                    var filtered = accountTotals
                        .Where(x => AccountIsMatch(x, y => amountDueRangeFrom is null || y.Item2.CurrentMonth.TotalDue >= amountDueRangeFrom, y => "Account current total due " + y.Item2.CurrentMonth.TotalDue + " is less than " + amountDueRangeFrom))
                        .Where(x => AccountIsMatch(x, y => amountDueRangeTo is null || y.Item2.CurrentMonth.TotalDue <= amountDueRangeTo, y => "Account current total due " + y.Item2.CurrentMonth.TotalDue + " is greater than " + amountDueRangeTo))
                        .ToList();

                    totalDuesByAccountKeyAndOwnerEnterpriseId = filtered.ToDictionary(x => new Tuple<string, string>(x.Item1.EnterprisePropertyAccountId, x.Item1.OwnerKey), x => x.Item2);
                    accounts = filtered.Select(x => x.Item1).ToList();
                }
            }
            else
            {
                totalDuesByAccountKeyAndOwnerEnterpriseId = accountTotals.ToDictionary(x => new Tuple<string, string>(x.Item1.EnterprisePropertyAccountId, x.Item1.OwnerKey), x => x.Item2);
            }

            var ownerTotals = BuildOwnerTotals(totalDuesByAccountKeyAndOwnerEnterpriseId, workOrder.NumberOfAccountsPerLetter);

            return WriteAccountFile(fileNameDateTime, jurisdiction, directory, workOrder, accounts, subjurisdictionKeyToLetterDetails, currentDueDate, nextDueDate, thirdDueDate, ownerTotals, totalDuesByAccountKeyAndOwnerEnterpriseId, subjurisdictionCache, accountSubjurisdictionTotalDues, includeTargetYearInAccountsFile, currentYear);

            bool AccountIsMatch(Tuple<EnterprisePropertyAccount, CalculatedAmounts> accountAmounts, Antlr.Runtime.Misc.Func<Tuple<EnterprisePropertyAccount, CalculatedAmounts>, bool> filterFunction, Antlr.Runtime.Misc.Func<Tuple<EnterprisePropertyAccount, CalculatedAmounts>, string> getEliminationReason)
            {
                if (filterFunction(accountAmounts))
                {
                    return true;
                }

                accountAmounts.Item1.EliminatedBy(getEliminationReason(accountAmounts));
                return false;
            }

            bool AccountGroupIsMatch(IGrouping<string, Tuple<EnterprisePropertyAccount, CalculatedAmounts>> accountGroup, Antlr.Runtime.Misc.Func<IGrouping<string, Tuple<EnterprisePropertyAccount, CalculatedAmounts>>, bool> filterFunction, Antlr.Runtime.Misc.Func<IGrouping<string, Tuple<EnterprisePropertyAccount, CalculatedAmounts>>, string> getEliminationReason)
            {
                if (filterFunction(accountGroup))
                {
                    return true;
                }

                var eliminationReason = getEliminationReason(accountGroup);
                foreach (var accountAmount in accountGroup)
                {
                    accountAmount.Item1.EliminatedBy(eliminationReason);
                }

                return false;
            }
        }

        private IEnumerable<Tuple<EnterprisePropertyAccount, CalculatedAmounts>> GetTotalDuesByAccountAndOwnerEnterpriseIds(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, DateTime currentDueDate, IDictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, int numberOfMonthsToCalculate, SubjurisdictionCache subjurisdictionCache)
        {
            var totalDuesByAccountKeyAndOwnerEnterpriseId = new List<Tuple<EnterprisePropertyAccount, CalculatedAmounts>>();
            CalculationDate currentCalculationDate = currentDueDate;
            var nextCalculationDate = currentCalculationDate.NextMonth;
            var nextDueDate = nextCalculationDate.Date;
            var thirdCalculationDate = nextCalculationDate.NextMonth;
            var thirdDueDate = thirdCalculationDate.Date;

            foreach (var enterprisePropertyAccount in enterprisePropertyAccounts
                         .OrderBy(x => x.OwnerAddress?.ZipCode)
                         .ThenBy(x => x.OwnerAddress?.ZipPlus)
                         .ThenBy(x => x.OwnerKey)
                         .ThenBy(x => x.EnterprisePropertyAccountId))
            {
                var calculatedAmounts = new CalculatedAmounts
                {
                    DueDate = currentDueDate,
                    CurrentMonth =
                    {
                        DueDate = currentDueDate,
                        TotalDue = enterprisePropertyAccount.CurrentTotalDue
                    },
                    NextMonth =
                    {
                        DueDate = nextDueDate,
                        TotalDue = numberOfMonthsToCalculate > 1 ? enterprisePropertyAccount.NextTotalDue : 0
                    },
                    ThirdMonth =
                    {
                        DueDate = thirdDueDate,
                        TotalDue = numberOfMonthsToCalculate > 2 ? enterprisePropertyAccount.ThirdTotalDue : 0
                    }
                };

                enterprisePropertyAccount.TaxRecords = enterprisePropertyAccount.TaxRecords
                    .OrderBy(x => subjurisdictionCache.Get(x.SubjurisdictionKey).DisplayOrderNumber)
                    .ToList();
                {
                    var calculated = CalculateTotalDue(enterprisePropertyAccount, currentCalculationDate, subjurisdictionCache);
                    UpdateTaxRecordTotalDues(enterprisePropertyAccount, calculated);
                    enterprisePropertyAccount.CurrentTotalDue = calculatedAmounts.CurrentMonth.TotalDue = calculated.Sum(x => x.TotalDue);
                }
                AddAccountGroupedSubjurisdictionTotals(accountSubjurisdictionTotalDues, enterprisePropertyAccount, subjurisdictionCache);
                if (numberOfMonthsToCalculate > 1)
                {
                    {
                        var calculated = CalculateTotalDue(enterprisePropertyAccount, nextCalculationDate, subjurisdictionCache);
                        enterprisePropertyAccount.NextTotalDue = calculatedAmounts.NextMonth.TotalDue = calculated.Sum(x => x.TotalDue);
                    }
                    if (numberOfMonthsToCalculate > 2)
                    {
                        var calculated = CalculateTotalDue(enterprisePropertyAccount, thirdCalculationDate, subjurisdictionCache);
                        enterprisePropertyAccount.ThirdTotalDue = calculatedAmounts.ThirdMonth.TotalDue = calculated.Sum(x => x.TotalDue);
                    }
                }

                totalDuesByAccountKeyAndOwnerEnterpriseId.Add(new Tuple<EnterprisePropertyAccount, CalculatedAmounts>(enterprisePropertyAccount, calculatedAmounts));
            }

            return totalDuesByAccountKeyAndOwnerEnterpriseId;
        }

        private static void AddAccountGroupedSubjurisdictionTotals(IDictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, IHavePreservableFields propertyAccount, SubjurisdictionCache subjurisdictionCache)
        {
            var accountSubjurisdictionTotals = propertyAccount.TaxRecords
                .GroupBy(x => x.SubjurisdictionKey)
                .OrderBy(x => subjurisdictionCache.Get(x.Key).DisplayOrderNumber)
                .Select(WriteMassMailReportRenkimAccountsFile.GetSubjurisdictionTotal)
                .ToList();
            accountSubjurisdictionTotalDues.Add(propertyAccount.EnterprisePropertyAccountId, accountSubjurisdictionTotals);
        }

        private static void UpdateTaxRecordTotalDues(IHaveTaxRecords propertyAccount, IEnumerable<CalculatedTaxRecordModel> calculated)
        {
            foreach (var subjurisdictionTotal in calculated)
            {
                var match = propertyAccount.TaxRecords.First(x => x.Key == subjurisdictionTotal.Key);
                match.CurrentTotalDue = subjurisdictionTotal.TotalDue;
            }
        }

        private List<CalculatedTaxRecordModel> CalculateTotalDue(IBTotalsPropertyAccount propertyAccount, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
        {
            var calculated = new List<CalculatedTaxRecordModel>();
            foreach (var taxRecord in propertyAccount.TaxRecords)
            {
                var subjurisdiction = subjurisdictionCache.Get(taxRecord.SubjurisdictionKey);
                var includeSuitFees = !string.IsNullOrEmpty(propertyAccount.GetSuitCauseNumber()) && subjurisdiction.Jurisdiction.IncludeSuitFeesForMassMail;
                var calculatedTaxRecord = _mediator.Send(new CalculateTaxes.Request(taxRecord, includeSuitFees, calculationDate, propertyAccount.GetJudgmentDate(), subjurisdiction, PropertyAccountType.GetFor(propertyAccount.PropertyType))).Result;
                calculated.Add(calculatedTaxRecord);
                calculatedTaxRecord.Key = taxRecord.Key;
            }

            return calculated;
        }

        private Tuple<string, Notification> WriteAccountFile(DateTime fileNameDateTime, Jurisdiction jurisdiction, string directory, RavenWorkOrder workOrder, IEnumerable<EnterprisePropertyAccount> accounts, IDictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, DateTime currentDueDate, DateTime nextDueDate, DateTime thirdDueDate, Dictionary<string, OwnerTotal> ownerTotals, Dictionary<Tuple<string, string>, CalculatedAmounts> totalDuesByEnterprisePropertyAccountId, SubjurisdictionCache subjurisdictionCache, Dictionary<string, List<SubjurisdictionTotal>> accountSubjurisdictionTotalDues, bool includeTargetYearInAccountsFile, int targetYear)
        {
            var records = CreateRecords(jurisdiction, workOrder, accounts, subjurisdictionKeyToLetterDetails, currentDueDate, nextDueDate, thirdDueDate, ownerTotals, totalDuesByEnterprisePropertyAccountId, subjurisdictionCache, accountSubjurisdictionTotalDues, includeTargetYearInAccountsFile, targetYear);

            var fileName = "MassMail_" + jurisdiction.JurisdictionCode + "_" + fileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__Accounts.CSG.txt";
            var filePath = Path.Combine(directory, fileName);
            var notification = _mediator.WritePipeDelimitedFile(records, true, filePath);
            return new Tuple<string, Notification>(filePath, notification);
        }

        protected override Tuple<string, Notification> Handle(Request request)
        {
            return GenerateReport(
                request.FirstMonthCalculationDate,
                request.Jurisdiction,
                request.OutputDirectory,
                request.WorkOrder,
                request.Accounts,
                request.SubjurisdictionKeyToLetterDetails,
                request.CurrentYear,
                request.AmountDueRangeFrom,
                request.AmountDueRangeTo,
                request.AggregateTaxDueByOwner,
                request.FileNameDateTime,
                request.IncludeTargetYearInAccountsFile);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<string, Notification>>
        {
            public Request(DateTime firstMonthCalculationDate, Jurisdiction jurisdiction, string outputDirectory, RavenWorkOrder workOrder, IList<EnterprisePropertyAccount> accounts, Dictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, int currentYear, decimal? amountDueRangeFrom, decimal? amountDueRangeTo, bool aggregateTaxDueByOwner, DateTime fileNameDateTime, bool includeTargetYearInAccountsFile)
            {
                FirstMonthCalculationDate = firstMonthCalculationDate;
                Jurisdiction = jurisdiction;
                OutputDirectory = outputDirectory;
                WorkOrder = workOrder;
                Accounts = accounts;
                SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
                CurrentYear = currentYear;
                AmountDueRangeFrom = amountDueRangeFrom;
                AmountDueRangeTo = amountDueRangeTo;
                AggregateTaxDueByOwner = aggregateTaxDueByOwner;
                FileNameDateTime = fileNameDateTime;
                IncludeTargetYearInAccountsFile = includeTargetYearInAccountsFile;
            }

            public int CurrentYear { get; }
            public DateTime FirstMonthCalculationDate { get; }
            public Jurisdiction Jurisdiction { get; }
            public string OutputDirectory { get; }
            public RavenWorkOrder WorkOrder { get; }
            public IList<EnterprisePropertyAccount> Accounts { get; }
            public Dictionary<string, MassMailLetterSummary> SubjurisdictionKeyToLetterDetails { get; }
            public decimal? AmountDueRangeFrom { get; }
            public decimal? AmountDueRangeTo { get; }
            public bool AggregateTaxDueByOwner { get; }
            public DateTime FileNameDateTime { get; }
            public bool IncludeTargetYearInAccountsFile { get; }
        }

        public class MassMailAccountFileColumn : NamedConstant<MassMailAccountFileColumn>
        {
            public static readonly MassMailAccountFileColumn JurisdictionCode = new MassMailAccountFileColumn("JURISDICTION_CODE", 1, (d, a) => d.WorkOrder.JurisdictionCode);
            public static readonly MassMailAccountFileColumn LetterDate = new MassMailAccountFileColumn("LETTER_DATE", 2, (d, a) => d.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("M/d/yyyy") ?? "");
            public static readonly MassMailAccountFileColumn CutoffDate = new MassMailAccountFileColumn("CUTOFF_DATE", 3, (d, a) => d.WorkOrder.CutOffDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("M/d/yyyy") ?? "");
            public static readonly MassMailAccountFileColumn DeadlineDate = new MassMailAccountFileColumn("DEADLINE_DATE", 4, (d, a) => d.WorkOrder.DeadlineDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("M/d/yyyy") ?? "");
            public static readonly MassMailAccountFileColumn DueDate1 = new MassMailAccountFileColumn("DUE_DATE_01", 5, (d, a) => d.CurrentDueDate.ToString("M/d/yyyy"));
            public static readonly MassMailAccountFileColumn DueDate2 = new MassMailAccountFileColumn("DUE_DATE_02", 6, (d, a) => d.WorkOrder.NumberOfMonths > 1 ? d.NextDueDate.ToString("M/d/yyyy") : "");
            public static readonly MassMailAccountFileColumn DueDate3 = new MassMailAccountFileColumn("DUE_DATE_03", 7, (d, a) => d.WorkOrder.NumberOfMonths > 2 ? d.ThirdDueDate.ToString("M/d/yyyy") : "");
            public static readonly MassMailAccountFileColumn TargetYear = new MassMailAccountFileColumn("TARGET_YEAR", 8, (d, a) => d.IncludeTargetYearInAccountsFile ? d.TargetYear : "");
            public static readonly MassMailAccountFileColumn TemplateName = new MassMailAccountFileColumn("TEMPLATE_NAME", 9, (d, a) => WriteMassMailReportOptionsFile.GetTemplateName(d.WorkOrder.LetterTemplate));
            public static readonly MassMailAccountFileColumn TaxCodeYear = new MassMailAccountFileColumn("TAXCODE_YEAR", 10, (d, a) => d.WorkOrder.TaxCodeYear is null ? "" : d.WorkOrder.TaxCodeYear.ToString());
            public static readonly MassMailAccountFileColumn TaxCodeDate = new MassMailAccountFileColumn("TAXCODE_DATE", 11, (d, a) => d.WorkOrder.TaxCodeDate?.ToString("M/d/yyyy") ?? "");
            public static readonly MassMailAccountFileColumn CorrectionFlag = new MassMailAccountFileColumn("CORRECTION_FLAG", 12, (d, a) => d.WorkOrder.IncludeCorrectionNotice ? "Y" : "N");
            public static readonly MassMailAccountFileColumn PropertyOwnerId = new MassMailAccountFileColumn("PROPERTY_OWNER_ID",
                13,
                (d, a) =>
                {
                    var previousOwnerId = d.PreviousOwnerKey;
                    if (a.OwnerKey != previousOwnerId)
                    {
                        d.PreviousOwnerKey = a.OwnerKey;
                        d.EnvelopeNumber++;
                    }

                    if (a.OwnerKey is null)
                    {
                        return "";
                    }

                    return a.OwnerKey.ToString();
                });
            public static readonly MassMailAccountFileColumn Name1 = new MassMailAccountFileColumn("NAME_1", 14, (d, a) => a.OwnerName);
            public static readonly MassMailAccountFileColumn Name2 = new MassMailAccountFileColumn("NAME_2", 15, (d, a) => a.OwnerAddress?.CareOf);
            public static readonly MassMailAccountFileColumn Street = new MassMailAccountFileColumn("STREET", 16, (d, a) => a.OwnerAddress?.Street ?? "");
            public static readonly MassMailAccountFileColumn City = new MassMailAccountFileColumn("CITY", 17, (d, a) => a.OwnerAddress?.City ?? "");
            public static readonly MassMailAccountFileColumn State = new MassMailAccountFileColumn("STATE", 18, (d, a) => a.OwnerAddress?.State ?? "");
            public static readonly MassMailAccountFileColumn ZipCode = new MassMailAccountFileColumn("ZIPCODE", 19, (d, a) => a.OwnerAddress?.ZipCode ?? "");
            public static readonly MassMailAccountFileColumn ZipPlus = new MassMailAccountFileColumn("ZIPPLUS", 20, (d, a) => a.OwnerAddress?.ZipPlus ?? "");
            public static readonly MassMailAccountFileColumn LegalDescription = new MassMailAccountFileColumn("LEGAL_DESCRIPTION", 21, (d, a) => a.LegalInfo is null ? "" : a.LegalInfo.AddToLegalDescription(a.LegalDescription).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim());
            public static readonly MassMailAccountFileColumn LetterName = new MassMailAccountFileColumn("LETTER_NAME", 22, (d, a) => d.WorkOrder.LetterName.EmptyToNull() ?? d.LetterNameByEnterprisePropertyAccountId[a.EnterprisePropertyAccountId]);
            public static readonly MassMailAccountFileColumn PayName = new MassMailAccountFileColumn("PAY_NAME", 23, (d, a) => d.WorkOrder.PayName.EmptyToNull() ?? d.LetterNameByEnterprisePropertyAccountId[a.EnterprisePropertyAccountId]);
            public static readonly MassMailAccountFileColumn OwnerTotalDue1 = new MassMailAccountFileColumn("OWNER_TOTAL_DUE_01",
                24,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals))
                    {
                        return "";
                    }

                    return ownerTotals.CurrentTotalDue[ownerTotals.AccountIndexLookup[a.EnterprisePropertyAccountId]].ToString("F2");
                });
            public static readonly MassMailAccountFileColumn OwnerTotalDue2 = new MassMailAccountFileColumn("OWNER_TOTAL_DUE_02",
                25,
                (d, a) =>
                {
                    if (d.WorkOrder.NumberOfMonths < 2)
                        return "0.00";
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals))
                    {
                        return "";
                    }

                    return ownerTotals.NextTotalDue[ownerTotals.AccountIndexLookup[a.EnterprisePropertyAccountId]].ToString("F2");
                });
            public static readonly MassMailAccountFileColumn OwnerTotalDue3 = new MassMailAccountFileColumn("OWNER_TOTAL_DUE_03",
                26,
                (d, a) =>
                {
                    if (d.WorkOrder.NumberOfMonths < 3)
                        return "0.00";
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals))
                    {
                        return "";
                    }

                    return ownerTotals.ThirdTotalDue[ownerTotals.AccountIndexLookup[a.EnterprisePropertyAccountId]].ToString("F2");
                });
            public static readonly MassMailAccountFileColumn PropertyAccountId = new MassMailAccountFileColumn("PROPERTY_ACCOUNT_ID", 27, (d, a) => a.EnterprisePropertyAccountId);
            public static readonly MassMailAccountFileColumn AccountNumber = new MassMailAccountFileColumn("ACCOUNT_NUMBER", 28, (d, a) => a.AccountNumber);
            public static readonly MassMailAccountFileColumn GeoNumber = new MassMailAccountFileColumn("GEO_NUMBER", 29, (d, a) => a.GeoNumber);
            public static readonly MassMailAccountFileColumn YearsDue = new MassMailAccountFileColumn("YEARS_DUE", 30, (d, a) => a.TaxRecords.Select(x => x.TaxYear).ToList().GroupNumbersAsText());
            public static readonly MassMailAccountFileColumn AccountSequenceNumber = new MassMailAccountFileColumn("ACCOUNT_SEQUENCE_NUMBER",
                31,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals))
                    {
                        return "";
                    }

                    var sequenceNumber = ownerTotals.AccountSequenceNumber + 1;
                    var numberOfAccountsPerLetter = d.WorkOrder.NumberOfAccountsPerLetter != 0 ? d.WorkOrder.NumberOfAccountsPerLetter : 25;
                    if (sequenceNumber > numberOfAccountsPerLetter)
                    {
                        sequenceNumber = 1;
                        ownerTotals.LetterSequenceNumber++;
                        var numberOfLettersPerEnvelope = d.WorkOrder.NumberOfLettersPerEnvelope != 0 ? d.WorkOrder.NumberOfLettersPerEnvelope : 4;
                        if (ownerTotals.LetterSequenceNumber > numberOfLettersPerEnvelope)
                        {
                            ownerTotals.LetterSequenceNumber = 1;
                            d.EnvelopeNumber++;
                        }
                    }

                    ownerTotals.AccountSequenceNumber = sequenceNumber;
                    return sequenceNumber.ToString();
                });
            public static readonly MassMailAccountFileColumn LetterSequenceNumber = new MassMailAccountFileColumn("LETTER_SEQUENCE_NUMBER",
                32,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var ownerTotals))
                    {
                        return "";
                    }

                    return ownerTotals.LetterSequenceNumber.ToString();
                });
            public static readonly MassMailAccountFileColumn EnvelopeSequenceNumber = new MassMailAccountFileColumn("ENVELOPE_SEQUENCE_NUMBER", 33, (d, a) => d.EnvelopeNumber.ToString());
            public static readonly MassMailAccountFileColumn AccountTotalDue1 = new MassMailAccountFileColumn("ACCOUNT_TOTAL_DUE_01", 34, (d, a) => d.TotalDuesByAccountEnterpriseId[new Tuple<string, string>(a.EnterprisePropertyAccountId, a.OwnerKey)].CurrentMonth.TotalDue.ToString("F2"));
            public static readonly MassMailAccountFileColumn AccountTotalDue2 = new MassMailAccountFileColumn("ACCOUNT_TOTAL_DUE_02", 35, (d, a) => d.WorkOrder.NumberOfMonths > 1 ? d.TotalDuesByAccountEnterpriseId[new Tuple<string, string>(a.EnterprisePropertyAccountId, a.OwnerKey)].NextMonth.TotalDue.ToString("F2") : "0.00");
            public static readonly MassMailAccountFileColumn AccountTotalDue3 = new MassMailAccountFileColumn("ACCOUNT_TOTAL_DUE_03", 36, (d, a) => d.WorkOrder.NumberOfMonths > 2 ? d.TotalDuesByAccountEnterpriseId[new Tuple<string, string>(a.EnterprisePropertyAccountId, a.OwnerKey)].ThirdMonth.TotalDue.ToString("F2") : "0.00");
            public static readonly MassMailAccountFileColumn Subj01 = new MassMailAccountFileColumn("SUBJ_01",
                37,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 0, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue01 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_01", 38, (d, a) => GetSubjurisdictionTotalDue(0, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj02 = new MassMailAccountFileColumn("SUBJ_02",
                39,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 1, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue02 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_02", 40, (d, a) => GetSubjurisdictionTotalDue(1, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj03 = new MassMailAccountFileColumn("SUBJ_03",
                41,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 2, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue03 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_03", 42, (d, a) => GetSubjurisdictionTotalDue(2, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj04 = new MassMailAccountFileColumn("SUBJ_04",
                43,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 3, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue04 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_04", 44, (d, a) => GetSubjurisdictionTotalDue(3, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj05 = new MassMailAccountFileColumn("SUBJ_05",
                45,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 4, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue05 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_05", 46, (d, a) => GetSubjurisdictionTotalDue(4, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj06 = new MassMailAccountFileColumn("SUBJ_06",
                47,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 5, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue06 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_06", 48, (d, a) => GetSubjurisdictionTotalDue(5, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj07 = new MassMailAccountFileColumn("SUBJ_07",
                49,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 6, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue07 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_07", 50, (d, a) => GetSubjurisdictionTotalDue(6, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj08 = new MassMailAccountFileColumn("SUBJ_08",
                51,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 7, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue08 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_08", 52, (d, a) => GetSubjurisdictionTotalDue(7, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj09 = new MassMailAccountFileColumn("SUBJ_09",
                53,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 8, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue09 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_09", 54, (d, a) => GetSubjurisdictionTotalDue(8, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));
            public static readonly MassMailAccountFileColumn Subj10 = new MassMailAccountFileColumn("SUBJ_10",
                55,
                (d, a) =>
                {
                    if (!d.OwnerTotals.TryGetValue(a.OwnerKey, out var total))
                    {
                        return "";
                    }

                    return GetSubjurisdictionName(a.EnterprisePropertyAccountId, d.SubjurisdictionCache, 9, d.SubjurisdictionIdToLetterDetails, d.EnvelopeNumber, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId], total.LetterSequenceNumber, d.Mediator);
                });
            public static readonly MassMailAccountFileColumn SubjTaxDue10 = new MassMailAccountFileColumn("SUBJ_TAX_DUE_10", 56, (d, a) => GetSubjurisdictionTotalDue(9, d.AccountSubjurisdictionTotalDues[a.EnterprisePropertyAccountId]));

            private MassMailAccountFileColumn(string key, int columnOrder, Func<SharedState, EnterprisePropertyAccount, string> getValue)
            {
                ColumnOrder = columnOrder;
                GetValue = getValue;
                Add(key, this);
            }

            public int ColumnOrder { get; }
            public Func<SharedState, EnterprisePropertyAccount, string> GetValue { get; }
        }
    }
}