using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToLetterTemplateModel : RequestHandler<ConvertToLetterTemplateModel.Request, LetterTemplateModel>
    {
        private static LetterTemplateModel Convert([NotNull] RavenLetterTemplate source)
        {
            var currentHolds = source.HoldKeys ?? new List<string>();

            var destination = new LetterTemplateModel
            {
                PropertyTypes = Array.Empty<KeyAndDescriptionReactModel>(),
                IncludeBankruptcyAccounts = false,
                NonDelinquentTaxRecords = false,
                IncludeSpanish = false,
                Holds = currentHolds.ToArray(),
                QuarterPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.Accounts),
                QuarterPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.Exclude),
                HalfPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.Exclude),
                HalfPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.Accounts),
                ActiveSuits = new KeyAndDescriptionReactModel(IncludeExcludeOnly.Include),
                Judgments = new KeyAndDescriptionReactModel(IncludeExcludeOnly.Include),
                TaxYearFilterType = new KeyAndDescriptionReactModel(TaxYearFilterType.PriorToAndIncludingCurrentYear),
                CurrentYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.Must),
                PriorYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.Must),
                Id = source.ControlNumber
            };

            destination.IncludeSpanish = source.IncludeSpanish;
            destination.MaxAccounts = source.MaxNumberOfAccountsPerLetter.ToString();
            destination.IsActive = source.Active;
            destination.DisplayOrderNumber = source.DisplayOrderNumber;
            destination.Name = source.Name;
            destination.Id = source.ControlNumber;
            destination.Description = source.Description;
            if (!(source.TaxRecordFilterType is null))
            {
                destination.TaxYearFilterType = new KeyAndDescriptionReactModel(TaxYearFilterType.GetFor(source.TaxRecordFilterType));
            }

            destination.TaxYearBegin = GetYear(source.FilterTaxRecordsStartYear);
            destination.TaxYearEnd = GetYear(source.FilterTaxRecordsEndYear);
            destination.SpecificYearSelection = source.SpecificYearSelection;
            if (!(source.CurrentYearRequirement is null))
            {
                destination.CurrentYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(source.CurrentYearRequirement));
            }

            if (!(source.PriorYearRequirement is null))
            {
                destination.PriorYearRequirement = new KeyAndDescriptionReactModel(MustMustNotMay.GetFor(source.PriorYearRequirement));
            }

            destination.PropertyTypes = source.PropertyAccountTypes is null ? Array.Empty<KeyAndDescriptionReactModel>() : source.PropertyAccountTypes.Select(x=>new KeyAndDescriptionReactModel(PropertyAccountType.GetFor(x))).ToArray();
            destination.Holds = source.HoldKeys is null ? Array.Empty<string>() : source.HoldKeys.ToArray();
            destination.IncludeBankruptcyAccounts = source.IncludeBankruptcyAccounts;
            if (!(source.ActiveSuits is null))
            {
                destination.ActiveSuits = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.ActiveSuits));
            }

            if (!(source.Judgments is null))
            {
                destination.Judgments = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.Judgments));
            }

            if (!(source.HalfPay is null))
            {
                destination.HalfPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.HalfPay));
                destination.HalfPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(source.HalfPayType));
            }

            if (!(source.QuarterPay is null))
            {
                destination.QuarterPayInclude = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetFor(source.QuarterPay));
                destination.QuarterPayType = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.GetFor(source.QuarterPayType));
            }

            destination.NonDelinquentTaxRecords = source.IncludeNonDelinquentTaxRecords;
            destination.NotSubjectToAttorneyFees = source.IncludeNotSubjectToAttorneyFees;
            destination.CannotHaveTaxesBefore = GetYear(source.CannotOweAnyTaxesBefore);
            destination.CannotHaveTaxesAfter = GetYear(source.CannotOweAnyTaxesAfter);
            destination.MostRecentTaxesAfter = GetYear(source.MostRecentTaxesMustBeAfter);
            destination.RealTaxBefore = GetYear(source.RealPropertyTypeCannotOweAnyTaxesBefore);
            destination.RealTaxAfter = GetYear(source.RealPropertyTypeMostRecentTaxesMustBeAfter);
            destination.PersonalTaxBefore = GetYear(source.PersonalPropertyTypeCannotOweAnyTaxesBefore);
            destination.PersonalTaxAfter = GetYear(source.PersonalPropertyTypeMostRecentTaxesMustBeAfter);
            destination.OilTaxBefore = GetYear(source.OilPropertyTypeCannotOweAnyTaxesBefore);
            destination.OilTaxAfter = GetYear(source.OilPropertyTypeMostRecentTaxesMustBeAfter);
            destination.OtherTaxBefore = GetYear(source.OtherPropertyTypeCannotOweAnyTaxesBefore);
            destination.OtherTaxAfter = GetYear(source.OtherPropertyTypeMostRecentTaxesMustBeAfter);
            destination.UnknownTaxBefore = GetYear(source.UnknownPropertyTypeCannotOweAnyTaxesBefore);
            destination.UnknownTaxAfter = GetYear(source.UnknownPropertyTypeMostRecentTaxesMustBeAfter);
            destination.MobileHomeTaxBefore = GetYear(source.MobileHomePropertyTypeCannotOweAnyTaxesBefore);
            destination.MobileHomeTaxAfter = GetYear(source.MobileHomePropertyTypeMostRecentTaxesMustBeAfter);

            destination.RenkimLetterCode = source.RenkimLetterCode;
            destination.TaxCodeYear = source.TaxCodeYear;
            destination.TaxCodeDate = source.TaxCodeDate;
            destination.DeadlineDate = source.DeadlineDate;
            destination.CalculateDeadlineDate = source.CalculateDeadlineDate;

            return destination;
        }

        [CanBeNull]
        private static string GetYear(int? year)
        {
            if (year is null)
            {
                return null;
            }

            return year.ToString();
        }

        protected override LetterTemplateModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LetterTemplateModel>
        {
            public Request([NotNull] RavenLetterTemplate source)
            {
                Source = source;
            }

            public RavenLetterTemplate Source { get; }
        }
    }
}