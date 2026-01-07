using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class DatabaseScriptMap : DomainEntityMap<DatabaseScript>
	{
		public const int FileNameMaxLength = 255;
		public const int HashMaxLength = 255;

		public DatabaseScriptMap()
		{
			Map(x => x.FileName).Length(FileNameMaxLength);
			Map(x => x.DateExecuted);
			Map(x => x.Hash).Length(HashMaxLength);
		}
	}
}