using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Co-Plaintiff Type")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class CoPlaintiffType : DomainEntity<CoPlaintiffType>, ICanBeInactive
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(CoPlaintiffTypeMap.NameMaxLength)]
        [NotNull]
        public virtual string Name { get; set; } = ""; // not null in the db
		public virtual bool Inactive { get; set; }
	}
}