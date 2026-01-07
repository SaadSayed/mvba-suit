using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class AssetType : NamedConstant<AssetType>
	{
		[DefaultKey]
		public static readonly AssetType Asset = new AssetType("asset", "Asset", "Asset", 1, AssetTypeForSearch.Asset);
		public static readonly AssetType NoAsset = new AssetType("noasset", "No Asset", "No asset", 2, AssetTypeForSearch.NoAsset);
		public static readonly AssetType UnknownAsset = new AssetType("unknownasset", "Unknown assets", "Unknown assets", 3, AssetTypeForSearch.UnknownAsset);

		private AssetType(string key, string description, string pacerTextKey, int displayOrderNumber, AssetTypeForSearch assetTypeForSearch)
		{
			Description = description;
			PacerTextKey = pacerTextKey;
			DisplayOrderNumber = displayOrderNumber;
			AssetTypeForSearch = assetTypeForSearch;
			Add(key, this);
			if (!key.Equals(pacerTextKey, StringComparison.InvariantCultureIgnoreCase))
			{
				Add(pacerTextKey, this);
			}
		}
		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string PacerTextKey { get; }
		public int DisplayOrderNumber { get; }
		public AssetTypeForSearch AssetTypeForSearch { get; }
	}

	public class AssetTypeForSearch : NamedConstant<AssetTypeForSearch>
	{
		[DefaultKey]
		public static readonly AssetTypeForSearch Asset = new AssetTypeForSearch("asset", "Asset", "Asset", 1);
		public static readonly AssetTypeForSearch NoAsset = new AssetTypeForSearch("noasset", "No Asset", "No asset", 2);
		public static readonly AssetTypeForSearch UnknownAsset = new AssetTypeForSearch("unknownasset", "Unknown assets", "Unknown assets", 3);

		private AssetTypeForSearch(string key, string description, string pacerTextKey, int displayOrderNumber)
		{
			Description = description;
			PacerTextKey = pacerTextKey;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}
		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string PacerTextKey { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
	}
}