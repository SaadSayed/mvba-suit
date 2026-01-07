using System.Linq;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Common
{
	public static class EnvironmentExtensions
	{
		private static EnvironmentName _environment;

		public static bool IsBuildServer()
		{
			return Environment == EnvironmentName.Build;
		}

		public static bool IsMatch(params EnvironmentName[] reportingEnvironments)
		{
			return reportingEnvironments.Any(x => x == Environment);
		}

		public static bool IsProductionServer()
		{
			return Environment == EnvironmentName.Production;
		}

		public static bool IsProgrammerBox()
		{
			return Environment == EnvironmentName.Development;
		}

		public static bool IsTestServer()
		{
			return Environment == EnvironmentName.Test;
		}

		private static EnvironmentName Environment => _environment ?? (_environment = EnvironmentName.GetFor(IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSetting("Environment"))).OrDefault();
	}

	public class EnvironmentName : NamedConstant<EnvironmentName>
	{
		private EnvironmentName(string key)
		{
			Add(key, this);
		}

		public static readonly EnvironmentName Build = new EnvironmentName("build");
		public static readonly EnvironmentName Development = new EnvironmentName("development");
		[DefaultKey]
		public static readonly EnvironmentName Production = new EnvironmentName("production");
		public static readonly EnvironmentName Test = new EnvironmentName("test");
	}
}