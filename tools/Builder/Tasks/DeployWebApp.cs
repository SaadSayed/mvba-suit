using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class DeployWebApp : TaskHandler
    {
        public const string Name = ":deploy_web_app";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var website_base = settings[SettingKeysUsedByTasks.Website];
            var website_dir = DeployDirSettings.web;
            var dist_directory = settings[SettingKeysUsedByTasks.DistDirectory];
            var web_dist = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.web, VersionNumberFromArchiveFileName);

            Console.WriteLine($"website_base: {website_base}");
            Console.WriteLine($"website_dir: {website_dir}");
            Console.WriteLine($"dist_directory: {dist_directory}");
            Console.WriteLine($"web_dist: {web_dist}");

            DeployTools.DeployApp(Path.Combine(website_base, website_dir), Path.Combine(dist_directory, web_dist), environment);
        }

        protected override string TextBefore { get; }
    }
}