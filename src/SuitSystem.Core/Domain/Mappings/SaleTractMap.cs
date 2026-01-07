using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class SaleTractMap : DomainEntityMap<SaleTract>
	{
		public const int TrusteeMaxLength = 2000;
		public const int PurchaserNameMaxLength = 2000;

		public SaleTractMap()
		{
			Map(x => x.MinimumBid);
			Map(x => x.DisplayOrderNumber);
			References(x => x.Sale);
			References(x => x.Tract);
			Map(x => x.Status)
				.CustomType(typeof(NamedConstantUserType<TractSaleStatus>));
			Map(x => x.PurchaserName).Length(PurchaserNameMaxLength);
			Component(x => x.PurchaserAddress)
				.ColumnPrefix(nameof(SaleTract.PurchaserAddress));
			Map(x => x.PurchasePrice);
			Map(x => x.Trustee).Length(TrusteeMaxLength);
		}
	}
}