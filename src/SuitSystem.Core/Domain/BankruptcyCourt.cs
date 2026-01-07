using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Bankruptcy Court")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyCourt : DomainEntity<BankruptcyCourt>, ICanBeInactive
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(BankruptcyCourtMap.CityMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string City { get; set; } = null; // not null in the db
        [NaturalKey]
		[TrimmedValueMaxLength(BankruptcyCourtMap.DistrictMaxLength)]
        [CanBeNull]
        public virtual string District { get; set; }
		[NaturalKey]
		[TrimmedValueMaxLength(BankruptcyCourtMap.DivisionMaxLength)]
        [CanBeNull]
        public virtual string Division { get; set; }
		[NaturalKey]
		[RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual State State { get; set; } = null; // not null in the db
        public virtual bool Inactive { get; set; }

        [NotNull]
        public virtual string GetDescription()
		{
			var result = "";
			if (!(District is null))
			{
				result = District + " ";
			}
			result += "District of " + State.Description;
			if (!(Division is null))
			{
				result += ", " + Division + " Division";
			}
			return result;
		}
        [NotNull]
        public virtual string GetAdvancedBankruptcySearchDescription()
		{
			var result = State.Description;
			if (!(District is null) || !(Division is null))
			{
				result += ": ";
				if (!(District is null))
				{
					result += District+" District";
				}

				if (!(Division is null))
				{
					if (!(District is null))
					{
						result += ", ";
					}
					result += Division+" Division";
				}
			}

			return result;
		}
	}
}