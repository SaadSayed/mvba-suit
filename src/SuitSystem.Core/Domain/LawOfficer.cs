using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Law Officer")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class LawOfficer : DomainEntity<LawOfficer>, ICanBeInactive
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		public virtual Address Address { get; set; }
		[TrimmedValueMaxLength(LawOfficerMap.CommentMaxLength)]
        [CanBeNull]
		public virtual string Comment { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(LawOfficerMap.ContactNameMaxLength)]
        [CanBeNull]
		public virtual string ContactName { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(LawOfficerMap.DeputyNameMaxLength)]
        [CanBeNull]
		public virtual string DeputyName { get; set; }
        [CanBeNull]
		public virtual Phone Fax { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual LawOfficerType LawOfficerType { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        [TrimmedValueMaxLength(LawOfficerMap.NameMaxLength)]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        [CanBeNull]
		public virtual Phone Phone { get; set; }
		[NaturalKey]
		public virtual int? PrecinctNumber { get; set; }
		public virtual bool Inactive { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual bool IsServiceOfficer { get; set; }
		public virtual DateTime? DateLastUpdated { get; set; }
        [CanBeNull]
        public virtual User LastUpdatedBy { get; set; }
    }
}