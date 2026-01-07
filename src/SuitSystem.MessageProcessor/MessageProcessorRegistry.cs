using JetBrains.Annotations;

using StructureMap;

using SuitSystem.Core.Service.eFileTexas;

using TexasCourtFiling.Services.eFileTexas;

namespace SuitSystem.MessageProcessor
{
	[UsedImplicitly]
	public class MessageProcessorRegistry : Registry
	{
		public MessageProcessorRegistry()
		{
			For<IBaseUrlSource>().Use<ConfigFileWithRelativeTempBaseUrlSource>();
		}
	}
}