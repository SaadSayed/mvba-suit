using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenWorkOrder : RequestHandler<PopulateRavenWorkOrder.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateRavenWorkOrder(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateWorkOrderFields source, RavenWorkOrder destination)
        {

            if (!source.PropertyTypes.HasValidNamedConstantKeys<PropertyAccountType>(nameof(IHaveWorkOrderOptionFields.PropertyTypes), out var alert))
            {
                return alert;
            }
            if (!source.Holds.HasValidHoldKeys(nameof(IHaveWorkOrderOptionFields.Holds), out alert))
            {
                return alert;
            }
            if (!(source.TaxYearBegin is null) && !source.TaxYearBegin.IsValidYear(nameof(IHaveWorkOrderOptionFields.TaxYearBegin), out alert))
            {
                return alert;
            }
            if (!(source.TaxYearEnd is null) && !source.TaxYearEnd.IsValidYear(nameof(IHaveWorkOrderOptionFields.TaxYearEnd), out alert))
            {
                return alert;
            }

            if (!(source.CannotHaveTaxesBefore is null) && !source.CannotHaveTaxesBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.CannotHaveTaxesBefore), out alert))
            {
                return alert;
            }
            if (!(source.CannotHaveTaxesAfter is null) && !source.CannotHaveTaxesAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.CannotHaveTaxesAfter), out alert))
            {
                return alert;
            }

            if (!(source.RealTaxBefore is null) && !source.RealTaxBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.RealTaxBefore), out alert))
            {
                return alert;
            }
            if (!(source.RealTaxAfter is null) && !source.RealTaxAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.RealTaxAfter), out alert))
            {
                return alert;
            }

            if (!(source.PersonalTaxBefore is null) && !source.PersonalTaxBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.PersonalTaxBefore), out alert))
            {
                return alert;
            }
            if (!(source.PersonalTaxAfter is null) && !source.PersonalTaxAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.PersonalTaxAfter), out alert))
            {
                return alert;
            }

            if (!(source.OilTaxBefore is null) && !source.OilTaxBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.OilTaxBefore), out alert))
            {
                return alert;
            }
            if (!(source.OilTaxAfter is null) && !source.OilTaxAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.OilTaxAfter), out alert))
            {
                return alert;
            }

            if (!(source.MobileHomeTaxBefore is null) && !source.MobileHomeTaxBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.MobileHomeTaxBefore), out alert))
            {
                return alert;
            }
            if (!(source.MobileHomeTaxAfter is null) && !source.MobileHomeTaxAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.MobileHomeTaxAfter), out alert))
            {
                return alert;
            }

            if (!(source.OtherTaxBefore is null) && !source.OtherTaxBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.OtherTaxBefore), out alert))
            {
                return alert;
            }
            if (!(source.OtherTaxAfter is null) && !source.OtherTaxAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.OtherTaxAfter), out alert))
            {
                return alert;
            }

            if (!(source.UnknownTaxBefore is null) && !source.UnknownTaxBefore.IsValidYear(nameof(IHaveWorkOrderOptionFields.UnknownTaxBefore), out alert))
            {
                return alert;
            }
            if (!(source.UnknownTaxAfter is null) && !source.UnknownTaxAfter.IsValidYear(nameof(IHaveWorkOrderOptionFields.UnknownTaxAfter), out alert))
            {
                return alert;
            }

            if (!source.TaxYearFilterType.IsValidNamedConstantKey<TaxYearFilterType>(nameof(IHaveWorkOrderOptionFields.TaxYearFilterType), out alert))
            {
                return alert;
            }
            if (!(source.CurrentYearRequirement is null) && !source.CurrentYearRequirement.IsValidNamedConstantKey<MustMustNotMay>(nameof(IHaveWorkOrderOptionFields.CurrentYearRequirement), out alert))
            {
                return alert;
            }
            if (!(source.PriorYearRequirement is null) && !source.PriorYearRequirement.IsValidNamedConstantKey<MustMustNotMay>(nameof(IHaveWorkOrderOptionFields.PriorYearRequirement), out alert))
            {
                return alert;
            }
            if (!source.ActiveSuits.IsValidNamedConstantKey<IncludeExcludeOnly>(nameof(IHaveWorkOrderOptionFields.ActiveSuits), out alert))
            {
                return alert;
            }
            if (!source.Judgments.IsValidNamedConstantKey<IncludeExcludeOnly>(nameof(IHaveWorkOrderOptionFields.Judgments), out alert))
            {
                return alert;
            }
            if (!source.HalfPayInclude.IsValidNamedConstantKey<IncludeExcludeOnly>(nameof(IHaveWorkOrderOptionFields.HalfPayInclude), out alert))
            {
                return alert;
            }
            if (!source.QuarterPayInclude.IsValidNamedConstantKey<IncludeExcludeOnly>(nameof(IHaveWorkOrderOptionFields.QuarterPayInclude), out alert))
            {
                return alert;
            }
            if (!source.HalfPayType.IsValidNamedConstantKey<AccountsOrTaxRecords>(nameof(IHaveWorkOrderOptionFields.HalfPayType), out alert))
            {
                return alert;
            }
            if (!source.QuarterPayType.IsValidNamedConstantKey<AccountsOrTaxRecords>(nameof(IHaveWorkOrderOptionFields.QuarterPayType), out alert))
            {
                return alert;
            }

            destination.TaxCodeYear = source.TaxCodeYear.TryGetYear();
            destination.TaxCodeDate = source.TaxCodeDate.TryGetDate().TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            destination.CalculationYear = source.CalculationYear.GetYear();
            destination.CalculationMonth = _mediator.Send(new GetMonth.Request(int.Parse(source.CalculationMonth))).Result.MonthNumber;

            destination.AlteringUserLoginName = _mediator.CurrentUser().LoginName;
            destination.IncludeCorrectionNotice = source.CorrectionNotice;

            destination.NumberOfMonths = int.TryParse(source.NumberOfMonths, out var numberOfMonths) ? numberOfMonths : 0;
            destination.SelectedSubjurisdictionKeys = source.Subjurisdictions;

            destination.MassMailTemplate = "Letter Report.rtf";

            destination.TaxRecordFilterType = source.TaxYearFilterType;
            destination.FilterTaxRecordsStartYear = source.TaxYearBegin.TryGetYear();
            destination.FilterTaxRecordsEndYear = source.TaxYearEnd.TryGetYear();
            destination.SpecificYearSelection = source.SpecificYearSelection;
            destination.CannotOweAnyTaxesBefore = source.CannotHaveTaxesBefore.TryGetYear();
            destination.CannotOweAnyTaxesAfter = source.CannotHaveTaxesAfter.TryGetYear();
            destination.MostRecentTaxesMustBeAfter = source.MostRecentTaxesAfter.TryGetYear();
            destination.RealPropertyTypeCannotOweAnyTaxesBefore = source.RealTaxBefore.TryGetYear();
            destination.RealPropertyTypeMostRecentTaxesMustBeAfter = source.RealTaxAfter.TryGetYear();
            destination.PersonalPropertyTypeCannotOweAnyTaxesBefore = source.PersonalTaxBefore.TryGetYear();
            destination.PersonalPropertyTypeMostRecentTaxesMustBeAfter = source.PersonalTaxAfter.TryGetYear();
            destination.OilPropertyTypeCannotOweAnyTaxesBefore = source.OilTaxBefore.TryGetYear();
            destination.OilPropertyTypeMostRecentTaxesMustBeAfter = source.OilTaxAfter.TryGetYear();
            destination.OtherPropertyTypeCannotOweAnyTaxesBefore = source.OtherTaxBefore.TryGetYear();
            destination.OtherPropertyTypeMostRecentTaxesMustBeAfter = source.OtherTaxAfter.TryGetYear();
            destination.UnknownPropertyTypeCannotOweAnyTaxesBefore = source.UnknownTaxBefore.TryGetYear();
            destination.UnknownPropertyTypeMostRecentTaxesMustBeAfter = source.UnknownTaxAfter.TryGetYear();
            destination.MobileHomePropertyTypeCannotOweAnyTaxesBefore = source.MobileHomeTaxBefore.TryGetYear();
            destination.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = source.MobileHomeTaxAfter.TryGetYear();

            destination.CurrentYearRequirement = source.CurrentYearRequirement;
            destination.PriorYearRequirement = source.PriorYearRequirement;
            destination.PropertyAccountTypes = source.PropertyTypes;
            destination.Returns = source.Returns;
            destination.IncludeInvalidNames = source.IncludeInvalidNames;
            destination.IncludeBankruptcyAccounts = source.IncludeBankruptcyAccounts;
            destination.ActiveSuits = source.ActiveSuits;
            destination.Judgments = source.Judgments;
            destination.HalfPayType = source.HalfPayType;
            destination.HalfPay = source.HalfPayInclude;
            destination.QuarterPayType = source.QuarterPayType;
            destination.QuarterPay = source.QuarterPayInclude;
            destination.IncludeNonDelinquentTaxRecords = source.NonDelinquentTaxRecords;
            destination.IncludeNotSubjectToAttorneyFees = source.NotSubjectToAttorneyFees;
            destination.HoldKeys = source.Holds;
            destination.DeadlineDate = source.DeadlineDate.TryGetDate();

            if (!(source.ReturnAddress is null))
            {
                destination.ReturnAddress = _mediator.Send(new ConvertToRavenUsAddress.Request(source.ReturnAddress)).Result;
                var accumailedReturnAddress = _mediator.Send(new GetAccumailedAddressForAngular.Request(source.ReturnAddress)).Result;
                destination.DeliveryPoint = accumailedReturnAddress.DeliveryPoint;
                destination.CheckDigit = accumailedReturnAddress.CheckDigit;
            }

            if (!(source.LetterheadAddress is null))
            {
                destination.LetterHeadAddress = _mediator.Send(new ConvertToRavenUsAddress.Request(source.LetterheadAddress)).Result;
            }

            destination.LetterPhone = source.LetterPhone;

            destination.LetterName = source.LetterName;
            destination.PayName = source.PayName;
            destination.PaymentInfo = source.PaymentInformation;
            destination.CreditCardStatement = source.ElectronicPayment;
            destination.PayInPersonStatement = source.PayInPerson;
            destination.SpecialParagraph1 = source.SpecialParagraph1;
            destination.SpecialParagraph2 = source.SpecialParagraph2;

            destination.LetterNameSpanish = source.LetterNameSpanish;
            destination.PaymentInfoSpanish = source.PaymentInformationSpanish;
            destination.CreditCardStatementSpanish = source.ElectronicPaymentSpanish;
            destination.PayInPersonStatementSpanish = source.PayInPersonSpanish;
            destination.SpecialParagraph1Spanish = source.SpecialParagraph1Spanish;
            destination.SpecialParagraph2Spanish = source.SpecialParagraph2Spanish;

            destination.RequireExcludeAccountsWithSelectedSubjurisdictions = source.FilterBySubjurisdiction;
            destination.RequireExcludeAccountsSubjurisdictionKeys = source.RequireExcludeAccountsSubjurisdictions;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.WorkOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateWorkOrderFields source, RavenWorkOrder workOrder)
            {
                Source = source;
                WorkOrder = workOrder;
            }

            public IHavePopulateWorkOrderFields Source { get; }
            public RavenWorkOrder WorkOrder { get; }
        }
    }
}