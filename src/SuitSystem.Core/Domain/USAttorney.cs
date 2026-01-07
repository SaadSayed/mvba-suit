using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("U.S. Attorney")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class USAttorney : DomainEntity<USAttorney>
    {
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual AddressWithCounty Address { get; set; } = null; // not null in the db
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(USAttorneyMap.DistrictMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string District { get; set; } = null; // not null in the db
        [NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(USAttorneyMap.DivisionMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Division { get; set; } = null; // not null in the db
    }
}