using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.ApplicationConfiguration;

namespace Tests.Fakes
{
	[UsedImplicitly]
	public class ApplicationConfigurationSettingProviderFake : IApplicationConfigurationSettingProvider
	{
		private static readonly Dictionary<string, string> Settings;

		[System.Diagnostics.DebuggerStepThrough]
		static ApplicationConfigurationSettingProviderFake()
		{
			Settings = new Dictionary<string, string>();
		}

		public string GetSetting(string key)
		{
			if (!Settings.TryGetValue(key, out var value))
			{
				value = System.Configuration.ConfigurationManager.AppSettings[key];
				if (!(value is null))
				{
					Settings[key] = value;
				}
			}
			return value;
		}

		public bool GetSettingAsBool(string key)
		{
// ReSharper disable once AssignNullToNotNullAttribute
			return bool.Parse(GetSetting(key));
		}

		public static void SetSetting(string key, string value)
        {
            Settings[key] = value;
        }
	}
}