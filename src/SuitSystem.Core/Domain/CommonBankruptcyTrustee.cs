using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Common Bankruptcy Trustee")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CommonBankruptcyTrustee : DomainEntity<CommonBankruptcyTrustee>
	{
        [CanBeNull]
		public virtual Address Address { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(CommonBankruptcyTrusteeMap.EmailMaxLength)]
        [CanBeNull]
		public virtual string Email { get; set; }
        [CanBeNull]
		public virtual Phone Fax { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        [TrimmedValueMaxLength(CommonBankruptcyTrusteeMap.NameMaxLength)]
        public virtual string Name { get; set; } = ""; // not null in the db
        [CanBeNull]
		public virtual Phone Phone { get; set; }
	}
}