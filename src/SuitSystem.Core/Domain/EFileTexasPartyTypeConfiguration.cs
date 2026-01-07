using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class EFileTexasPartyTypeConfiguration : DomainEntity<EFileTexasPartyTypeConfiguration>, ICanSetStateCourt, ICanSetCounty
	{
		[NaturalKey]
		[TrimmedValueMaxLength(EFileTexasPartyTypeConfigurationMap.CodeMaxLength)]
		public virtual string Code { get; set; }
		
		[NaturalKey]
		public virtual EFileTexasFilingType FilingType { get; set; }

		[NaturalKey]
		public virtual SuitCaseEntityType PartyType { get; set; }

		[NaturalKey]
		[TrimmedValueMaxLength(EFileTexasPartyTypeConfigurationMap.NameMaxLength)]
		public virtual string Name { get; set; }

		[NaturalKey]
		public virtual EFileTexasConfigurationType CaseType { get; set; }

		[NaturalKey]
		public virtual StateCourt StateCourt { get; set; }		
		
		[NaturalKey]
		public virtual County County { get; set; }
	}
}