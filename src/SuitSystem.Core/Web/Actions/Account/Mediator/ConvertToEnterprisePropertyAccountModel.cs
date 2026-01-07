using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToEnterprisePropertyAccountModel : RequestHandler<ConvertToEnterprisePropertyAccountModel.Request, EnterprisePropertyAccountModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToEnterprisePropertyAccountModel(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private EnterprisePropertyAccountModel Convert(EnterprisePropertyAccount enterprisePropertyAccount, CalculationDate calculationDate)
        {
            var propertyAccountModel = enterprisePropertyAccount.MapTo<EnterprisePropertyAccountModel>();
            var jurisdiction = _mediator.GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);
            propertyAccountModel.TaxData = ConvertTaxData(enterprisePropertyAccount, jurisdiction, calculationDate);
            propertyAccountModel.Jurisdiction = _mediator.Send(new ConvertToJurisdictionAngularModel.Request(jurisdiction, true)).Result;
            propertyAccountModel.Request.JurisdictionKey = jurisdiction.Key;
            propertyAccountModel.Request.EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId;
            propertyAccountModel.AccountData = ConvertAccountData(enterprisePropertyAccount);
            propertyAccountModel.LegalStatus = ConvertLegalStatusData(enterprisePropertyAccount);
            propertyAccountModel.AddHold = new AddHoldModel
            {
                HoldType = new SemanticDropDownListModel
                {
                    Values = propertyAccountModel.LegalStatus.PropertyAccountHoldList.UnAssignedHolds.Select(GetHoldsDropDownList.GetItem).ToList()
                },
                HoldDate = _mediator.CurrentDate(),
                Request = new EnterprisePropertyRequestModel
                {
                    EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId
                }
            };
            propertyAccountModel.AddReturn = new MarkReturnedModel
            {
                EnterprisePropertyAccountId = enterprisePropertyAccount.EnterprisePropertyAccountId,
                ReturnDate = _mediator.CurrentDate()
            };
            propertyAccountModel.History = _mediator.Send(new GetEnterprisePropertyAccountHistoryListModel.Request(enterprisePropertyAccount)).Result;
            propertyAccountModel.DateAdded = enterprisePropertyAccount.DateAdded.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            return propertyAccountModel;
        }

        private AccountDataModel ConvertAccountData(EnterprisePropertyAccount enterprisePropertyAccount)
        {
            var addressType = AddressType.GetFor(enterprisePropertyAccount.CurrentOwner.Address?.AddressType).OrDefault();
            var propertyType = PropertyAccountType.GetFor(enterprisePropertyAccount.PropertyType);
            return new AccountDataModel
            {
                AssessedName = enterprisePropertyAccount.OwnerName,
                AccountNumber = enterprisePropertyAccount.AccountNumber,
                GeoNumber = enterprisePropertyAccount.GeoNumber,
                LegalDescription = enterprisePropertyAccount.LegalDescription,
                IsForAPersonalPropertyAccount = PropertyAccountType.GetFor(enterprisePropertyAccount.PropertyType) == PropertyAccountType.Personal,
                PropertyType = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request(propertyType)).Result,
                AddressType = GetAddressTypesDropDownList.GetItem(addressType).ToKeyValue(),
                OwnerAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(enterprisePropertyAccount.CurrentOwner)).Result,
                ReturnDate = enterprisePropertyAccount.OwnerAddress?.ReturnDate,
                EffectiveDate = enterprisePropertyAccount.OwnerAddress?.EffectiveDate
            };
        }

        private LegalStatusModel ConvertLegalStatusData(EnterprisePropertyAccount enterprisePropertyAccount)
        {
            var legalInfoSource = AddressType.GetFor(enterprisePropertyAccount.LegalInfoSource).OrDefault();
            var situsAddressType = AddressType.GetFor(enterprisePropertyAccount.GetSitusAddress()?.AddressType).OrDefault();

            // todo: eventually we want to show both client and mvba data
            var legalStatusModel = new LegalStatusModel
            {
                SuitCauseNumber = enterprisePropertyAccount.GetSuitCauseNumber(),
                BankruptcyCaseNumber = enterprisePropertyAccount.GetBankruptcyCaseNumber(),
                JudgmentDate = enterprisePropertyAccount.GetJudgmentDate().TryConvertUTCToLocalDateTime(),
                DateFiled = enterprisePropertyAccount.DateFiled.TryConvertUTCToLocalDateTime(),
                SitusAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(enterprisePropertyAccount.GetSitusAddress())).Result,
                LegalInfoSource = GetAddressTypesDropDownList.GetItem(legalInfoSource).ToKeyValue(),
                SitusAddressType = _mediator.Send(new GetAddressTypesDropDownList.Request(situsAddressType)).Result,
                PropertyAccountHoldList = _mediator.Send(new ConvertToPropertyAccountHoldListModel.Request(enterprisePropertyAccount.Holds)).Result
            };
            return legalStatusModel;
        }

        private PropertyAccountTaxDataAngularModel ConvertTaxData(IBTotalsPropertyAccount propertyAccount, Jurisdiction jurisdiction, CalculationDate calculationDate)
        {
            Core.Service.EnterpriseData.Dataload dataLoad = null;
            string jurisdictionDataLoadKey = null;
            if (jurisdiction.HasDataloadKey)
            {
                jurisdictionDataLoadKey = jurisdiction.DataLoadKey;
                // ReSharper disable once AssignNullToNotNullAttribute
                dataLoad = _ravenDbRepository.Get<Core.Service.EnterpriseData.Dataload>(jurisdiction.DataLoadKey);
            }

            var propertyType = PropertyAccountType.GetFor(propertyAccount.PropertyType);
            var includeSuitFees = !propertyAccount.GetSuitCauseNumber().IsNullOrEmpty(true);
            var judgmentDate = propertyAccount.GetJudgmentDate();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            var taxRecords = propertyAccount.TaxRecords
                .Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, calculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
                .Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
                .OrderBy(x => x.Subjurisdiction.DisplayOrderNumber)
                .ToList();
            var subjurisdictionsByDisplayOrderNumber = jurisdiction
                .Subjurisdictions
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();

            var taxDataModel = new PropertyAccountTaxDataAngularModel
            {
                Items = taxRecords
                    .Where(x => x.PaidIndicator != PaidIndicatorType.Yes.Key)
                    .Select(GetPropertyAccountTaxRecordModel)
                    .ToList(),
                DataLoadDate = dataLoad?.FileDate ?? jurisdiction.DataLoadFileDate,
                DataLoadFileName = jurisdiction.DataLoadFileName ?? "",
                DataLoadKey = jurisdictionDataLoadKey ?? "",
                RollbackIndicator = _mediator.Send(new GetRollbackIndicatorTypesDropDownList.Request(RollbackIndicatorType.No)).Result,
                SplitPayType = new SemanticDropDownListModel
                {
                    SelectedValue = GetPaidIndicatorTypesDropDownList.GetItem(PaidIndicatorType.No),
                    Values = GetPaidIndicatorTypesOrderedByDescription().Select(GetPaidIndicatorTypesDropDownList.GetItem).Where(x => x.Key != PaidIndicatorType.Yes.Key).ToList()
                },
                UncollectibleType = _mediator.Send(new GetCancelIndicatorTypesDropDownList.Request(CancelIndicatorType.No)).Result,
                Subjurisdiction = new DropDownListModel
                {
                    Values = subjurisdictionsByDisplayOrderNumber.Select(x => new KeyValue(x.Key, $"{x.SubjurisdictionCode}: {x.ContractSortName}")).ToList()
                }
            };
            taxDataModel.HasMiscellaneousData = taxDataModel.Items.Any(x => x.Miscellaneous.Length > 0);

            var yearTotals = new List<PropertyAccountTaxRecordModel>();
            yearTotals.AddRange(taxRecords.GroupBy(x => x.TaxYear).Select(GetPropertyAccountTaxRecordModel));
            var totalDue = GetPropertyAccountTaxRecordTotalDueModel(calculationDate, yearTotals);

            var nextCalculationDate = calculationDate.NextMonth;
            var nextDueDate = nextCalculationDate.Date;

            taxDataModel.Items.AddRange(yearTotals);
            if (taxDataModel.Items.Any())
            {
                taxDataModel.Items.Add(totalDue);
                var totalDueMonthPlus1 = propertyAccount.TaxRecords
                        .Select(x => _mediator.Send(new ConvertTaxRecordToCalculatedTaxRecordModel.Request(x, includeSuitFees, nextCalculationDate, judgmentDate, propertyType, subjurisdictionCache)).Result)
                        .Where(x => x.Subjurisdiction.Active && x.Subjurisdiction.IsSelectForProcessing)
                        .GroupBy(x => 1)
                        .Select(x => GetPropertyAccountTaxRecordModel(x, nextDueDate))
                        .SingleOrDefault();
                if (!(totalDueMonthPlus1 is null))
                {
                    taxDataModel.Items.Add(totalDueMonthPlus1);
                }
            }

            taxDataModel.Items = taxDataModel.Items
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.DisplayOrderNumber)
                .ToList();

            return taxDataModel;
        }

        private static PropertyAccountTaxRecordModel GetPropertyAccountTaxRecordModel(CalculatedTaxRecordModel x)
        {
            var uncollectibleType = CancelIndicatorType.GetFor(x.CancelIndicator).OrDefault();
            var splitPayType = PaidIndicatorType.GetFor(x.PaidIndicator).OrDefault();
            var rollBackIndicatorType = RollbackIndicatorType.GetFor(x.RollbackIndicator).OrDefault();
            return new PropertyAccountTaxRecordModel
            {
                Key = x.Key,
                BaseTax = x.BaseTax,
                TaxYear = x.TaxYear,
                PenaltyDue = x.PenaltyDue,
                InterestDue = x.InterestDue,
                FeeDue = x.FeeDue,
                TotalDue = x.TotalDue,
                UncollectibleType = GetCancelIndicatorTypesDropDownList.GetItem(uncollectibleType).ToKeyValue(),
                SplitPayType = GetPaidIndicatorTypesDropDownList.GetItem(splitPayType).ToKeyValue(),
                RollbackIndicator = GetRollbackIndicatorTypesDropDownList.GetItem(rollBackIndicatorType).ToKeyValue(),
                Miscellaneous = BuildMiscellaneousString(uncollectibleType, splitPayType, rollBackIndicatorType, x.DelinquencyDate),
                DisplayDelinquencyDate = x.DisplayDelinquencyDate,
                DelinquencyDate = x.DelinquencyDate,
                Subjurisdiction = x.Subjurisdiction
            };
        }

        private static PropertyAccountTaxRecordModel GetPropertyAccountTaxRecordTotalDueModel(CalculationDate calculationDate, IReadOnlyCollection<PropertyAccountTaxRecordModel> yearTotals)
        {
            var propertyAccountTaxRecordTotalDueModel = new PropertyAccountTaxRecordModel
            {
                BaseTax = yearTotals.Sum(y => y.BaseTax),
                PenaltyDue = yearTotals.Sum(y => y.PenaltyDue),
                InterestDue = yearTotals.Sum(y => y.InterestDue),
                FeeDue = yearTotals.Sum(y => y.FeeDue),
                TotalDue = yearTotals.Sum(y => y.TotalDue),
                TaxYear = int.MaxValue - 2,
                IsTotal = true,
                IsTotal2 = false,
                TotalDescription = "Total Due " + calculationDate.DisplayString
            };
            return propertyAccountTaxRecordTotalDueModel;
        }

        private static PropertyAccountTaxRecordModel GetPropertyAccountTaxRecordModel(IGrouping<int, CalculatedTaxRecordModel> x, DateTime nextDueDate)
        {
            var propertyAccountTaxRecordModel = GetPropertyAccountTaxRecordBaseModel(x);
            propertyAccountTaxRecordModel.TaxYear = int.MaxValue - 1;
            propertyAccountTaxRecordModel.IsTotal = true;
            propertyAccountTaxRecordModel.IsTotal2 = true;
            propertyAccountTaxRecordModel.TotalDescription = "Total Due " + nextDueDate.ToString("MM/yyyy");
            return propertyAccountTaxRecordModel;
        }

        private static PropertyAccountTaxRecordModel GetPropertyAccountTaxRecordModel(IGrouping<int, CalculatedTaxRecordModel> x)
        {
            var propertyAccountTaxRecordModel = GetPropertyAccountTaxRecordBaseModel(x);
            propertyAccountTaxRecordModel.TaxYear = x.Key;
            propertyAccountTaxRecordModel.DisplayOrderNumber = int.MaxValue;
            propertyAccountTaxRecordModel.IsSubTotal = true;
            return propertyAccountTaxRecordModel;
        }

        private static PropertyAccountTaxRecordModel GetPropertyAccountTaxRecordBaseModel(IGrouping<int, CalculatedTaxRecordModel> x)
        {
            var propertyAccountTaxRecordModel = new PropertyAccountTaxRecordModel
            {
                BaseTax = x.Sum(y => y.BaseTax),
                PenaltyDue = x.Sum(y => y.PenaltyDue),
                InterestDue = x.Sum(y => y.InterestDue),
                FeeDue = x.Sum(y => y.FeeDue),
                TotalDue = x.Sum(y => y.TotalDue)
            };
            return propertyAccountTaxRecordModel;
        }

        private static IOrderedEnumerable<PaidIndicatorType> GetPaidIndicatorTypesOrderedByDescription()
        {
            return PaidIndicatorType.GetAll()
                .OrderBy(x => x.Description);
        }

        private static string BuildMiscellaneousString(CancelIndicatorType uncollectibleType, PaidIndicatorType splitPayType, RollbackIndicatorType rollBackIndicatorType, DateTime? delinquencyDate)
        {
            var miscellaneous = "";
            if (uncollectibleType == CancelIndicatorType.Insolvent)
            {
                miscellaneous = uncollectibleType.Description;
            }

            if (splitPayType == PaidIndicatorType.Half || splitPayType == PaidIndicatorType.Quarter)
            {
                miscellaneous = miscellaneous.Length > 0 ? $"{miscellaneous}, {splitPayType.Description}" : splitPayType.Description;
            }

            if (rollBackIndicatorType == RollbackIndicatorType.Supplement || rollBackIndicatorType == RollbackIndicatorType.Supplement)
            {
                miscellaneous = miscellaneous.Length > 0 ? $"{miscellaneous}, {rollBackIndicatorType.Description}" : rollBackIndicatorType.Description;
            }

            if (delinquencyDate.HasValue && delinquencyDate.Value.Month != 2)
            {
                miscellaneous = miscellaneous.Length > 0 ? $"{miscellaneous}, {delinquencyDate.DisplayAs_9_23_1976()}" : delinquencyDate.DisplayAs_9_23_1976();
            }

            return miscellaneous;
        }

        protected override EnterprisePropertyAccountModel Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccount, request.CalculationDate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EnterprisePropertyAccountModel>
        {
            public Request([NotNull] EnterprisePropertyAccount enterprisePropertyAccount, [NotNull] CalculationDate calculationDate)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
                CalculationDate = calculationDate;
            }

            [NotNull]
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
            public CalculationDate CalculationDate { get; }
        }
    }
}