using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [RavenDbCollectionName("SuitCase")]
	public class RavenSuitCase : RavenAggregateRoot
    {
        private DateTime? _dateFiled;
        private DateTime? _judgmentDate;
        private DateTime _createDate;
        private DateTime? _bankruptciesLastChecked;
        private DateTime? _taxesLastChecked;
        private DateTime? _caseAlertDate;
        [NotNull]
        public RavenSuitDefendantAnswer[] Answers { get; set; } = {};
        [NotNull]
        public RavenSuitCaseHistory[] CaseHistory { get; set; } = {};
		public int CaseId { get; set; }
        [CanBeNull]
		public string CauseListControlNumber { get; set; }
        [CanBeNull]
        public string CauseNumber { get; set; }
        [NotNull]
		public string CauseNumberWithFallBackControlNumber => CauseNumberWithoutPunctuation ?? ControlNumber;
		public DateTime DateFiledWithFallBackDateCreated => DateFiled ?? CreateDate;
        public DateTime DateFiledWithFallBackDateCreated_DateOnly => DateFiledWithFallBackDateCreated.Date;
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ControlNumber { get; set; } = null;
        public DateTime? DateFiled
        {
            get => _dateFiled;
            set => _dateFiled = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public DateTime? JudgmentDate
        {
            get => _judgmentDate;
            set => _judgmentDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public DateTime CreateDate
        {
            get => _createDate;
            set => _createDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public DateTime CreateDate_DateOnly => CreateDate.Date;
        [NotNull]
		public string[] Jurisdictions { get; set; } = {};
        [CanBeNull]
        public string DefendantStyling { get; set; }
        [NotNull]
		public RavenSuitEFileTexasCaseFilingEnvelope[] EFileTexasCaseFilingEnvelopes { get; set; } = {};
		public int FilingCountyId { get; set; }
		public int FilingCourtId { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string CaseStatus { get; set; } = null;
        [CanBeNull]
        public string JudgmentType { get; set; }
		public bool Inactive { get; set; }

        [CanBeNull]
        public string PlaintiffStyling { get; set; }
		// ReSharper disable once MemberCanBePrivate.Global
        [NotNull]
		public string Styling => $"{PlaintiffStyling} vs. {DefendantStyling}";
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string SuitType { get; set; } = null;

        [NotNull]
		public ICollection<RavenSuitCaseTract> GetActiveTracts()
		{
			return IoCUtility.GetInstance<IMediator>().Send(new GetSuitCaseActiveTractsOrderedByDisplayOrderNumber.Request(this)).Result;
		}

        [CanBeNull]
        public string CauseNumberWithoutPunctuation => CauseNumber is null ? null : new string(CauseNumber.Where(char.IsLetterOrDigit).ToArray());

        [NotNull]
		public ICollection<RavenSuitCaseDefendant> GetActiveDefendants()
		{
			return IoCUtility.GetInstance<IMediator>().Send(new GetSuitCaseActiveDefendantsOrderedByDisplayOrderNumber.Request(this)).Result;
		}

        [NotNull]
		public string GetCaseDetails()
		{
			return $"{GetCaseNumber()}: {Styling}";
		}
		
        [NotNull]
		public string AnswerIds
		{
			get { return string.Join(" ", Answers.Select(x => x.AnswerId)); }
		}

        [NotNull]
		public string[] LastOutcomes { get; set; } = {};

        [NotNull]
        public string[] AllOutcomes { get; set; } = {};

        [CanBeNull]
		public DateTime? MinCitationDate
		{
			get
			{
				if (CitationDates is null)
				{
					return null;
				}
				if (!CitationDates.Any())
				{
					return null;
				}
				return CitationDates.OrderBy(x => x).First().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
			}
		}

        [CanBeNull]
		public DateTime? LastCitationCreateDate
		{
			get
			{
				if (CitationDates is null)
				{
					return null;
				}
				if (!CitationDates.Any())
				{
					return null;
				}
				var result = CitationDates.OrderByDescending(x => x).First().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				return result;
			}
		}

        [CanBeNull]
		public DateTime[] CitationDates { get; set; }

        [NotNull]
		public int[] LinkedBankruptcyCaseIds { get; set; } = {};
        [NotNull]
        public string[] LinkedBankruptcyCaseNumbers { get; set; } = {};
        [NotNull]
        public string BankruptcyCaseIds => string.Join(" ", LinkedBankruptcyCaseIds);
        [NotNull]
        public string BankruptcyCaseNumbers => string.Join(" ", LinkedBankruptcyCaseNumbers);

		public decimal JudgmentTotalDue { get; set; }
		public bool ShouldBeDeleted { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime? BankruptciesLastChecked
        {
            get => _bankruptciesLastChecked;
            set => _bankruptciesLastChecked = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public DateTime? TaxesLastChecked
        {
            get => _taxesLastChecked;
            set => _taxesLastChecked = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }

        [NotNull]
        public string GetCaseNumber()
		{
			return string.IsNullOrEmpty(CauseNumber) ? ControlNumber : CauseNumber;
		}
		public override int GetDbId()
		{
			return CaseId;
		}

        [CanBeNull]
        public string CaseAlert { get; set; }
        public DateTime? CaseAlertDate
        {
            get => _caseAlertDate;
            set => _caseAlertDate = value.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [CanBeNull]
        public string CaseAlertUserKey { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        public RavenSuitCaseFee[] CaseFees { get; set; } = {};
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        public RavenSuitParty[] Parties { get; set; } = {};
        [NotNull]
        public string[] CitationServiceTypes { get; set; } = {};

        [CanBeNull]
        public string LegalAssistantKey { get; set; }
    }
}