using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenLetterTemplate : RequestHandler<PopulateRavenLetterTemplate.Request, Alert>
    {
        private static Alert Populate(IHavePopulateLetterTemplateFields source, RavenLetterTemplate destination)
        {
            if (!source.IsValidRavenObject<RavenLetterTemplate>(out var alert))
            {
                return alert;
            }

            if (!source.Holds.HasValidHoldKeys(nameof(IHavePopulateLetterTemplateFields.Holds), out alert))
            {
                return alert;
            }

            if (!source.TaxYearBegin.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.TaxYearBegin), source.TaxYearEnd, nameof(IHavePopulateLetterTemplateFields.TaxYearEnd), out alert))
            {
                return alert;
            }

            if (!source.CannotHaveTaxesBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.CannotHaveTaxesBefore), source.CannotHaveTaxesAfter, nameof(IHavePopulateLetterTemplateFields.CannotHaveTaxesAfter), out alert))
            {
                return alert;
            }

            if (!source.RealTaxBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.RealTaxBefore), source.RealTaxAfter, nameof(IHavePopulateLetterTemplateFields.RealTaxAfter), out alert))
            {
                return alert;
            }

            if (!source.PersonalTaxBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.PersonalTaxBefore), source.PersonalTaxAfter, nameof(IHavePopulateLetterTemplateFields.PersonalTaxAfter), out alert))
            {
                return alert;
            }

            if (!source.OilTaxBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.OilTaxBefore), source.OilTaxAfter, nameof(IHavePopulateLetterTemplateFields.OilTaxAfter), out alert))
            {
                return alert;
            }

            if (!source.MobileHomeTaxBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.MobileHomeTaxBefore), source.MobileHomeTaxAfter, nameof(IHavePopulateLetterTemplateFields.MobileHomeTaxAfter), out alert))
            {
                return alert;
            }

            if (!source.OtherTaxBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.OtherTaxBefore), source.OtherTaxAfter, nameof(IHavePopulateLetterTemplateFields.OtherTaxAfter), out alert))
            {
                return alert;
            }

            if (!source.UnknownTaxBefore.IsValidYearRange(nameof(IHavePopulateLetterTemplateFields.UnknownTaxBefore), source.UnknownTaxAfter, nameof(IHavePopulateLetterTemplateFields.UnknownTaxAfter), out alert))
            {
                return alert;
            }

            destination.Name = source.Name;
            destination.Description = source.Description;
            destination.IncludeSpanish = source.IncludeSpanish;
            destination.TaxRecordFilterType = TaxYearFilterType.GetFor(source.TaxYearFilterType).OrDefault().Key;
            destination.FilterTaxRecordsStartYear = source.TaxYearBegin.TryGetYear();
            destination.FilterTaxRecordsEndYear = source.TaxYearEnd.TryGetYear();
            destination.SpecificYearSelection = source.SpecificYearSelection;
            destination.CurrentYearRequirement = MustMustNotMay.GetFor(source.CurrentYearRequirement).OrDefault().Key;
            destination.PriorYearRequirement = MustMustNotMay.GetFor(source.PriorYearRequirement).OrDefault().Key;
            destination.PropertyAccountTypes = GetPropertyAccountTypeReactListItemArray.TryGetSelected(source.PropertyTypes).Select(x => x.Key).ToList();
            destination.IncludeBankruptcyAccounts = source.IncludeBankruptcyAccounts;
            destination.ActiveSuits = IncludeExcludeOnly.GetFor(source.ActiveSuits).Key;
            destination.Judgments = IncludeExcludeOnly.GetFor(source.Judgments).Key;
            destination.HalfPayType = AccountsOrTaxRecords.GetFor(source.HalfPayType).Key;
            destination.HalfPay = IncludeExcludeOnly.GetFor(source.HalfPayInclude).Key;
            destination.QuarterPayType = AccountsOrTaxRecords.GetFor(source.QuarterPayType).Key;
            destination.QuarterPay = IncludeExcludeOnly.GetFor(source.QuarterPayInclude).Key;
            destination.IncludeNonDelinquentTaxRecords = source.NonDelinquentTaxRecords;
            destination.IncludeNotSubjectToAttorneyFees = source.NotSubjectToAttorneyFees;
            destination.HoldKeys = GetHoldsReactListItemArray.TryGetSelectedHolds(source.Holds).Select(x => x.Key).ToList();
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

            destination.MaxNumberOfAccountsPerLetter = int.TryParse(source.MaxAccounts, out var maxAccounts) ? maxAccounts : (int?)null;
            destination.RenkimLetterCode = source.RenkimLetterCode;
            destination.TaxCodeYear = source.TaxCodeYear;
            destination.TaxCodeDate = source.TaxCodeDate;
            destination.CalculateDeadlineDate = source.CalculateDeadlineDate;
            if (source.CalculateDeadlineDate)
            {
                destination.DeadlineDate = null;
            }
            else
            {
                destination.DeadlineDate = source.DeadlineDate;
            }

            return Alert.Empty();
        }

        
        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.LetterTemplate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateLetterTemplateFields source, RavenLetterTemplate letterTemplate)
            {
                Source = source;
                LetterTemplate = letterTemplate;
            }

            public IHavePopulateLetterTemplateFields Source { get; }
            public RavenLetterTemplate LetterTemplate { get; }
        }
    }
}