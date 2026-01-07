using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SaleType : NamedConstant<SaleType>
	{
		public static readonly SaleType Online = new SaleType("online", "Online");
		[DefaultKey]
		public static readonly SaleType CatalogOnly = new SaleType("catalogonly", "Catalog Only");

		private SaleType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
	}
}