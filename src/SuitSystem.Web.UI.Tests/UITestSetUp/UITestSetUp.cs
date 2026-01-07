using System;
using System.IO;

using JetBrains.Annotations;

using SuitSystem.Core.Utilities;

namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	[UsedImplicitly]
	public class UITestSetUp
	{
		public const int Pause = 50;
		private static bool _isInitialized;

		public static void Initialize(string url)
		{
			var libDirectory = PathUtility.LibDirectory;
			if (!(libDirectory is null))
			{
				// works on dev box but not on build
				// build relies on pre-build action to copy chromedriver.exe
				var webDriverLibDir = Path.Combine(libDirectory, "WebDriver");

				Console.WriteLine("Adding the following to the system PATH: " + webDriverLibDir);
				var systemPath = Environment.GetEnvironmentVariable("PATH");
				systemPath += ";" + webDriverLibDir;

				Environment.SetEnvironmentVariable("PATH", systemPath);
			}
		}

		public static void Reset(string url)
		{
			if (!_isInitialized)
			{
				Initialize(url);
				_isInitialized = true;
			}
		}
	}
}