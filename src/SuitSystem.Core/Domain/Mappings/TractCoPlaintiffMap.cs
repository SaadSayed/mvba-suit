using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class TractCoPlaintiffMap : DomainEntityMap<TractCoPlaintiff>
	{
		public const int AccountNumberMaxLength = 255;
		public TractCoPlaintiffMap()
		{
			Map(x => x.AccountNumber).Length(AccountNumberMaxLength);
			References(x => x.Tract);
			References(x => x.CommonCoPlaintiff);
			HasMany(x => x.TractCoPlaintiffAmounts)
				.Cascade.All()
				.Inverse();
		}
	}

	[UsedImplicitly]
	public sealed class TractCoPlaintiffAmountMap : DomainEntityMap<TractCoPlaintiffAmount>
	{
		public TractCoPlaintiffAmountMap()
		{
			Map(x => x.BaseAmount);
			References(x => x.CommonCoPlaintiffAmountType);
			Map(x => x.Year);
			Map(x => x.DelinquencyDate);
			References(x => x.TractCoPlaintiff);
		}
	}
}