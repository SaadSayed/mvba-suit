using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToWorkOrderModel : RequestHandler<ConvertToWorkOrderModel.Request, WorkOrderModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToWorkOrderModel(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private WorkOrderModel Convert(RavenWorkOrder source)
        {
            var model = new WorkOrderModel();

            var jurisdiction = _mediator.GetJurisdiction(source.JurisdictionCode);
            PopulateWorkOrderModel(model, jurisdiction, source);

            return model;
        }

        private void PopulateWorkOrderModel(WorkOrderModel model, Jurisdiction jurisdiction, RavenWorkOrder source)
        {
            model.CurrentTaxYear = source.CurrentYear.ToString();
            model.Id = source.Number;
            model.JurisdictionLetterDefaultId = source.JurisdictionLetterDefaultId?? source.JurisdictionCode+"_"+ source.LetterTemplate;
            model.CorrectionNotice = source.IncludeCorrectionNotice;
            model.CalculationMonth = source.CalculationMonth.ToString();
            model.CalculationYear = source.CalculationYear.ToString();

            model.NumberOfMonths = source.NumberOfMonths.ToString();
            if (source.LetterDate.HasValue)
            {
                model.LetterDate = source.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            }

            if (source.CutOffDate.HasValue)
            {
                model.CutoffDate = source.CutOffDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            }

            if (source.DeadlineDate.HasValue)
            {
                model.DeadlineDate = source.DeadlineDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            }

            model.UpdateCompleteDate = source.UpdateCompleteDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            model.JobCompleteDate = source.JobCompleteDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            model.TaxCodeYear = source.TaxCodeYear.ToString();
            model.TaxCodeDate = source.TaxCodeDate.ToIso8601String();
            model.MinimumTaxAmount = source.MinimumTaxAmount.ToString();
            model.MaxAccounts = source.NumberOfAccountsPerLetter.ToString();

            model.Jurisdiction = new KeyAndDescriptionReactModel(jurisdiction);
            model.County = new KeyAndDescriptionReactModel(jurisdiction.County);
            model.CollectorNameAndTitle = jurisdiction.TaxCollectorName is null ? "" : jurisdiction.TaxCollectorName + (!(jurisdiction.TaxCollectorTitle is null) ? ", " + jurisdiction.TaxCollectorTitle : "");
            model.BranchOffice = new KeyAndDescriptionReactModel(jurisdiction.BranchOffice);
            model.FieldOffice = new KeyAndDescriptionReactModel(jurisdiction.FieldOffice);
            model.SigningAttorney = new KeyAndDescriptionReactModel(jurisdiction.SigningAttorney);
            model.LegalAssistant = new KeyAndDescriptionReactModel(jurisdiction.LegalAssistant);

            model.Returns = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.Returns));

            model.ActiveSuits = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.ActiveSuits));
            model.Judgments = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.Judgments));
            model.HalfPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(source.HalfPayType));
            model.HalfPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.HalfPay));
            model.QuarterPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(source.QuarterPayType));
            model.QuarterPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.QuarterPay));

            model.ReturnAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.ReturnAddress)).Result;
            model.LetterheadAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.LetterHeadAddress)).Result;
            model.LetterPhone = source.LetterPhone;
            model.DateMailed = source.DateMailed.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();

            model.LetterName = source.LetterName;
            model.LetterTemplateName = WriteMassMailReportOptionsFile.GetTemplateName(source.LetterTemplate);
            if (!(source.LetterTemplate is null))
            {
                var letterTemplate = _mediator.TryGetLetterTemplate(source.LetterTemplate);
                if (!(letterTemplate is null))
                {
                    model.IncludeSpanish = letterTemplate.IncludeSpanish;
                    model.LetterCode = letterTemplate.RenkimLetterCode;
                }
            }

            model.PayName = source.PayName;
            model.PaymentInformation = source.PaymentInfo;
            model.ElectronicPayment = source.CreditCardStatement;
            model.PayInPerson = source.PayInPersonStatement;
            model.SpecialParagraph1 = source.SpecialParagraph1;
            model.SpecialParagraph2 = source.SpecialParagraph2;

            model.LetterNameSpanish = source.LetterNameSpanish;
            model.PaymentInformationSpanish = source.PaymentInfoSpanish;
            model.ElectronicPaymentSpanish = source.CreditCardStatementSpanish;
            model.PayInPersonSpanish = source.PayInPersonStatementSpanish;
            model.SpecialParagraph1Spanish = source.SpecialParagraph1Spanish;
            model.SpecialParagraph2Spanish = source.SpecialParagraph2Spanish;

            var subjurisdictionLookup = jurisdiction.Subjurisdictions.ToDictionary(x => x.Key);

            model.Subjurisdictions = source.SelectedSubjurisdictionKeys is null ? Array.Empty<KeyAndDescriptionReactModel>() : source.SelectedSubjurisdictionKeys.Where(x=> subjurisdictionLookup.ContainsKey(x)).Select(x=>new KeyAndDescriptionReactModel(subjurisdictionLookup[x])).ToArray();

            model.FilterBySubjurisdiction = new KeyAndDescriptionReactModel(RequireExcludeNone.GetFor(source.RequireExcludeAccountsWithSelectedSubjurisdictions).OrDefault());
            model.RequireExcludeAccountsSubjurisdictions = source.RequireExcludeAccountsSubjurisdictionKeys is null ? Array.Empty<KeyAndDescriptionReactModel>() : source.RequireExcludeAccountsSubjurisdictionKeys.Where(x => subjurisdictionLookup.ContainsKey(x)).Select(x => new KeyAndDescriptionReactModel(subjurisdictionLookup[x])).ToArray();

            model.Comments = source.Comments;

            model.TaxYearFilterType = new KeyAndDescriptionReactModel(TaxYearFilterType.GetFor(source.TaxRecordFilterType));
            model.TaxYearBegin = source.FilterTaxRecordsStartYear.ToString();
            model.TaxYearEnd = source.FilterTaxRecordsEndYear.ToString();

            model.SpecificYearSelection = source.SpecificYearSelection;
            model.CannotHaveTaxesBefore = source.CannotOweAnyTaxesBefore.ToString();
            model.CannotHaveTaxesAfter = source.CannotOweAnyTaxesAfter.ToString();
            model.MostRecentTaxesAfter = source.MostRecentTaxesMustBeAfter.ToString();
            model.RealTaxBefore = source.RealPropertyTypeCannotOweAnyTaxesBefore.ToString();
            model.RealTaxAfter = source.RealPropertyTypeMostRecentTaxesMustBeAfter.ToString();
            model.PersonalTaxBefore = source.PersonalPropertyTypeCannotOweAnyTaxesBefore.ToString();
            model.PersonalTaxAfter = source.PersonalPropertyTypeMostRecentTaxesMustBeAfter.ToString();
            model.OilTaxBefore = source.OilPropertyTypeCannotOweAnyTaxesBefore.ToString();
            model.OilTaxAfter = source.OilPropertyTypeMostRecentTaxesMustBeAfter.ToString();
            model.OtherTaxBefore = source.OtherPropertyTypeCannotOweAnyTaxesBefore.ToString();
            model.OtherTaxAfter = source.OtherPropertyTypeMostRecentTaxesMustBeAfter.ToString();
            model.UnknownTaxBefore = source.UnknownPropertyTypeCannotOweAnyTaxesBefore.ToString();
            model.UnknownTaxAfter = source.UnknownPropertyTypeMostRecentTaxesMustBeAfter.ToString();
            model.MobileHomeTaxBefore = source.MobileHomePropertyTypeCannotOweAnyTaxesBefore.ToString();
            model.MobileHomeTaxAfter = source.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.ToString();

            model.CurrentYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(source.CurrentYearRequirement));
            model.PriorYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(source.PriorYearRequirement));

            model.PropertyTypes = source.PropertyAccountTypes is null ? Array.Empty<KeyAndDescriptionReactModel>() : source.PropertyAccountTypes.Select(x=>new KeyAndDescriptionReactModel(PropertyAccountType.GetFor(x))).ToArray();
            model.IncludeInvalidNames = source.IncludeInvalidNames;
            model.IncludeBankruptcyAccounts = source.IncludeBankruptcyAccounts;
            model.NonDelinquentTaxRecords = source.IncludeNonDelinquentTaxRecords;
            model.NotSubjectToAttorneyFees = source.IncludeNotSubjectToAttorneyFees;

            model.Holds = source.HoldKeys is null ? Array.Empty<string>() : source.HoldKeys.ToArray();
            model.TaxAmountGreaterThan = source.TaxAmountGreaterThan.ToString();
            model.HasFiles = !(source.Files is null) && source.Files.Any();

            var jurisdictionDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            if (jurisdictionDefault is null)
            {
                model.ContactPhone = null;
                model.ContactFax = null;
            }
            else
            {
                model.ContactName = jurisdictionDefault.MassMailContactName;
                model.ContactType = jurisdictionDefault.MassMailContactType;
                model.ContactEmail = jurisdictionDefault.MassMailEmail;
                model.ContactPhone = jurisdictionDefault.MassMailPhoneInfo;
                model.ContactFax = jurisdictionDefault.MassMailFaxInfo;
                model.Instructions = jurisdictionDefault.MassMailInstructions;
            }

            if (!(source.Events is null))
            {
                model.Events = source.Events
                    .OrderByDescending(x=>x.TransactionDate)
                    .Select(x=>GetWorkOrderEventModel(x, source.Number))
                    .ToList();

                model.EventComments = source.Events
                    .Where(x => !string.IsNullOrEmpty(x.Comments))
                    .Select(GetEventCommentModel)
                    .ToList();
            }
        }

        private static EventCommentModel GetEventCommentModel(WorkOrderEvent x)
        {
            return new EventCommentModel
            {
                Comment = x.Comments,
                TransactionDate = x.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String()
            };
        }

        private static WorkOrderEventModel GetWorkOrderEventModel(WorkOrderEvent workOrderEvent, string workOrderNumber)
        {
            var workOrderEventModel = new WorkOrderEventModel();
            workOrderEventModel.TransactionDate = workOrderEvent.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String();
            workOrderEventModel.RunType = workOrderEvent.RunType is null ? new KeyAndDescriptionReactModel("", "") : new KeyAndDescriptionReactModel(MassMailRunType.GetFor(workOrderEvent.RunType));
            workOrderEventModel.EnvelopeCount = workOrderEvent.EnvelopeCount.ToString();
            workOrderEventModel.LetterCount = workOrderEvent.LetterCount.ToString();
            workOrderEventModel.PropertyCount = workOrderEvent.PropertyCount.ToString();
            workOrderEventModel.TotalBaseTax = workOrderEvent.TotalBaseTax.ToString();
            workOrderEventModel.TotalCalculatedTax = workOrderEvent.TotalCalculatedTax.ToString();
            workOrderEventModel.DataLoadEventName = workOrderEvent.MassMailReportOptions?.DataLoadEvent?.DisplayName ?? "n/a";
            workOrderEventModel.Id = workOrderEvent.CreateId(workOrderNumber);
            return workOrderEventModel;
        }


        protected override WorkOrderModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkOrderModel>
        {
            public Request([NotNull] RavenWorkOrder source)
            {
                Source = source;
            }

            public RavenWorkOrder Source { get; }
        }
    }
}