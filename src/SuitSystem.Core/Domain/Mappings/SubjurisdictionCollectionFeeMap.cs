using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SubjurisdictionCollectionFeeMap : DomainEntityMap<SubjurisdictionCollectionFee>
	{
		public SubjurisdictionCollectionFeeMap()
		{
			Map(x => x.EffectiveYear);
			Map(x => x.CollectionFeeRate);
			References(x => x.Subjurisdiction);
		}
	}
}