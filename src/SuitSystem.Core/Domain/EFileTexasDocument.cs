using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Document")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasDocument : DomainEntity<EFileTexasDocument>, ICanSetEFileTexasDocumentFiling
	{
        [CanBeNull]
		private IPersistentList<EFileTexasLeadDocumentOptionalService> _wrappedOptionalServices;
        [CanBeNull]
        private IList<EFileTexasLeadDocumentOptionalService> _optionalServices;
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasDocumentFiling EFileTexasDocumentFiling { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual int DisplayOrderNumber { get; set; }
        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasDocumentMap.FileNameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string FileName { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(EFileTexasDocumentMap.DocumentTypeCodeMaxLength)]
        [CanBeNull]
		public virtual string DocumentTypeCode { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual LegalDocument LegalDocument { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasDocumentType EFileTexasDocumentType { get; set; } = null; // not null in the db
        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasDocumentMap.FilingComponentCodeMaxLength)]
        [CanBeNull]
		public virtual string FilingComponentCode { get; set; }
		[TrimmedValueMaxLength(EFileTexasDocumentMap.DescriptionMaxLength)]
        [CanBeNull]
		public virtual string Description { get; set; }
		[NaturalKey]
		public virtual bool Stamped { get; set; }
		public virtual DateTime CreateDate { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
        [NotNull]
		public virtual IList<EFileTexasLeadDocumentOptionalService> OptionalServices => (_wrappedOptionalServices ?? (_wrappedOptionalServices = SetupBeforeAndAfterActions(_optionalServices)))
			.SetInternalList(_optionalServices = _optionalServices ?? new List<EFileTexasLeadDocumentOptionalService>());

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
	where T : EFileTexasLeadDocumentOptionalService
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.EFileTexasDocument = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.EFileTexasDocument = null);
		}
	}
}