using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class LetterTemplateModel //: IHaveSharedLetterTemplateFields
    {
        public string Id { get; set; }
        public bool IsActive { get; set; } = true;
        public string Name { get; set; }
        public string Description { get; set; } = "";
        public string RenkimLetterCode { get; set; }
        public string MaxAccounts { get; set; } = "";

        [TsNull]
        public KeyAndDescriptionReactModel TaxYearFilterType { get; set; } = new KeyAndDescriptionReactModel(Domain.NamedConstants.TaxYearFilterType.GetDefault());
        [TsNull]
        public string TaxYearBegin { get; set; }
        [TsNull]
        public string TaxYearEnd { get; set; }


        public bool SpecificYearSelection { get; set; }
        [TsNull]
        public KeyAndDescriptionReactModel PriorYearRequirement { get; set; }
        [TsNull]
        public KeyAndDescriptionReactModel CurrentYearRequirement { get; set; }

        [TsNull]
        public string CannotHaveTaxesBefore { get; set; }
        [TsNull]
        public string CannotHaveTaxesAfter { get; set; }
        [TsNull]
        public string MostRecentTaxesAfter { get; set; }

        [TsNull]
        public string RealTaxBefore { get; set; }
        [TsNull]
        public string RealTaxAfter { get; set; }
        [TsNull]
        public string PersonalTaxBefore { get; set; }
        [TsNull]
        public string PersonalTaxAfter { get; set; }
        [TsNull]
        public string OilTaxBefore { get; set; }
        [TsNull]
        public string OilTaxAfter { get; set; }
        [TsNull]
        public string MobileHomeTaxBefore { get; set; }
        [TsNull]
        public string MobileHomeTaxAfter { get; set; }
        [TsNull]
        public string OtherTaxBefore { get; set; }
        [TsNull]
        public string OtherTaxAfter { get; set; }
        [TsNull]
        public string UnknownTaxBefore { get; set; }
        [TsNull]
        public string UnknownTaxAfter { get; set; }


        public IList<KeyAndDescriptionReactModel> PropertyTypes { get; set; } = new List<KeyAndDescriptionReactModel>();

        public bool IncludeBankruptcyAccounts { get; set; }

        [TsNotNull]
        public KeyAndDescriptionReactModel ActiveSuits { get; set; } = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetDefault());
        [TsNotNull]
        public KeyAndDescriptionReactModel Judgments { get; set; } = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetDefault());

        [TsNotNull]
        public KeyAndDescriptionReactModel HalfPayType { get; set; } = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.Accounts);
        [TsNotNull]
        public KeyAndDescriptionReactModel QuarterPayType { get; set; } = new KeyAndDescriptionReactModel(AccountsOrTaxRecords.TaxRecords);
        [TsNotNull]
        public KeyAndDescriptionReactModel HalfPayInclude { get; set; } = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetDefault());
        [TsNotNull]
        public KeyAndDescriptionReactModel QuarterPayInclude { get; set; } = new KeyAndDescriptionReactModel(IncludeExcludeOnly.GetDefault());

        public bool NonDelinquentTaxRecords { get; set; }
        public bool NotSubjectToAttorneyFees { get; set; }


        public IList<string> Holds { get; set; }


        public int DisplayOrderNumber { get; set; }
        [TsNull]
        public string TaxCodeYear { get; set; }
        [TsNull]
        public string TaxCodeDate { get; set; }
        [TsNull]
        public string DeadlineDate { get; set; }
        public bool CalculateDeadlineDate { get; set; }
        public bool IncludeSpanish { get; set; }
    }
}