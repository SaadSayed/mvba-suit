using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class EFileTexasFilingComponentConfigurationMap : DomainEntityMap<EFileTexasFilingComponentConfiguration>
	{
		public const int CodeMaxLength = 255;
		public const int NameMaxLength = 255;

		public EFileTexasFilingComponentConfigurationMap()
		{
			Map(x => x.Code).Length(CodeMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			References(x => x.EFileTexasFilingCodeConfiguration);
		}
	}
}