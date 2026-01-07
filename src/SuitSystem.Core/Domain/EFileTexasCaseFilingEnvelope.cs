using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Filing")]
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasCaseFilingEnvelope : DomainEntity<EFileTexasCaseFilingEnvelope>, ICanSetCase
	{
        [CanBeNull]
		private IList<EFileTexasDocumentFiling> _eFileTexasDocumentFilings;
        [CanBeNull]
        private IList<EFileTexasCaseFilingEnvelopeServiceContact> _serviceContacts;
        [CanBeNull]
        private IList<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant> _subsequentFilingParticipants;
        [CanBeNull]
        private IPersistentList<EFileTexasDocumentFiling> _wrappedEFileTexasDocumentFilings;
        [CanBeNull]
        private IPersistentList<EFileTexasCaseFilingEnvelopeServiceContact> _wrappedServiceContacts;
        [CanBeNull]
        private IPersistentList<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant> _wrappedSubsequentFilingParticipants;

		public virtual DateTime CreateDate { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db

		public virtual DateTime? DateQueued { get; set; }
		public virtual DateTime? DateCancelled { get; set; }

		public virtual DateTime? DateSent { get; set; }
		[TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeMap.DocketIdMaxLength)]
        [CanBeNull]
		public virtual string DocketId { get; set; }
		public virtual DateTime? DocumentFiledDate { get; set; }
        [NotNull]
		public virtual IList<EFileTexasDocumentFiling> EFileTexasDocumentFilings => (_wrappedEFileTexasDocumentFilings ?? (_wrappedEFileTexasDocumentFilings = SetupBeforeAndAfterActions(_eFileTexasDocumentFilings)))
			.SetInternalList(_eFileTexasDocumentFilings = _eFileTexasDocumentFilings ?? new List<EFileTexasDocumentFiling>());
        [TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeMap.EnvelopeNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string EnvelopeName { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeMap.ErrorMessageMaxLength)]
        [CanBeNull]
		public virtual string ErrorMessage { get; set; }
		[TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeMap.FilingEnvelopeIdMaxLength)]
        [CanBeNull]
		public virtual string FilingEnvelopeId { get; set; }
		[TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeMap.FilingGuidMaxLength)]
        [CanBeNull]
		public virtual string FilingGuid { get; set; }
		public virtual DateTime LastUpdatedAt { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User LastUpdatedBy { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Attorney SigningAttorney { get; set; } = null; // not null in the db

        public virtual bool Locked => !(DateQueued is null) && string.IsNullOrEmpty(ErrorMessage) || !(DateSent is null);
		[TrimmedValueMaxLength(EFileTexasCaseFilingEnvelopeMap.MessageIdMaxLength)]
        [CanBeNull]
		public virtual string MessageId { get; set; }
        [NotNull]
		public virtual IList<EFileTexasCaseFilingEnvelopeServiceContact> ServiceContacts => (_wrappedServiceContacts ?? (_wrappedServiceContacts = SetupBeforeAndAfterActions(_serviceContacts)))
			.SetInternalList(_serviceContacts = _serviceContacts ?? new List<EFileTexasCaseFilingEnvelopeServiceContact>());

        [NotNull]
		public virtual EFileTexasEnvelopeStatus Status => EFileTexasEnvelopeStatus.GetFor(this);
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasEnvelopeServiceType ServiceType { get; set; } = null; // not null in the db
        public virtual DateTime StatusDate
		{
			get { return EFileTexasDocumentFilings.Max(x => x.StatusDate); }
		}

        [CanBeNull]
		public virtual User Submitter { get; set; } // can be null on drafts
        [CanBeNull]
		public virtual EFilingApi EFilingApi { get; set; } // can be null on drafts

        [NotNull]
		public virtual IList<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant> SubsequentFilingParticipants => (_wrappedSubsequentFilingParticipants ?? (_wrappedSubsequentFilingParticipants = SetupBeforeAndAfterActions(_subsequentFilingParticipants)))
			.SetInternalList(_subsequentFilingParticipants = _subsequentFilingParticipants ?? new List<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant>());
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in the db

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetEFileTexasCaseFilingEnvelope
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.EFileTexasCaseFilingEnvelope = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.EFileTexasCaseFilingEnvelope = null);
		}
	}
}