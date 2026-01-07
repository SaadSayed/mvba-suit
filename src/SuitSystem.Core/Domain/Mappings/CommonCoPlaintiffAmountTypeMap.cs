using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonCoPlaintiffAmountTypeMap : DomainEntityMap<CommonCoPlaintiffAmountType>
	{
		public CommonCoPlaintiffAmountTypeMap()
		{
			Map(x => x.Description);
			Map(x => x.Inactive);
			Map(x => x.Fee);
			References(x => x.CommonCoPlaintiff);
		}
	}
}