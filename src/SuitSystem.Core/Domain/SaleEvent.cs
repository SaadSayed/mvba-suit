using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class SaleEvent : DomainEntity<SaleEvent>, ICanSetSale
	{
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        public virtual DateTime CreateDate { get; set; }
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(SaleEventMap.DetailsMaxLength)]
        [CanBeNull]
		public virtual string Details { get; set; }
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual DocumentType Document { get; set; } = DocumentType.None; // not null in the db
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SaleEventType Event { get; set; } = null; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
		public virtual DateTime EventDate { get; set; } // not null in the db
        [NaturalKey]
		public virtual int? ReferenceId { get; set; }
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Sale Sale { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual string LastActionMessage { get; set; } // not stored
        [CanBeNull]
	    public virtual Tract Tract { get; set; } // not stored
	}
}