using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SettingType : NamedConstant<SettingType>
	{
		[DefaultKey]
		public static readonly SettingType Mvba = new SettingType("mvba", "MVBA", 1);
		public static readonly SettingType Intervention = new SettingType("intervention", "Intervention", 3);
		public static readonly SettingType DropDocket = new SettingType("dropdocket", "Drop Docket", 2);

		private SettingType(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}

	public class SettingSortBy : NamedConstant<SettingSortBy>
	{
		public static readonly SettingSortBy County = new SettingSortBy("county");
		public static readonly SettingSortBy Court = new SettingSortBy("court");
		public static readonly SettingSortBy SettingType = new SettingSortBy("settingtype");
		public static readonly SettingSortBy SettingDate = new SettingSortBy("settingdate");

		private SettingSortBy(string key)
		{
			Add(key, this);
		}
	}
}