using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CoPlaintiffTypeMap : DomainEntityMap<CoPlaintiffType>
	{
		public const int NameMaxLength = 255; 
		public CoPlaintiffTypeMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.Inactive);
		}
	}
}