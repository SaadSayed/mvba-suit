using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetWorkOrderEventPageModel : RequestHandler<GetWorkOrderEventPageModel.Request, ReactResponseModel<WorkOrderEventPageModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetWorkOrderEventPageModel(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private ReactResponseModel<WorkOrderEventPageModel> Convert(RavenWorkOrder workOrder, WorkOrderEvent workOrderEvent)
        {

            var jurisdiction = _mediator.GetJurisdiction(workOrder.JurisdictionCode);
            var subjurisdictionLookup = jurisdiction.Subjurisdictions.ToDictionary(x => x.Key);
            var jurisdictionDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null

            var model = new WorkOrderEventPageModel();
            model.Id = WorkOrderEvent.CreateId(workOrder.Number, workOrderEvent);

            // ReSharper disable once PossibleNullReferenceException
            model.ContactEmail = jurisdictionDefault.MassMailEmail;
            model.ContactFax = jurisdictionDefault.MassMailFaxInfo;
            model.ContactName = jurisdictionDefault.MassMailContactName;
            model.ContactPhone = jurisdictionDefault.MassMailPhoneInfo;
            model.ContactType = jurisdictionDefault.MassMailContactType;

            model.CutoffDate = workOrder.CutOffDate.ToIso8601String();
            model.DeadlineDate = workOrder.DeadlineDate.ToIso8601String();
            model.CurrentTaxYear = workOrder.CurrentYear.ToString();
            model.JurisdictionCode = workOrder.JurisdictionCode;
            model.JurisdictionName = workOrder.JurisdictionName;
            model.DataloadEventName = workOrderEvent.MassMailReportOptions?.DataLoadEvent?.DisplayName ?? "n/a";
            model.TransactionDate = workOrderEvent.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            model.PropertyCount = workOrderEvent.PropertyCount.ToString();
            model.EnvelopeCount = workOrderEvent.EnvelopeCount.ToString();
            model.LetterCount = workOrderEvent.LetterCount.ToString();
            model.TotalBaseTax = workOrderEvent.TotalBaseTax.ToString();
            model.TotalCalculatedTax = workOrderEvent.TotalCalculatedTax.ToString();
            model.TaxCodeYear = workOrder.TaxCodeYear.ToString();
            model.Operator = workOrder.AlteringUserLoginName;
            model.WorkOrderNumber = workOrder.Number;
            model.RunType = workOrderEvent.RunType is null ? null : MassMailRunType.GetFor(workOrderEvent.RunType).Key;
            model.NumberOfMonths = workOrder.NumberOfMonths.ToString();
            model.LetterDate = workOrder.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            model.TaxCodeDate = workOrder.TaxCodeDate.ToIso8601String();

            model.EventTotals = GetEventTotals(jurisdiction, workOrderEvent, workOrder.SelectedSubjurisdictionKeys);

            if (!(workOrder.ReturnAddress is null))
            {
                model.ReturnAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(workOrder.ReturnAddress)).Result;
            }

            if (!(workOrder.LetterHeadAddress is null))
            {
                model.LetterheadAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(workOrder.LetterHeadAddress)).Result;
            }

            model.LetterPhone = workOrder.LetterPhone;
            model.LetterName = workOrder.LetterName;
            model.PayName = workOrder.PayName;
            model.PaymentInformation = workOrder.PaymentInfo;
            model.ElectronicPayment = workOrder.CreditCardStatement;
            model.PayInPerson = workOrder.PayInPersonStatement;
            model.SpecialParagraph1 = workOrder.SpecialParagraph1;
            model.SpecialParagraph2 = workOrder.SpecialParagraph2;

            model.LetterNameSpanish = workOrder.LetterNameSpanish;
            model.PaymentInformationSpanish = workOrder.PaymentInfoSpanish;
            model.ElectronicPaymentSpanish = workOrder.CreditCardStatementSpanish;
            model.PayInPersonSpanish = workOrder.PayInPersonStatementSpanish;
            model.SpecialParagraph1Spanish = workOrder.SpecialParagraph1Spanish;
            model.SpecialParagraph2Spanish = workOrder.SpecialParagraph2Spanish;

            model.JurisdictionLetterDefaultId = workOrder.JurisdictionLetterDefaultId;

            model.BatchKey = workOrderEvent.MassMailReportOptions?.BatchKey ?? "";
            model.PropertyAccounts = GetPropertyAccounts(workOrderEvent);
            model.MaxAccounts = workOrder.NumberOfAccountsPerLetter.ToString();

            if (workOrderEvent.MassMailReportOptions?.CurrentDateTime is null || workOrderEvent.MassMailReportOptions.CurrentDateTime.DisplayAs_9_23_1976() == new DateTime(1, 1, 0001).DisplayAs_9_23_1976())
            {
                model.CalculationMonth = workOrder.CalculationMonth.ToString();
                model.CalculationYear = workOrder.CalculationYear.ToString();
                model.CorrectionNotice = workOrder.IncludeCorrectionNotice;
                model.LetterTemplate = workOrder.LetterTemplate;
                if (!(workOrder.PropertyAccountTypes is null))
                {
                    model.PropertyTypes = workOrder.PropertyAccountTypes.Select(x=>new KeyAndDescriptionReactModel(PropertyAccountType.GetFor(x))).ToArray();
                }

                if (!string.IsNullOrEmpty(workOrder.Returns))
                {
                    model.Returns = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(workOrder.Returns));
                }

                model.IncludeInvalidNames = workOrder.IncludeInvalidNames;
                model.IncludeBankruptcyAccounts = workOrder.IncludeBankruptcyAccounts;
                model.ActiveSuits = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(workOrder.ActiveSuits));
                model.Judgments = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(workOrder.Judgments));
                model.HalfPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(workOrder.HalfPay));
                model.HalfPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(workOrder.HalfPayType));
                model.QuarterPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(workOrder.QuarterPay));
                model.QuarterPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(workOrder.QuarterPayType));

                model.Insolvent = IncludeExcludeOptions.Exclude.Key;
                model.Canceled = IncludeExcludeOptions.Exclude.Key;
                model.Paid = IncludeExcludeOptions.GetFor(false).Key;
                model.NonDelinquentTaxRecords = workOrder.IncludeNonDelinquentTaxRecords;
                model.TaxAmountGreaterThan = workOrder.TaxAmountGreaterThan.ToString();
                model.SpecificYearSelection = workOrder.SpecificYearSelection;
                model.TaxYearFilterType = new KeyAndDescriptionReactModel(TaxYearFilterType.GetFor(workOrder.TaxRecordFilterType));
                model.CurrentYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(workOrder.CurrentYearRequirement));
                model.PriorYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(workOrder.PriorYearRequirement));
                model.TaxYearBegin = workOrder.FilterTaxRecordsStartYear.ToString();
                model.TaxYearEnd = workOrder.FilterTaxRecordsEndYear.ToString();
                if (!(workOrder.SelectedSubjurisdictionKeys is null))
                {
                    model.Subjurisdictions = workOrder.SelectedSubjurisdictionKeys.ToArray();
                }

                model.TaxYearFilterType = new KeyAndDescriptionReactModel(TaxYearFilterType.GetFor(workOrder.TaxRecordFilterType));
                model.Comments = workOrder.Comments;
                model.CannotHaveTaxesAfter = workOrder.CannotOweAnyTaxesAfter.ToString();
                model.CannotHaveTaxesBefore = workOrder.CannotOweAnyTaxesBefore.ToString();
                model.CannotHaveTaxesBefore = workOrder.CannotOweAnyTaxesBefore.ToString();
                model.CannotHaveTaxesAfter = workOrder.CannotOweAnyTaxesAfter.ToString();
                model.MostRecentTaxesAfter = workOrder.MostRecentTaxesMustBeAfter.ToString();
                model.RealTaxBefore = workOrder.RealPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.RealTaxAfter = workOrder.RealPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.PersonalTaxBefore = workOrder.PersonalPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.PersonalTaxAfter = workOrder.PersonalPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.OilTaxBefore = workOrder.OilPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.OilTaxAfter = workOrder.OilPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.OtherTaxBefore = workOrder.OtherPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.OtherTaxAfter = workOrder.OtherPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.UnknownTaxBefore = workOrder.UnknownPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.UnknownTaxAfter = workOrder.UnknownPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.MobileHomeTaxBefore = workOrder.MobileHomePropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.MobileHomeTaxAfter = workOrder.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.NotSubjectToAttorneyFees = workOrder.IncludeNotSubjectToAttorneyFees;
                model.FilterBySubjurisdiction = new KeyAndDescriptionReactModel(RequireExcludeNone.GetFor(workOrder.RequireExcludeAccountsWithSelectedSubjurisdictions));
                if (!(workOrder.HoldKeys is null) && workOrder.HoldKeys.Count > 0)
                {
                    model.Holds = workOrder.HoldKeys.ToArray();
                }

                if (!(workOrder.RequireExcludeAccountsSubjurisdictionKeys is null))
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    model.RequireExcludeAccountsSubjurisdictions = workOrder.RequireExcludeAccountsSubjurisdictionKeys.Where(x=> subjurisdictionLookup.ContainsKey(x)).Select(x=>new KeyAndDescriptionReactModel(subjurisdictionLookup[x])).ToArray();
                }
            }
            else
            {
                var evOptions = workOrderEvent.MassMailReportOptions;
                model.CalculationMonth = evOptions.CalculationMonth.ToString();
                model.CalculationYear = evOptions.CalculationYear.ToString();
                model.CorrectionNotice = workOrder.IncludeCorrectionNotice;
                model.LetterTemplate = workOrder.LetterTemplate;
                if (!(evOptions.PropertyTypes is null))
                {
                    model.PropertyTypes = evOptions.PropertyTypes.Select(x=>new KeyAndDescriptionReactModel(PropertyAccountType.GetFor(x))).ToArray();
                }

                model.Returns = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(evOptions.Returns));
                model.IncludeInvalidNames = IncludeExcludeOptions.GetFor(evOptions.InvalidNames) == IncludeExcludeOptions.Include;
                model.IncludeBankruptcyAccounts = IncludeExcludeOptions.GetFor(evOptions.Bankruptcies) == IncludeExcludeOptions.Include;
                model.ActiveSuits = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(evOptions.Suits));
                model.Judgments = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(evOptions.Judgments));
                model.HalfPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(evOptions.HalfPays));
                model.HalfPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(evOptions.HalfPayType));
                model.QuarterPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(evOptions.QuarterPays));
                model.QuarterPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(evOptions.QuarterPayType));

                model.Insolvent = evOptions.InsolventTaxRecords;
                model.Canceled = evOptions.CanceledTaxRecords;
                model.Paid = evOptions.PaidTaxRecords;
                model.NonDelinquentTaxRecords = IncludeExcludeOnly.GetFor(evOptions.NonDelinquent) == IncludeExcludeOnly.Include;
                model.TaxAmountGreaterThan = evOptions.AmountDueRangeFrom.ToString();
                model.SpecificYearSelection = workOrder.SpecificYearSelection;
                if (!(evOptions.SubjurisdictionKeys is null))
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    model.Subjurisdictions = evOptions.SubjurisdictionKeys.ToArray();
                }

                model.TaxYearFilterType = new KeyAndDescriptionReactModel(TaxYearFilterType.GetFor(evOptions.TaxRecordFilterType));

                model.TaxYearBegin = evOptions.YearRangeFrom.ToString();
                model.TaxYearEnd = evOptions.YearRangeTo.ToString();
                model.CurrentYear = evOptions.CurrentYear.ToString();
                model.CurrentYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(evOptions.CurrentYearRequirement));
                model.PriorYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(evOptions.PriorYearRequirement));

                model.CannotHaveTaxesBefore = evOptions.CannotOweAnyTaxesBefore.ToString();
                model.CannotHaveTaxesAfter = evOptions.CannotOweAnyTaxesAfter.ToString();
                model.MostRecentTaxesAfter = evOptions.MostRecentTaxesMustBeAfter.ToString();
                model.RealTaxBefore = evOptions.RealPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.RealTaxAfter = evOptions.RealPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.PersonalTaxBefore = evOptions.PersonalPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.PersonalTaxAfter = evOptions.PersonalPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.OilTaxBefore = evOptions.OilPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.OilTaxAfter = evOptions.OilPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.OtherTaxBefore = evOptions.OtherPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.OtherTaxAfter = evOptions.OtherPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.UnknownTaxBefore = evOptions.UnknownPropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.UnknownTaxAfter = evOptions.UnknownPropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.MobileHomeTaxBefore = evOptions.MobileHomePropertyTypeCannotOweAnyTaxesBefore.ToString();
                model.MobileHomeTaxAfter = evOptions.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.ToString();
                model.Comments = evOptions.ReportComments;
                model.NotSubjectToAttorneyFees = evOptions.AccountsWithNoAttorneyFees == IncludeExcludeOptions.Include.Key;
                model.FilterBySubjurisdiction = evOptions.RequireExcludeAccountsWithSelectedSubjurisdictions is null ? new KeyAndDescriptionReactModel("","") : new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(evOptions.RequireExcludeAccountsWithSelectedSubjurisdictions));
                model.Operator = evOptions.AlteringUserLoginName;
                if (!(evOptions.HoldKeys is null))
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    model.Holds = evOptions.HoldKeys.ToArray();
                }

                if (!(evOptions.RequireExcludeAccountsSubjurisdictionKeys is null))
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    model.RequireExcludeAccountsSubjurisdictions = evOptions.RequireExcludeAccountsSubjurisdictionKeys.Where(x => subjurisdictionLookup.ContainsKey(x)).Select(x => new KeyAndDescriptionReactModel(subjurisdictionLookup[x])).ToArray();
                }
            }

            return new ReactResponseModel<WorkOrderEventPageModel>(model, Alert.Empty());
        }

        private static IList<MassMailPropertyAccountModel> GetPropertyAccounts(WorkOrderEvent historyItem)
        {
            if (historyItem.MassMailReportOptions?.PropertyAccounts is null)
            {
                return new List<MassMailPropertyAccountModel>();
            }
            var list = historyItem.MassMailReportOptions.PropertyAccounts.Select(ConvertToMassMailPropertyAccountModel).ToList();
            return list;
        }

        private static MassMailPropertyAccountModel ConvertToMassMailPropertyAccountModel(MassMailPropertyAccount source)
        {
            return new MassMailPropertyAccountModel
            {
                AccountNumber = source.AccountNumber,
                AssessedName = source.AssessedName,
                GeoNumber = source.GeoNumber
            };
        }

        private List<WorkOrderEventTotalModel> GetEventTotals(Jurisdiction jurisdiction, WorkOrderEvent historyItem, IList<string> selectedSubjurisdictionKeys)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            var eventTotals = historyItem.EventTotals.Select(x =>
                {
                    var subjurisdiction = subjurisdictionCache.Get(Subjurisdiction.CreateKey(jurisdiction.JurisdictionCode, x.SubjurisdictionCode));
                    var workOrderEventTotalModel = new WorkOrderEventTotalModel
                    {
                        SubjurisdictionKey = subjurisdiction.Key,
                        EnterprisePropertyAccountIds = x.EnterprisePropertyAccountIds,
                        EnvelopeCount = x.EnvelopeCount.ToString(),
                        LetterCount = x.LetterCount.ToString(),
                        PropertyCount = x.PropertyCount.ToString(),
                        TotalBaseTax = x.TotalBaseTax.ToString(),
                        TotalCalculatedTax = x.TotalCalculatedTax.ToString()
                    };
                    return workOrderEventTotalModel;
                })
                .ToList();

            var subjurisdictionsAdded = eventTotals.Select(x => x.SubjurisdictionKey).ToHashSet();
            var missing = selectedSubjurisdictionKeys.Where(x => !subjurisdictionsAdded.Contains(x)).ToList();
            foreach (var subjurisdictionKey in missing)
            {
                // https://github.com/mvbalaw/mvba-suit/issues/390
                var zeroEventTotal = new WorkOrderEventTotalModel
                {
                    SubjurisdictionKey = subjurisdictionKey,
                    EnvelopeCount = "0",
                    LetterCount = "0",
                    PropertyCount = "0",
                    TotalBaseTax = "0", // <--- No tax collected
                    TotalCalculatedTax = "0",
                    EnterprisePropertyAccountIds = new List<string>()
                };
                eventTotals.Add(zeroEventTotal);
            }

            return eventTotals;
        }

        protected override ReactResponseModel<WorkOrderEventPageModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderEventPageModel>(null, alert);
            }
            if (!_mediator.TryParseWorkOrderEventId(request.WorkOrderEventId, out var workOrder, out var workOrderEvent, out var parseAlert))
            {
                return new ReactResponseModel<WorkOrderEventPageModel>(null, parseAlert);
            }

            return Convert(workOrder, workOrderEvent);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderEventPageModel>>
        {
            public Request(string workOrderEventId)
            {
                WorkOrderEventId = workOrderEventId;
            }

            [TsNotNull, NotNull]
            public string WorkOrderEventId { get; set; }
        }
    }
}