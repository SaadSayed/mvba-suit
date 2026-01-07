
using JetBrains.Annotations;

using MvbaCore.ApplicationConfiguration;
using MvbaCore.Interfaces;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Common
{
    [UsedImplicitly]
	public class PathUtility : IPathUtility
	{
		public string GetUrl(string relativePath)
		{
			var applicationConfigurationSettingProvider =
				IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>();
			var virtualDirectory =
				applicationConfigurationSettingProvider.GetSetting(ApplicationConfigurationKeys.VirtualDirectory);
			virtualDirectory = string.IsNullOrEmpty(virtualDirectory) ? "" : $"/{virtualDirectory}";
			return relativePath.StartsWith("/")
				? $"{virtualDirectory}{relativePath}"
				: $"{virtualDirectory}/{relativePath}";
		}
	}
}