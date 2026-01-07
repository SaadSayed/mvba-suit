using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class USAttorneyMap : DomainEntityMap<USAttorney>
	{
		public const int DivisionMaxLength = 255;
		public const int DistrictMaxLength = 255;

		public USAttorneyMap()
		{
            Table("FederalAttorney");
			Map(x => x.Division).Length(DivisionMaxLength);
			Map(x => x.District).Length(DistrictMaxLength);
			Component(x => x.Address);
		}
	}
}