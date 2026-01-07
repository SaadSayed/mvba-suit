using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("Letter Template")]
    [RavenDbCollectionName("LetterTemplate")]
	public class RavenLetterTemplate : IHaveStringId, IDisplayOrder
    {
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(100)]
        [NotNull]
        public string Name { get; set; } = "";
		public bool Active { get; set; }
        public bool IncludeSpanish { get; set; }
		public int DisplayOrderNumber { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string TaxRecordFilterType { get; set; } = "";
		public string CurrentYearRequirement { get; set; }
        public string ControlNumber { get; set; }
		public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenLetterTemplate>();
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string HalfPay { get; set; } = "";
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string HalfPayType { get; set; } = "";
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string QuarterPay { get; set; } = "exclude";
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string QuarterPayType { get; set; } = "accounts";

		[CanBeNull]
		// ReSharper disable once NotNullMemberIsNotInitialized
		public IList<string> HoldKeys { get; set; }
		public bool IncludeBankruptcyAccounts { get; set; }
		public int? FilterTaxRecordsStartYear { get; set; }
		public int? FilterTaxRecordsEndYear { get; set; }
		public bool SpecificYearSelection { get; set; }
		public string PriorYearRequirement { get; set; }
		[CanBeNull]
		// ReSharper disable once NotNullMemberIsNotInitialized
		public IList<string> PropertyAccountTypes { get; set; }
		public bool IncludeNonDelinquentTaxRecords { get; set; }
		public string Description { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string ActiveSuits { get; set; } = "";
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string Judgments { get; set; } = "";
		public int? CannotOweAnyTaxesBefore { get; set; }
		public int? CannotOweAnyTaxesAfter { get; set; }
		public int? MostRecentTaxesMustBeAfter { get; set; }
		public int? RealPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? RealPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? PersonalPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? PersonalPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? OilPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? OilPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? OtherPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? OtherPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? UnknownPropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? UnknownPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public int? MobileHomePropertyTypeCannotOweAnyTaxesBefore { get; set; }
		public int? MobileHomePropertyTypeMostRecentTaxesMustBeAfter { get; set; }
		public bool IncludeNotSubjectToAttorneyFees { get; set; }
		public int? MaxNumberOfAccountsPerLetter { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string RenkimLetterCode { get; set; } = "";

        public string TaxCodeDate { get; set; }
        public string TaxCodeYear { get; set; }
        public string DeadlineDate { get; set; }
        public bool CalculateDeadlineDate { get; set; }
	}
}