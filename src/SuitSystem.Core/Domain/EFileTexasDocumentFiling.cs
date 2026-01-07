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
	public class EFileTexasDocumentFiling : DomainEntity<EFileTexasDocumentFiling>, ICanSetEFileTexasCaseFilingEnvelope
	{
        [CanBeNull]
		private IList<EFileTexasDocument> _eFileTexasDocuments;
        [CanBeNull]
        private IPersistentList<EFileTexasDocument> _wrappedEFileTexasDocuments;

        [NotNull]
		public virtual IEnumerable<EFileTexasDocument> Attachments
		{
			get { return EFileTexasDocuments.Where(x => x.EFileTexasDocumentType == EFileTexasDocumentType.Attachment); }
		}

        [NotNull]
        public virtual IEnumerable<EFileTexasDocument> OtherDocuments
		{
			get { return EFileTexasDocuments.Where(x => x.EFileTexasDocumentType == EFileTexasDocumentType.OtherDocument); }
		}
		public virtual DateTime? DateCompleted { get; set; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual int DisplayOrderNumber { get; set; }

        [NotNull]
        public virtual IList<EFileTexasDocument> EFileTexasDocuments => (_wrappedEFileTexasDocuments ?? (_wrappedEFileTexasDocuments = SetupBeforeAndAfterActions(_eFileTexasDocuments)))
			.SetInternalList(_eFileTexasDocuments = _eFileTexasDocuments ?? new List<EFileTexasDocument>());
		// ReSharper disable once UnusedAutoPropertyAccessor.Global

		[TrimmedValueMaxLength(EFileTexasDocumentFilingMap.ErrorMessageMaxLength)]
        [CanBeNull]
		public virtual string ErrorMessage { get; set; }

        [TrimmedValueMaxLength(EFileTexasDocumentFilingMap.FilingNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string FilingName { get; set; } = ""; // not null in the db
		[TrimmedValueMaxLength(EFileTexasDocumentFilingMap.FilingSubmissionCommentMaxLength)]
        [CanBeNull]
		public virtual string FilingSubmissionComment { get; set; }
        [NotNull]
		public virtual EFileTexasDocument LeadDocument
		{
			get { return EFileTexasDocuments.First(x => x.EFileTexasDocumentType == EFileTexasDocumentType.LeadDocument); }
		}

		[TrimmedValueMaxLength(EFileTexasDocumentFilingMap.ReasonMaxLength)]
        [CanBeNull]
		public virtual string Reason { get; set; }

		[TrimmedValueMaxLength(EFileTexasDocumentFilingMap.ReviewCommentsMaxLength)]
        [CanBeNull]
		public virtual string ReviewComments { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasFilingStatus Status { get; set; } = null; // not null in the db
		public virtual DateTime StatusDate
		{
			get
			{
				if (!(DateCompleted is null))
				{
					return DateCompleted.Value;
				}
				if (!(EFileTexasCaseFilingEnvelope.DateCancelled is null))
				{
					return EFileTexasCaseFilingEnvelope.DateCancelled.Value;
				}
				if (!(EFileTexasCaseFilingEnvelope.DateSent is null))
				{
					return EFileTexasCaseFilingEnvelope.DateSent.Value;
				}
				if (!(EFileTexasCaseFilingEnvelope.DateQueued is null))
				{
					return EFileTexasCaseFilingEnvelope.DateQueued.Value;
				}
				return EFileTexasCaseFilingEnvelope.CreateDate;
			}
		}

        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { get; set; } = null;  // not null in the db

        [TrimmedValueMaxLength(EFileTexasDocumentFilingMap.FilingGuidMaxLength)]
        [CanBeNull]
        public virtual string FilingGuid { get; set; }

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetEFileTexasDocumentFiling
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.EFileTexasDocumentFiling = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.EFileTexasDocumentFiling = null);
		}
	}
}