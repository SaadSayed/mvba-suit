using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Common Bankruptcy Attorney")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class CommonBankruptcyAttorney : DomainEntity<CommonBankruptcyAttorney>
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		public virtual Address Address { get; set; }
        [CanBeNull]
		[TrimmedValueMaxLength(CommonBankruptcyAttorneyMap.EmailMaxLength)]
		public virtual string Email { get; set; }
        [CanBeNull]
		public virtual Phone Fax { get; set; }
		[NaturalKey]
		[TrimmedValueMaxLength(CommonBankruptcyAttorneyMap.FirmNameMaxLength)]
        [CanBeNull]
		public virtual string FirmName { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        [TrimmedValueMaxLength(CommonBankruptcyAttorneyMap.NameMaxLength)]
        public virtual string Name { get; set; } = ""; // not null in the db
        [CanBeNull]
		public virtual Phone Phone { get; set; }
	}
}