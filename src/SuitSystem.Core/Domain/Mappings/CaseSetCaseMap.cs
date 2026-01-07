using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CaseSetCaseMap : DomainEntityMap<CaseSetCase>
	{
		public CaseSetCaseMap()
		{
			Map(x => x.DisplayOrderNumber);
			References(x => x.Case);
			References(x => x.CaseSet);
		}
	}
}