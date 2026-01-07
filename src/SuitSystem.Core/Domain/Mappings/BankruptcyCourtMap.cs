using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class BankruptcyCourtMap : DomainEntityMap<BankruptcyCourt>
	{
		public const int DivisionMaxLength = 255;
		public const int DistrictMaxLength = 255;
		public const int CityMaxLength = 255;

		public BankruptcyCourtMap()
		{
			Map(x => x.State)
				.CustomType(typeof(NamedConstantUserType<State>));
			Map(x => x.Division).Length(DivisionMaxLength);
			Map(x => x.District).Length(DistrictMaxLength);
			Map(x => x.City).Length(CityMaxLength);
			Map(x => x.Inactive);
		}
	}
}