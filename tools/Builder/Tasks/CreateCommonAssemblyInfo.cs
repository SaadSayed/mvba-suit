using System.IO;

namespace Builder.Tasks
{
    internal class CreateCommonAssemblyInfo : TaskHandler
    {
        public const string Name = ":assemblyinfo";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var gitTag = BuildNumberWithGitHash; // looks something like v0.1.0-63-g3f10c2e
            var parts = gitTag.Split('-');
            var gitShortHash = parts[2];

            var buildNumber = BuildNumber;
            File.WriteAllText("./src/SuitSystem.Web/app/impactVersion.js", $"window.impactVersion = '{buildNumber}';");

            var buildNumberWithHash = $"{buildNumber}-#{settings[SettingKeysUsedByTasks.BuildBranch]}-{gitShortHash}";

            var lines = new[]
            {
                "// ReSharper disable RedundantUsingDirective",
                "using System.Reflection;",
                "using System.Runtime.InteropServices;",
                $"[assembly: AssemblyCompany(\"{Settings.COMPANY_NAME}\")]",
                $"[assembly: AssemblyCopyright(\"{COPYRIGHT}\")]",
                $"[assembly: AssemblyVersion(\"{buildNumber}\")]",
                $"[assembly: AssemblyFileVersion(\"{buildNumber}\")]",
                $"[assembly: AssemblyInformationalVersion(\"{buildNumberWithHash}\")]",
                "// ReSharper enable RedundantUsingDirective"
            };

            File.WriteAllLines("./src/CommonAssemblyInfo.cs", lines);

            // project next checkin build number because we checking Builder pre-built
            parts = buildNumber.Split('.');
            buildNumber = parts[0] + "." + parts[1] + "." + parts[2] + "." + (1 + int.Parse(parts[3]));
            lines = new[]
            {
                "// ReSharper disable RedundantUsingDirective",
                "using System.Reflection;",
                "using System.Runtime.InteropServices;",
                $"[assembly: AssemblyCompany(\"{Settings.COMPANY_NAME}\")]",
                $"[assembly: AssemblyCopyright(\"{Settings.COMPANY_NAME} (c) 2023\")]",
                $"[assembly: AssemblyVersion(\"{buildNumber}\")]",
                $"[assembly: AssemblyFileVersion(\"{buildNumber}\")]",
                "// ReSharper enable RedundantUsingDirective"
            };
            File.WriteAllLines("./tools/Builder/CommonAssemblyInfo.cs", lines);
        }

        protected override string TextBefore => "Creating CommonAssemblyInfo.cs...";

    }
}

