using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class Copy : TaskHandler
    {
        public const string Name = ":copy";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            SafeDeleteDirectory(props.archive);
            Directory.CreateDirectory(props.archive);

            CopyFiles(props.web, Path.Combine(props.archive, BuildSettings.web),
                new[]
                {
                    "app", "static", "App_Data", "aspnet_client", "Controllers", "DatabaseScripts", "Views",
                    "Extensions", "Files", "Maps", "Models", "ModelBinding", "obj", "packages.config", "Properties",
                    "TemplateGeneration", ".cs", ".idea", ".csproj", "Web.Config.Template"
                }, true);
            CopyFiles(Path.Combine(props.web, "bin"),
                Path.Combine(props.archive, BuildSettings.web, "bin"), new[] { "DatabaseScripts" },
                true);
            CopyFiles(Path.Combine(props.web, "app"), Path.Combine(props.archive, BuildSettings.web, "app"), deleteDest: true);
            CopyFiles(Path.Combine(props.web, "static"), Path.Combine(props.archive, BuildSettings.web, "static"), new []{".gitignore"}, deleteDest: true);
            CopyFiles(Path.Combine(props.web, "Views"), Path.Combine(props.archive, BuildSettings.web, "Views"), deleteDest: true);

            CopyFiles(Path.Combine(props.processor, "bin", CompileMode), Path.Combine(props.archive, BuildSettings.processor), deleteDest: true);
            CopyFiles(TestsPath.database_rebuild, Path.Combine(props.archive, BuildSettings.database_rebuild), deleteDest: true);

            CopyFiles(Path.Combine(props.web, "DatabaseScripts", "InitializationScripts"),
                Path.Combine(props.archive, BuildSettings.database_rebuild, "InitializationScripts"),
                new[] { ".svn" });
            CopyFiles(TestsPath.database_update, Path.Combine(props.archive, BuildSettings.database_update), deleteDest: true);
            CopyFiles(Path.Combine(props.web, "DatabaseScripts", "UpdateScripts"),
                Path.Combine(props.archive, BuildSettings.database_update, "UpdateScripts"),
                new[] { ".svn" }, true);
            CopyFiles(TestsPath.web, Path.Combine(props.archive, BuildSettings.tests), deleteDest: true);
            CopyFiles(TestsPath.tests, Path.Combine(props.archive, BuildSettings.tests), deleteDest: false);
            CopyFiles(TestsPath.web_ui, Path.Combine(props.archive, BuildSettings.tests), deleteDest: false);
            CopyFiles(TestsPath.ui_other, Path.Combine(props.archive, BuildSettings.tests), deleteDest: false);
            CopyFiles(TestsPath.web_ui_efiling, Path.Combine(props.archive, BuildSettings.tests), deleteDest: false);
            CopyFiles(TestsPath.dataload_tests, Path.Combine(props.archive, BuildSettings.tests), deleteDest: false);
            CopyFiles("lib/WebDriver/", Path.Combine(props.archive, BuildSettings.tests), new[] { "net35", "net40", "provenance.txt", "WebDriver.chm" });
            CopyFiles(TestsPath.fakes, Path.Combine(props.archive, BuildSettings.tests), deleteDest: false);

            Directory.CreateDirectory(Path.Combine(props.archive, BuildSettings.tools, "build_support"));
            CopyFiles("build_support", Path.Combine(props.archive, BuildSettings.tools, "build_support"), new[] {".svn"}, true);
            CopyFiles( Settings.SETTINGS_DIR, Path.Combine(props.archive, BuildSettings.tools, Settings.SETTINGS_DIR), new [] {".svn", "developer.yaml.default"}, true);

            Directory.CreateDirectory(Path.Combine(props.archive, BuildSettings.tools, Settings.NUnit));
            var directoryName = Path.GetDirectoryName(Settings.NUnit);
            // ReSharper disable once AssignNullToNotNullAttribute
            CopyFiles(directoryName, Path.Combine(props.archive, BuildSettings.tools, directoryName), new [] {".svn"}, true);

            directoryName = Path.GetDirectoryName(Settings.NUnitDoubleCheck);
            // ReSharper disable once AssignNullToNotNullAttribute
            Directory.CreateDirectory(Path.Combine(props.archive, BuildSettings.tools, directoryName));
            CopyFiles(directoryName, Path.Combine(props.archive, BuildSettings.tools, directoryName), new [] {".svn"}, true);

            Directory.CreateDirectory(Path.Combine(props.archive, BuildSettings.tools, "tools/PsTools"));
            CopyFiles("tools/PsTools", Path.Combine(props.archive, BuildSettings.tools, "tools/PsTools"), new[] { ".svn" }, true);

            Directory.CreateDirectory(Path.Combine(props.archive, BuildSettings.tools, "tools/UtilityScripts"));
            CopyFiles("tools/UtilityScripts", Path.Combine(props.archive, BuildSettings.tools, "tools/UtilityScripts"), new[] { ".svn" }, true);

            File.Copy("DeployMasterToTest.bat", Path.Combine($"{props.archive}/{BuildSettings.tools}", "DeployMasterToTest.bat"));
            File.Copy("DeployMasterToImpactWeb-Test.bat", Path.Combine($"{props.archive}/{BuildSettings.tools}", "DeployMasterToImpactWeb-Test.bat"));
            File.Copy("DeployReleaseToImpactWeb-Test.bat", Path.Combine($"{props.archive}/{BuildSettings.tools}", "DeployReleaseToImpactWeb-Test.bat"));
			File.Copy("DeployReleaseToTest.bat", Path.Combine($"{props.archive}/{BuildSettings.tools}", "DeployReleaseToTest.bat"));
            File.Copy("DeployReleaseToProd.bat", Path.Combine($"{props.archive}/{BuildSettings.tools}", "DeployReleaseToProd.bat"));

            CopyFiles("tools/Builder/bin/Debug", Path.Combine(props.archive, BuildSettings.tools, "Builder"), deleteDest:true);

            Directory.CreateDirectory($"{props.archive}/{BuildSettings.deploy}");
            File.Copy("SetupMaster.bat", Path.Combine($"{props.archive}/{BuildSettings.deploy}", "SetupMaster.bat"));
            File.Copy("SetupMasterOnImpactWeb-Test.bat", Path.Combine($"{props.archive}/{BuildSettings.deploy}", "SetupMasterOnImpactWeb-Test.bat"));
			File.Copy("SetupRelease.bat", Path.Combine($"{props.archive}/{BuildSettings.deploy}", "SetupRelease.bat"));
			File.Copy("SetupReleaseOnImpactWeb-Test.bat", Path.Combine($"{props.archive}/{BuildSettings.deploy}", "SetupReleaseOnImpactWeb-Test.bat"));
		}

        protected override string TextBefore { get; }
    }
}