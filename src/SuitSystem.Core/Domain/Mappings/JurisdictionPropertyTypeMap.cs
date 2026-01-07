using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class JurisdictionPropertyTypeMap : DomainEntityMap<JurisdictionPropertyType>
	{
		public const int AccountNumberMaskMaxLength = 255;
		public const int DescriptionMaxLength = 255;
		public const int GeoNumberMaskMaxLength = 255;
		public const int PrintGroupMaxLength = 255;
		public const int SortTypeMaxLength = 255;

		public JurisdictionPropertyTypeMap()
		{
			Map(x => x.AccountNumberMask).Length(AccountNumberMaskMaxLength);
			Map(x => x.AcctMaskRightJustified);
			Map(x => x.Description).Length(DescriptionMaxLength);
			Map(x => x.GeoMaskRightJustified);
			Map(x => x.GeoNumberMask).Length(GeoNumberMaskMaxLength);
			References(x => x.Jurisdiction);
			Map(x => x.PrintGroup).Length(PrintGroupMaxLength);
			Map(x => x.SortType).Length(SortTypeMaxLength);
		}
	}
}