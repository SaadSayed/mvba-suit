using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SaleCaseMap : DomainEntityMap<SaleCase>
	{
		public SaleCaseMap()
		{
			Map(x => x.DisplayOrderNumber);
			References(x => x.Case);
			References(x => x.Sale);
		}
	}
}