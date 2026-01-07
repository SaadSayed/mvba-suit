using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class Clerk : DomainEntity<Clerk>, ICanSetCounty, ICanBeInactive
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		public virtual Address Address { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual ClerkType ClerkType { get; set; } = null; // not null in the db
        [CanBeNull]
		public virtual CourtesyTitleType CourtesyTitle { get; set; }
        [CanBeNull]
		public virtual Phone Fax { get; set; }
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(ClerkMap.NameMaxLength)]
        [NotNull]
        public virtual string Name { get; set; } = ""; // not null in the db
        [CanBeNull]
		public virtual Phone Phone { get; set; }
		public virtual bool Inactive { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db
		public virtual DateTime? DateLastUpdated { get; set; }
        [CanBeNull]
        public virtual User LastUpdatedBy { get; set; }
    }
}