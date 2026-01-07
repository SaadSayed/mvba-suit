using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Common Service Party")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CommonServiceParty : DomainEntity<CommonServiceParty>
	{
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(CommonServicePartyMap.DescriptionMaxLength)]
        [NotNull]
        public virtual string Description { get; set; } = ""; // not null in the db

        [NotNull]
        [RequiresNonNullValueForPersistence]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual AddressWithCountryAndCounty ServiceAddress { get; set; } = null; // not null in the db;

		// ReSharper disable once UnusedAutoPropertyAccessor.Global

		[TrimmedValueMaxLength(CommonServicePartyMap.ServicePartyMaxLength)]
        [CanBeNull]
		public virtual string ServiceParty { get; set; }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual ServicePartyType ServicePartyType { get; set; } = null; // not null in the db
    }
}