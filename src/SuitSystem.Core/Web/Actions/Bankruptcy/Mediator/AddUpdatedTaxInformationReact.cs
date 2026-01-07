using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.NamedConstant;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class AddUpdatedTaxInformationReact : RequestHandler<AddUpdatedTaxInformationReact.Request>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public AddUpdatedTaxInformationReact(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private void AddEnterpriseTaxInformationToLocal(IList<TractTaxReactModel> caseTaxInformation, IList<EnterprisePropertyAccount> taxesResult)
        {
            Dictionary<string, List<PropertyAccountTaxReactModel>> enterprisePropertyAccountIdLookup;
            try
            {
                enterprisePropertyAccountIdLookup = caseTaxInformation
                    .SelectMany(x => x.PropertyAccounts)
                    // ReSharper disable once ConstantNullCoalescingCondition
                    .GroupBy(x => x.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber).ToString())
                    .Select(x => x.OrderByDescending(y => y.TaxRecords.Count).ToList())
                    .ToDictionary(x =>
                        {
                            var propertyAccountTaxModel = x.First();
                            // ReSharper disable once ConstantNullCoalescingCondition
                            return propertyAccountTaxModel.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(propertyAccountTaxModel.Jurisdiction.Key, propertyAccountTaxModel.AccountNumber).ToString();
                        },
                        x => x);
            }
            catch (ArgumentException exception)
            {
                var duplicateKeys = caseTaxInformation
                    .SelectMany(x => x.PropertyAccounts)
                    // ReSharper disable once ConstantNullCoalescingCondition
                    .GroupBy(x => x.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(x.Jurisdiction.Key, x.AccountNumber).ToString())
                    .Where(x => x.Count() > 1)
                    .Select(x => x.Key)
                    .ToList()
                    .Join(", ");
                var argumentException = new ArgumentException("Found duplicate keys " + duplicateKeys + " building dictionary from caseInformation.", exception);
                argumentException.Data.Add("caseTaxInformation", JsonReaderWriter.SerializeForComparison(caseTaxInformation));
                argumentException.Data.Add("taxesResult", JsonReaderWriter.SerializeForComparison(taxesResult));
                throw argumentException;
            }

            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            EnsureBasicInfoForAllPropertyAccounts(caseTaxInformation, jurisdictionCache);

            foreach (var enterprisePropertyAccount in taxesResult)
            {
                var key= enterprisePropertyAccount.EnterprisePropertyAccountId ?? new EnterprisePropertyAccountId(enterprisePropertyAccount.JurisdictionKey, enterprisePropertyAccount.AccountNumber).ToString();
                if (!enterprisePropertyAccountIdLookup.TryGetValue(key, out var localPropertyAccounts))
                {
                    // key not found so look up by Jurisdiction and AccountNumber only (means account number on suit is different than in raven)
                    foreach (var entry in enterprisePropertyAccountIdLookup)
                    {
                        var propertyAccountTaxModel = entry.Value.First();
                        if (new EnterprisePropertyAccountId(enterprisePropertyAccount.JurisdictionKey, enterprisePropertyAccount.AccountNumber).ControlNumber == new EnterprisePropertyAccountId(propertyAccountTaxModel.Jurisdiction.Key, propertyAccountTaxModel.AccountNumber).ControlNumber)
                        {
                            localPropertyAccounts = entry.Value;
                            break;
                        }
                    }
                }

                if (localPropertyAccounts?.Any() != true)
                {
                    continue; // bugz 49380
                }

                foreach (var lpa in localPropertyAccounts)
                {
                    lpa.EnterpriseAccountNumber = enterprisePropertyAccount.AccountNumber;

                    EnsureBasicInfoForPropertyAccount(jurisdictionCache, lpa);
                }

                var localPropertyAccount = localPropertyAccounts.First();
                Dictionary<Tuple<string, string>, TaxRecordTaxReactModel> subjurisdictionTaxYearLookup;
                try
                {
                    subjurisdictionTaxYearLookup = localPropertyAccount.TaxRecords
                        .GroupBy(x => new
                        {
                            SubjurisdictionEnterpriseId = x.Subjurisdiction,
                            x.TaxYear
                        })
                        .Select(x => x.First())
                        .ToDictionary(x => new Tuple<string,string>(x.Subjurisdiction.Key, x.TaxYear), x => x);
                }
                catch (ArgumentException exception)
                {
                    var duplicateKeys = localPropertyAccount.TaxRecords
                        .GroupBy(x => x.Subjurisdiction.Key + "|" + x.TaxYear)
                        .Where(x => x.Count() > 1)
                        .Select(x => x.Key)
                        .ToList()
                        .Join(", ");
                    var argumentException = new ArgumentException("Found duplicate keys " + duplicateKeys + " building dictionary from localPropertyAccount.", exception);
                    argumentException.Data.Add("caseTaxInformation", JsonReaderWriter.SerializeForComparison(caseTaxInformation));
                    argumentException.Data.Add("taxesResult", JsonReaderWriter.SerializeForComparison(taxesResult));
                    argumentException.Data.Add("localPropertyAccount", JsonReaderWriter.SerializeForComparison(localPropertyAccounts));
                    throw argumentException;
                }

                foreach (var enterpriseTaxRecord in enterprisePropertyAccount.TaxRecords)
                {
                    var subjurisdiction = subjurisdictionCache.Get(enterpriseTaxRecord.SubjurisdictionKey);
                    var defaultDelinquencyDateUtc = DateTimeExtensions.GetDelinquencyDate(enterpriseTaxRecord.TaxYear).ConvertLocalToUTCDateTime();
                    if (!subjurisdictionTaxYearLookup.TryGetValue(new Tuple<string, string>(enterpriseTaxRecord.SubjurisdictionKey, enterpriseTaxRecord.TaxYear.ToString()),
                            out var localTaxRecord))
                    {
                        localTaxRecord = enterpriseTaxRecord.MapTo<TaxRecordTaxReactModel>(x => x.BaseTax);
                        localTaxRecord.AccountNumber = enterprisePropertyAccount.AccountNumber;
                        localTaxRecord.Jurisdiction = new KeyAndDescriptionReactModel(jurisdictionCache.Get(enterprisePropertyAccount.JurisdictionKey));
                        localTaxRecord.DelinquencyDate = localTaxRecord.DelinquencyDate;
                        localTaxRecord.Id = "|" + $"{enterprisePropertyAccount.AccountNumber}_{enterpriseTaxRecord.Key}";
                        localTaxRecord.Subjurisdiction = new KeyAndDescriptionReactModel(subjurisdiction);
                        localTaxRecord.UpdatedBaseTax = (subjurisdiction.Jurisdiction.BaseTaxType == BaseTaxType.Total
                            ? enterpriseTaxRecord.BaseTax
                            : enterpriseTaxRecord.MaintenanceOperationsTax +
                              enterpriseTaxRecord.InterestSinkingTax).ToString();
                        localTaxRecord.UpdatedMaintenanceOperationsTax = enterpriseTaxRecord.MaintenanceOperationsTax.ToString();
                        localTaxRecord.UpdatedInterestSinkingTax = enterpriseTaxRecord.InterestSinkingTax.ToString();
                        localTaxRecord.DisplayOrderNumber = (1000 * enterpriseTaxRecord.TaxYear + subjurisdiction.DisplayOrderNumber).ToString();
                        localTaxRecord.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;
                        localTaxRecord.PaidIndicator = PaidIndicatorType.GetFor(enterpriseTaxRecord.PaidIndicator).Key;
                        localTaxRecord.CancelIndicator = CancelIndicatorType.GetFor(enterpriseTaxRecord.CancelIndicator).Key;
                        localTaxRecord.UpdatedDelinquencyDate = (enterpriseTaxRecord.PaidIndicator == PaidIndicatorType.Half.Description && enterpriseTaxRecord.DelinquencyDate == defaultDelinquencyDateUtc
                            ? new DateTime(enterpriseTaxRecord.TaxYear + 1, 7, 1)
                            : enterpriseTaxRecord.DelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC()).ToIso8601String();
                        localTaxRecord.TaxRecordState = GetTaxRecordState(localTaxRecord).Key;

                        localPropertyAccount.TaxRecords.Add(localTaxRecord);
                        continue;
                    }

                    localTaxRecord.AccountNumber = enterprisePropertyAccount.AccountNumber;
                    localTaxRecord.Jurisdiction = new KeyAndDescriptionReactModel(jurisdictionCache.Get(enterprisePropertyAccount.JurisdictionKey));
                    localTaxRecord.DelinquencyDate = localTaxRecord.DelinquencyDate;
                    localTaxRecord.UpdatedBaseTax = (subjurisdiction.Jurisdiction.BaseTaxType == BaseTaxType.Total
                        ? enterpriseTaxRecord.BaseTax
                        : enterpriseTaxRecord.MaintenanceOperationsTax +
                          enterpriseTaxRecord.InterestSinkingTax).ToString();
                    localTaxRecord.UpdatedMaintenanceOperationsTax = enterpriseTaxRecord.MaintenanceOperationsTax.ToString();
                    localTaxRecord.UpdatedInterestSinkingTax = enterpriseTaxRecord.InterestSinkingTax.ToString();
                    localTaxRecord.PaidIndicator = PaidIndicatorType.Match(enterpriseTaxRecord.PaidIndicator).Key;
                    localTaxRecord.CancelIndicator = CancelIndicatorType.GetFor(enterpriseTaxRecord.CancelIndicator).Key;
                    if (enterpriseTaxRecord.PaidIndicator == PaidIndicatorType.Half.Description)
                    {
                        if (enterpriseTaxRecord.DelinquencyDate == defaultDelinquencyDateUtc)
                        {
                            localTaxRecord.UpdatedDelinquencyDate = new DateTime(enterpriseTaxRecord.TaxYear + 1, 7, 1).ToIso8601String();
                        }
                        else
                        {
                            localTaxRecord.UpdatedDelinquencyDate = enterpriseTaxRecord.DelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().ToIso8601String();
                        }
                    }
                    else
                    {
                        localTaxRecord.UpdatedDelinquencyDate = enterpriseTaxRecord.DelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().ToIso8601String();
                    }

                    localTaxRecord.Id = localTaxRecord.Id + enterpriseTaxRecord.Key;
                    localTaxRecord.TaxRecordState = GetTaxRecordState(localTaxRecord).Key;
                }

                foreach (var lpa in localPropertyAccounts)
                {
                    if (string.IsNullOrEmpty(lpa.EnterprisePropertyAccountId))
                    {
                        lpa.Message = new AlertMessage
                        {
                            Message = string.IsNullOrEmpty(lpa.EnterprisePropertyAccountId) ? "Account not Linked to Dataload" : "The account number exists in Dataload but is not linked to this account. Cannot update taxes for this account",
                            MessageType = "warning-1"
                        };
                    }
                    else if (!lpa.TaxRecords.Any())
                    {
                        lpa.Message = new AlertMessage
                        {
                            Message = "No tax records",
                            MessageType = "warning-2"
                        };
                    }
                    else if (lpa.TaxRecords.Any(taxRecord => GetTaxRecordState(taxRecord) != TaxUpdateStatus.NoChange))
                    {
                        lpa.Message = new AlertMessage
                        {
                            MessageType = "success"
                        };
                    }
                }
            }
        }

        private static void EnsureBasicInfoForAllPropertyAccounts(IList<TractTaxReactModel> caseTaxInformation, JurisdictionCache jurisdictionCache)
        {
            foreach (var lpa in caseTaxInformation.SelectMany(x => x.PropertyAccounts))
            {
                EnsureBasicInfoForPropertyAccount(jurisdictionCache, lpa);
            }
        }

        private static void EnsureBasicInfoForPropertyAccount(JurisdictionCache jurisdictionCache, PropertyAccountTaxReactModel lpa)
        {
            lpa.LastUpdateDate = lpa.DataLoadDate;
            if (string.IsNullOrEmpty(lpa.Jurisdiction.Description) && !string.IsNullOrEmpty(lpa.Jurisdiction.Key))
            {
                var jurisdiction = jurisdictionCache.Get(lpa.Jurisdiction.Key);
                lpa.Jurisdiction = new KeyAndDescriptionReactModel(jurisdiction.Key,$"{jurisdiction.ContractSortName} ({jurisdiction.JurisdictionCode})");
                lpa.DataLoadDate = jurisdiction.DataLoadFileDate?.ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString() ?? "";
            }
            if (string.IsNullOrEmpty(lpa.EnterprisePropertyAccountId))
            {
                lpa.Message = new AlertMessage
                {
                    Message = "The account number exists in Dataload but is not linked to this account. Cannot update taxes for this account",
                    MessageType = "warning-1"
                };
            }
            else if (!lpa.TaxRecords.Any())
            {
                lpa.Message = new AlertMessage
                {
                    Message = "No tax records",
                    MessageType = "warning-2"
                };
            }
            else if (lpa.TaxRecords.Any(taxRecord => GetTaxRecordState(taxRecord) != TaxUpdateStatus.NoChange))
            {
                lpa.Message = new AlertMessage
                {
                    MessageType = "success"
                };
            }
        }

        public static TaxUpdateStatus GetTaxRecordState(TaxRecordTaxReactModel taxRecord)
        {
            if (taxRecord.UpdatedBaseTax == taxRecord.RawBaseTax &&
                taxRecord.UpdatedInterestSinkingTax == taxRecord.InterestSinkingTax &&
                taxRecord.UpdatedMaintenanceOperationsTax == taxRecord.MaintenanceOperationsTax)
            {
                return taxRecord.UpdatedDelinquencyDate == taxRecord.DelinquencyDate ? TaxUpdateStatus.NoChange : TaxUpdateStatus.ChangedInEnterprise;
            }

            if (taxRecord.BaseTax != taxRecord.RawBaseTax)
            {
                taxRecord.BaseTax = taxRecord.RawBaseTax;
            }

            if (taxRecord.UpdatedBaseTax == 0m.ToString())
            {
                return TaxUpdateStatus.RemovedFromEnterprise;
            }

            if (taxRecord.BaseTax == 0m.ToString())
            {
                return TaxUpdateStatus.AddedFromEnterprise;
            }

            return TaxUpdateStatus.ChangedInEnterprise;
        }

        private void Add(IList<TractTaxReactModel> caseTaxInformation, IList<string> enterprisePropertyAccountIds)
        {
            var taxesResult = new List<EnterprisePropertyAccount>();
            foreach (var group in enterprisePropertyAccountIds.Distinct().InSetsOf(512)) // bugz: 49959
            {
                Dictionary<string, EnterprisePropertyAccount> accounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    accounts = session.Load<EnterprisePropertyAccount>(group.Select(x => x));
                }

                foreach (var account in accounts.Where(x => !(x.Value is null)))
                {
                    taxesResult.Add(account.Value);
                }
            }
            AddEnterpriseTaxInformationToLocal(caseTaxInformation, taxesResult);
        }

        protected override void Handle(Request request)
        {
            Add(request.CaseTaxInformation, request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IList<TractTaxReactModel> caseTaxInformation, IList<string> enterprisePropertyAccountIds)
            {
                CaseTaxInformation = caseTaxInformation;
                EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
            }

            public IList<TractTaxReactModel> CaseTaxInformation { get; }
            public IList<string> EnterprisePropertyAccountIds { get; }
        }
    }
}