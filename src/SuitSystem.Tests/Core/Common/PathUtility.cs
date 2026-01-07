using System;
using System.IO;
using System.Linq;

using FluentAssert;

using MvbaCore.ApplicationConfiguration;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Common
{
	public static class PathUtility
	{
		public static string Business => Path.Combine(GetSrcDirectory(Directory.GetCurrentDirectory()), "Business");

		public static string EnterpriseWeb => Path.Combine(GetSrcDirectory(Directory.GetCurrentDirectory()), "EnterpriseWeb");
		public static string EnterpriseXpertdocTemplateGeneratorsTests => Path.Combine(GetSrcDirectory(Directory.GetCurrentDirectory()), "Mvba.Enterprise.Xpertdoc.TemplateGenerators.Tests");
		public static string EnterpriseXpertdocTests => Path.Combine(GetSrcDirectory(Directory.GetCurrentDirectory()), "Mvba.Enterprise.XpertDoc.Tests");
		[Obsolete(@"use FindDirectory(Directory.GetCurrentDirectory(), ""SuitSystem.Tests"")")]
		public static string SuitSystemCoreTests => FindDirectory(Directory.GetCurrentDirectory(), "SuitSystem.Tests");

		[Obsolete(@"use FindDirectory(Directory.GetCurrentDirectory(), ""SuitSystem.Web"")")]
		public static string SuitSystemWeb => FindDirectory(Directory.GetCurrentDirectory(), "SuitSystem.Web");

		[Obsolete(@"use FindDirectory(Directory.GetCurrentDirectory(), ""SuitSystem.Web.UI.Tests"")")]
		public static string SuitSystemWebUITests => FindDirectory(Directory.GetCurrentDirectory(), "SuitSystem.Web.UI.Tests");

		[Obsolete(@"use FindDirectory(Directory.GetCurrentDirectory(), ""SuitSystem.Tests"")")]
		public static string SuitSystemXpertdocTemplateGeneratorsTests => SuitSystemCoreTests;

		[Obsolete(@"use FindDirectory(Directory.GetCurrentDirectory(), ""Templates"")")]
		public static string Templates => FindDirectory(Directory.GetCurrentDirectory(), "Templates");
		[Obsolete(@"use FindDirectory(Directory.GetCurrentDirectory(), ""UserInterfaceTests"")")]
		public static string UserInterfaceTests => FindDirectory(Directory.GetCurrentDirectory(), "UserInterfaceTests");

		public static string FindDirectory(string wantedDirectory)
		{
			return FindDirectory(Directory.GetCurrentDirectory(), wantedDirectory);
		}

		public static string FindFileInDirectory(string wantedFile, string wantedDirectory)
		{
			var key = wantedDirectory+"|"+wantedFile;
			var result = key.TryGetFromSessionStorage(() =>
			{
				var initialDirectory = Directory.GetCurrentDirectory();
				var currentDirectory = initialDirectory;
				do
				{
					// ReSharper disable PossibleNullReferenceException
					// ReSharper restore PossibleNullReferenceException
					try
					{
						var childDirectories = Directory.GetDirectories(currentDirectory, wantedDirectory, SearchOption.AllDirectories);
						foreach (var directory in childDirectories.Where(x => x.EndsWith(@"\" + wantedDirectory)))
						{
							var fullPath = Path.Combine(directory, wantedFile);
							if (File.Exists(fullPath))
								return fullPath;
						}
						// ReSharper disable once PossibleNullReferenceException
						currentDirectory = Directory.GetParent(currentDirectory).FullName;
					}
					catch (Exception e)
					{
						throw new Exception("Unable to find " + wantedDirectory + "\\" + wantedFile + " searching up from " +
						                    initialDirectory + " -- " + e.Message);
					}
				} while (true);
			});
			return result;
		}

		public static string FindDirectory(string startingDirectory, string wantedDirectory)
		{
			var currentDirectory = startingDirectory;
			do
			{
				// ReSharper disable PossibleNullReferenceException
				// ReSharper restore PossibleNullReferenceException
				var childDirectories = Directory.GetDirectories(currentDirectory, wantedDirectory, SearchOption.AllDirectories);
				var directory = childDirectories.FirstOrDefault(x => x.EndsWith(@"\" + wantedDirectory));
				if (!(directory is null))
				{
					return directory;
				}
                // ReSharper disable once PossibleNullReferenceException
                currentDirectory = Directory.GetParent(currentDirectory).FullName;
			} while (true);
		}

        private static string GetSrcDirectory(string startingDirectory)
		{
			var baseDir = !EnvironmentExtensions.IsProgrammerBox() ? "WebSites" : "src";

			var directory = startingDirectory;
			if (directory.Contains(@"\" + baseDir))
			{
				while (!directory.EndsWith(@"\" + baseDir))
				{
// ReSharper disable PossibleNullReferenceException
					directory = Directory.GetParent(directory).FullName;
// ReSharper restore PossibleNullReferenceException
				}
			}
			else
			{
				var childDirectories = Directory.GetDirectories(directory);
				while (childDirectories.FirstOrDefault(path => path.EndsWith(@"\" + baseDir)) == null)  // *** do not replace == with is here
				{
// ReSharper disable PossibleNullReferenceException
					directory = Directory.GetParent(directory).FullName;
// ReSharper restore PossibleNullReferenceException
					childDirectories = Directory.GetDirectories(directory);
				}
				directory = Path.Combine(directory, baseDir);
			}

			return directory;
		}

		public static string SuitSystemWebQUnitTests()
		{
			try
			{
				var srcDirectory = GetSrcDirectory(Directory.GetCurrentDirectory());
				return Path.Combine(srcDirectory, "SuitSystem.Web.QUnit.Tests");
			}
			catch (Exception)
			{
				return new ApplicationConfigurationSettingProvider().GetSetting("SuitSystemTests");
			}
		}
	}

    [TestFixture]
    [Ignore("manual")]
    public class PathUtilityTests
	{
		[Test][Retry(2)]
		public void Can_find_test_data_starting_in_deploy_tools()
		{
			var appBase = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSetting(ApplicationConfigurationKeys.SuitSystem.AppBase);
			var start =  Path.Combine(appBase,"SuitSystem.DeployTools");
			const string wanted = "TestData";
			var result = PathUtility.FindDirectory(start, wanted);
			result.ShouldBeEqualTo(Path.Combine(appBase, @"SuitSystem.Tests\TestData"));
		}

		[Test][Retry(2)]
		public void Can_find_templates_starting_in_suitsystem_tests()
		{
			const string start = @"C:\projects\mvba-suit\src\SuitSystem.Tests";
			const string wanted = "Templates";
			var result = PathUtility.FindDirectory(start, wanted);
			result.ShouldBeEqualTo(@"C:\projects\mvba-suit\src\Templates");
		}
	}
}