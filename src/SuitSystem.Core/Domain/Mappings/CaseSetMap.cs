using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CaseSetMap : DomainEntityMap<CaseSet>
	{
		public CaseSetMap()
		{
			HasMany(x => x.Cases)
				.Cascade.All()
				.Inverse();
		}
	}
}