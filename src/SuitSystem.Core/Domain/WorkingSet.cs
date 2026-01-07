using System;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Working Set")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class WorkingSet : DomainEntity<WorkingSet>, IDisplayOrder
	{
		public virtual string DisplayName => $"{Name} ({WorkingSetType.OrDefault().Description})";
		public virtual bool IsCurrent { get; set; }
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(WorkingSetMap.NameMaxLength)]
        [NotNull]
        public virtual string Name { get; set; }
		[TrimmedValueMaxLength(WorkingSetMap.CommentMaxLength)]
		public virtual string Comment { get; set; }
		[NaturalKey]
		public virtual User Owner { get; set; }
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        public virtual int ReferenceId { get; set; }
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual WorkingSetType WorkingSetType { get; set; }
		public virtual int DisplayOrderNumber { get; set; }
        public virtual bool IsCaseInWorkingSet { get; set; }
		public virtual DateTime? CreateDate { get; set; }
		public virtual DateTime? SharedDate { get; set; }
		public virtual User CreatedBy { get; set; }
		public virtual User SharedBy { get; set; }
	}
}