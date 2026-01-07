using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SettingLocationType : NamedConstant<SettingLocationType>
	{
		[DefaultKey]
		public static readonly SettingLocationType IndividualCourt = new SettingLocationType("individualcourt", "Individual Court");
		public static readonly SettingLocationType SettingLocation = new SettingLocationType("otherlocation", "Other Location");

		private SettingLocationType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}