using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class SchoolDistrictMap : DomainEntityMap<SchoolDistrict>
	{
		public const int NameMaxLength = 255;
		public const int NumberMaxLength = 255;
		public const int CommentsMaxLength = 4000;

		public SchoolDistrictMap()
		{
			Map(x => x.Name);
			Map(x => x.Number);
			References(x => x.County);
			Map(x => x.Comments).Length(4000);
			Map(x => x.Inactive);
		}
	}
}