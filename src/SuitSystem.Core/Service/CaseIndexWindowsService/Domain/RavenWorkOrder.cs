using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("Work Order")]
    [RavenDbCollectionName("WorkOrder")]
	[Serializable]
	public class RavenWorkOrder : IHaveStringId, IHaveCurrentAndPriorYearRequirements
	{
        private DateTime? _letterDate;
        private DateTime? _jobCompleteDate;
        private DateTime _requestDate;
        private DateTime? _updateCompleteDate;
        private DateTime? _dateMailed;
        private DateTime? _cutOffDate;
        private DateTime? _deadlineDate;

        public string Id => Number.ToFullyQualifiedRavenDbId<RavenWorkOrder>();
		public string AlteringUserLoginName { get; set; }
		public int CalculationMonth { get; set; }
		public int CalculationYear { get; set; }
        [CanBeNull]
        public string Comments { get; set; }
        public DateTime? CutOffDate
        {
            get => _cutOffDate;
            set => _cutOffDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public DateTime? DeadlineDate
        {
            get => _deadlineDate;
            set => _deadlineDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [CanBeNull]
        public IList<WorkOrderEvent> Events { get; set; }
		public IList<WorkOrderFile> Files { get; set; }
		public bool IncludeCorrectionNotice { get; set; }
        public DateTime? JobCompleteDate
        {
            get => _jobCompleteDate;
            set => _jobCompleteDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public string JurisdictionCode { get; set; }
        public DateTime? LetterDate
        {
            get => _letterDate;
            set => _letterDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [CanBeNull]
		public RavenUsAddress LetterHeadAddress { get; set; }
		public string LetterPhone { get; set; }
		public string LetterTemplate { get; set; }
		public string MassMailTemplate { get; set; }
		public string Number { get; set; }
		public int NumberOfMonths { get; set; }
		public string ReportComments { get; set; }
        public DateTime RequestDate
        {
            get => _requestDate;
            set => _requestDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public string RequestingUserLoginName { get; set; }
		[CanBeNull]
		public RavenUsAddress ReturnAddress { get; set; }
		[CanBeNull]
		public IList<string> SelectedSubjurisdictionKeys { get; set; }
		public DateTime? TaxCodeDate { get; set; }
		public int? TaxCodeYear { get; set; }
        public DateTime? UpdateCompleteDate
        {
            get => _updateCompleteDate;
            set => _updateCompleteDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public string DeliveryPoint { get; set; }
		public string CheckDigit { get; set; }

		public string TaxRecordFilterType { get; set; }
		public string CurrentYearRequirement { get; set; }
		public string HalfPay { get; set; }
		public string HalfPayType { get; set; }
		public string QuarterPay { get; set; }
		public string QuarterPayType { get; set; }
		[CanBeNull]
		public IList<string> HoldKeys { get; set; }
		public bool IncludeBankruptcyAccounts { get; set; }
		public string ActiveSuits { get; set; }
		public string Judgments { get; set; }
		public int? FilterTaxRecordsStartYear { get; set; }
		public int? FilterTaxRecordsEndYear { get; set; }
		public bool SpecificYearSelection { get; set; }
		public string PriorYearRequirement { get; set; }
		[CanBeNull]
		public IList<string> PropertyAccountTypes { get; set; }
		public bool IncludeNonDelinquentTaxRecords { get; set; }
		public bool IncludeNotSubjectToAttorneyFees { get; set; }
		public int CurrentYear { get; set; }
		public string Returns { get; set; }
		public bool IncludeInvalidNames { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string LetterName { get; set; } = null;
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string PayName { get; set; } = null;
        [CanBeNull]
        public string PaymentInfo { get; set; }
        [CanBeNull]
        public string CreditCardStatement { get; set; }
        [CanBeNull]
        public string PayInPersonStatement { get; set; }
        [CanBeNull]
        public string SpecialParagraph1 { get; set; }
        [CanBeNull]
        public string SpecialParagraph2 { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string LetterNameSpanish { get; set; } = null;
        [CanBeNull]
        public string PaymentInfoSpanish { get; set; }
        [CanBeNull]
        public string CreditCardStatementSpanish { get; set; }
        [CanBeNull]
        public string PayInPersonStatementSpanish { get; set; }
        [CanBeNull]
        public string SpecialParagraph1Spanish { get; set; }
        [CanBeNull]
        public string SpecialParagraph2Spanish { get; set; }
        public decimal TaxAmountGreaterThan { get; set; }
		public int NumberOfAccountsPerLetter { get; set; }
		public int NumberOfLettersPerEnvelope { get; set; }
		public string JurisdictionName { get; set; }
		public bool HasFirstRun { get; set; }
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
		public int WorkOrderFileCount { get; set; }

		[CanBeNull]
		public string RequireExcludeAccountsWithSelectedSubjurisdictions { get; set; }
		[CanBeNull]
		public IList<string> RequireExcludeAccountsSubjurisdictionKeys { get; set; }
        public decimal? MinimumTaxAmount { get; set; }
        [CanBeNull]
        public string JurisdictionLetterDefaultId { get; set; }
        public DateTime? DateMailed
        {
            get => _dateMailed;
            set => _dateMailed = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
    }
}