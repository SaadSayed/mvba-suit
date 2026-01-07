using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasDamageAmountTypeConfiguration : DomainEntity<EFileTexasDamageAmountTypeConfiguration>, ICanSetStateCourt, ICanSetCounty
    {
        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasDamageAmountTypeConfigurationMap.CodeMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Code { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFileTexasFilingType FilingType { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual DamageAmountType DamageAmountType { get; set; } = null; // not null in the db

        [NaturalKey]
        [TrimmedValueMaxLength(EFileTexasDamageAmountTypeConfigurationMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db

		[NaturalKey]
        [CanBeNull]
		public virtual StateCourt StateCourt { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db
    }
}