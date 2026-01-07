using EtlGate;

using JetBrains.Annotations;

using StructureMap;

namespace SuitSystem.Core.Persistence
{
	[UsedImplicitly]
	public class PersistenceRegistry : Registry
	{
		public PersistenceRegistry()
		{
			For<ICsvReader>().Use<CsvReader>();
		}
	}
}