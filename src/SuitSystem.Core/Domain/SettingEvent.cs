using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class SettingEvent : DomainEntity<SettingEvent>, ICanSetSetting
	{
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
		public virtual DateTime CreateDate { get; set; } // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(SettingEventMap.DetailsMaxLength)]
        [CanBeNull]
		public virtual string Details { get; set; }
		[NaturalKey]
        [RequiresNonNullValueForPersistence, NotNull]
		public virtual DocumentType Document { get; set; } = DocumentType.None; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SettingEventType Event { get; set; } = null; // not null in the db
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
		public virtual DateTime EventDate { get; set; } // not null in the db
		[NaturalKey]
		public virtual int? ReferenceId { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Setting Setting { get; set; } = null; // not null in the db
    }
}