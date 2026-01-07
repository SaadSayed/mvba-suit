using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class Newspaper : DomainEntity<Newspaper>, ICanSetCounty, ICanBeInactive
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		public virtual Address Address { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(NewspaperMap.CommentMaxLength)]
        [CanBeNull]
		public virtual string Comment { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(NewspaperMap.ContactNameMaxLength)]
        [CanBeNull]
		public virtual string ContactName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(NewspaperMap.EmailMaxLength)]
        [CanBeNull]
		public virtual string Email { get; set; }
        [CanBeNull]
        public virtual Phone Fax { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(NewspaperMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual Phone Phone { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public virtual string PublicationDay { get; set; }
		public virtual bool Inactive { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db
    }
}