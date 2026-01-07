using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SettingCaseMap : DomainEntityMap<SettingCase>
	{
		public SettingCaseMap()
		{
			Map(x => x.DisplayOrderNumber);
			Map(x => x.Withdrawn);
			References(x => x.Case);
			References(x => x.Setting);
		}
	}
}