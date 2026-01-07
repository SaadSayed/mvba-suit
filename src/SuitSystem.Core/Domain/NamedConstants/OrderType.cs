using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class OrderType : NamedConstant<OrderType>
	{
		[DefaultKey]
		public static readonly OrderType Primary = new OrderType("primary", "Primary");
		public static readonly OrderType Secondary = new OrderType("secondary", "Secondary");

		private OrderType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

        public static OrderType GetFor(bool isOneOff)
        {
            return isOneOff ? Secondary : Primary;
        }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
	}
}