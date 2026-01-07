using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;

using StringExtensions = SuitSystem.Core.Extensions.StringExtensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class BankruptcyActivityEvent
	{
        private DateTime? _eventDate;
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Event { get; set; } = null;
        public DateTime? EventDate
        {
            get => _eventDate;
            set => _eventDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [CanBeNull]
        public string Claimant { get; set; }	
	}

	[RavenDbCollectionName("BankruptcyCase")]
	public class RavenBankruptcyCase : RavenAggregateRoot
	{
        private DateTime? _suitsLastChecked;
        private DateTime? _taxesLastChecked;
        private DateTime? _dateFiled;
        private DateTime? _createDate;
        private DateTime? _chapterConversionDate;
        private DateTime? _statusDate;
        [JsonIgnore]
		public List<BankruptcyActivityEvent> ActivitiesWithDate => History
			.Where(x => DocumentType.GetFor(x.Document).Category == DocumentCategory.BankruptcyClaims || DocumentType.GetFor(x.Document).Category == DocumentCategory.BankruptcyObjectionsAndMotions)
			.GroupBy(x => new
			{
				x.ReferenceId,
				x.Document
			})
            .Select(x => x.ToList().OrderByDescending(y => y.EventDate).FirstOrDefault().ToNonNull())
			.Select(GetBankruptcyActivityEvent)
            .ToList();

        private BankruptcyActivityEvent GetBankruptcyActivityEvent(RavenBankruptcyCaseHistory x)
        {
            return new BankruptcyActivityEvent
            {
                Event = x.Document,
                EventDate = x.EventDate,
                Claimant = Claimants.FirstOrDefault(y => y.ClaimantId == x.ReferenceId)?.JurisdictionKey
            };
        }

        public List<string> ClaimsAndObjections
		{
			get
			{
				return History
					.Where(x => DocumentType.GetFor(x.Document).Category == DocumentCategory.BankruptcyClaims || DocumentType.GetFor(x.Document).Category == DocumentCategory.BankruptcyObjectionsAndMotions)
					.Select(x => x.Document).Distinct().ToList();
			}
		}

		public ICollection<RavenBankruptcyCaseTract> GetActiveTracts()
		{
			return IoCUtility.GetInstance<IMediator>().Send(new GetBankruptcyCaseActiveTractsOrderedByDisplayOrderNumber.Request(this)).Result;
		}

        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string AssetType { get; set; } = null;
		public int BankruptcyCaseId { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string CaseNumber { get; set; } = null;
        [NotNull]
        public RavenBankruptcyDebtorDBA[] OtherBusinessNames { get; set; } = {};
        [NotNull]
        public RavenBankruptcyParticipant[] Participants { get; set; } = {};
        [CanBeNull]
        public string CaseAlert { get; set; }
        [NotNull]
		public string DebtorNamesAndAliases => string.Join(" ", GetDebtorNamesAndAliasesList());

        [NotNull]
		public IList<string> GetDebtorNamesAndAliasesList()
		{
            var participants = Participants;
            var debtors = participants.Where(x => BankruptcyParticipantType.GetFor(x.ParticipantType) == BankruptcyParticipantType.Debtor).ToList();
            var names = debtors.Select(x => x.Name).Distinct();
            var aliases = debtors.SelectMany(x => x.OtherNames).Select(x => x.Name).Where(x => !string.IsNullOrEmpty(x));

            var businessAliases = OtherBusinessNames;
            var dbas = businessAliases.Select(x => x.Name).Where(x => !string.IsNullOrEmpty(x));
            var allNames = names.Concat(aliases).Concat(dbas)
                .SelectMany(x=>new[]{x, StringExtensions.RemoveSymbols(x)})
                .Distinct()
                .ToList();

            return allNames;
        }

        [NotNull]
		public string NonTrusteeParticipantNames
		{
			get
			{
				var participants = Participants;
				var names = participants.Where(x => BankruptcyParticipantType.GetFor(x.ParticipantType) != BankruptcyParticipantType.Trustee && BankruptcyParticipantType.GetFor(x.ParticipantType) != BankruptcyParticipantType.USTrustee)
					.SelectMany(x => new[]{x.Name, StringExtensions.RemoveSymbols(x.Name)})
					.Distinct();
				return string.Join(" ", names);
			}
		}
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime? SuitsLastChecked
        {
            get => _suitsLastChecked;
            set => _suitsLastChecked = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime? TaxesLastChecked
        {
            get => _taxesLastChecked;
            set => _taxesLastChecked = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }

        public override int GetDbId()
		{
			return BankruptcyCaseId;
		}

		[JsonIgnore]
        [NotNull]
		public string HashString
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var property in typeof(RavenBankruptcyCase).GetProperties().OrderBy(x=>x.Name))
				{
					if (property.Name ==  nameof(HashString) || // this property
					    property.Name ==  nameof(Hash) // uses this property
					    )
					{
						continue;
					}

					sb.Append(JsonReaderWriter.SerializeForComparison(property.GetValue(this)));
				}

				return sb.ToString();
			}
		}
		public int Hash => HashString.GetHashCode();
        public DateTime? DateFiled
        {
            get => _dateFiled;
            set => _dateFiled = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string CreatedBy { get; set; }
        public DateTime? CreateDate
        {
            get => _createDate;
            set => _createDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ChapterType { get; set; } = null;
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime? ChapterConversionDate
        {
            get => _chapterConversionDate;
            set => _chapterConversionDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Status { get; set; } = null;
        public DateTime? StatusDate
        {
            get => _statusDate;
            set => _statusDate = value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
        }
        public int CourtId { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string SigningAttorney { get; set; }
        [NotNull]
        public RavenBankruptcyCaseHistory[] History { get; set; } = {};
        [NotNull]
        public RavenBankruptcyAttorney[] Attorneys { get; set; } = {};
        [NotNull]
        public RavenBankruptcyClaimant[] Claimants { get; set; } = {};
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        public int[] LinkedCases { get; set; } = {};
		public bool HasPropertyAccounts { get; set; }
        [CanBeNull]
        public RavenBankruptcyCaseHistory AdminExpenseClaim
		{
			get { return History.Where(x => x.Document == DocumentType.AdminExpenseClaim.Key).OrderByDescending(x => x.EventDate).FirstOrDefault(); }
		}
        [CanBeNull]
        public RavenBankruptcyCaseHistory ProofOfClaim
		{
			get { return History.Where(x => x.Document == DocumentType.ProofOfClaim.Key).OrderByDescending(x => x.EventDate).FirstOrDefault(); }
		}
        [CanBeNull]
        public RavenBankruptcyCaseHistory NoticeOfAppearance
		{
			get { return History.Where(x => x.Document == DocumentType.NoticeOfAppearance.Key).OrderByDescending(x => x.EventDate).FirstOrDefault(); }
		}
        [CanBeNull]
        public RavenBankruptcyCaseHistory ObjectionToPlanChapter11
		{
			get { return History.Where(x => x.Document == DocumentType.ObjectionToPlanChapter11.Key).OrderByDescending(x => x.EventDate).FirstOrDefault(); }
		}
        [CanBeNull]
        public RavenBankruptcyCaseHistory ObjectionToPlanChapter12And13
		{
			get { return History.Where(x => x.Document == DocumentType.ObjectionToPlanChapter12And13.Key).OrderByDescending(x => x.EventDate).FirstOrDefault(); }
		}
        [CanBeNull]
        public RavenBankruptcyCaseHistory ResponseToObjectionToClaim
		{
			get { return History.Where(x => x.Document == DocumentType.ResponseToObjectionToClaim.Key).OrderByDescending(x => x.EventDate).FirstOrDefault(); }
		}

        [NotNull]
		public string[] PotentialClaimantKeys
		{
			get { return Claimants.Where(x => !x.IsFullClaimant).Select(x => x.JurisdictionKey).ToArray(); }
		}

        [NotNull]
		public string[] ClaimantKeys
		{
			get { return Claimants.Where(x => x.IsFullClaimant).Select(x => x.JurisdictionKey).ToArray(); }
		}
		public decimal TotalClaimed { get; set; }
		public decimal TotalDue { get; set; }
	}
}