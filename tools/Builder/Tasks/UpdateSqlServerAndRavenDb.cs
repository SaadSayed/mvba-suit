using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class UpdateSqlServerAndRavenDb : TaskHandler
    {
        public const string Name = ":update_sql_server_and_raven_db";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var website_base = settings[SettingKeysUsedByTasks.Website];
            var tests_dir = DeployDirSettings.tests;

            var dist_directory = settings[SettingKeysUsedByTasks.DistDirectory];
            var tests_dist = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.tests, VersionNumberFromArchiveFileName);

            var deploy_tests = bool.Parse(settings[SettingKeysUsedByTasks.DeployTests]);
            if (deploy_tests)
            {
                Console.WriteLine($"Deploying {tests_dist}");

                var testsDirPath = Path.Combine(website_base, tests_dir);
                if (Directory.Exists(testsDirPath))
                {
                    Console.WriteLine($"cleaning {testsDirPath}");

                    SafeDeleteDirectory(testsDirPath);
                }

                Directory.CreateDirectory(testsDirPath);
                DeployTools.DeployApp(testsDirPath, Path.Combine(dist_directory, tests_dist), environment);
            }


            var database_build_type = settings[SettingKeysUsedByTasks.DatabaseBuildType];
            if (database_build_type == "rebuild")
            {
                RebuildDatabase(website_base, dist_directory);
            }

            var update_dir = DeployDirSettings.database_update;
            if (!string.IsNullOrEmpty(update_dir))
            {
                UpdateDatabase(website_base, update_dir, dist_directory);
            }
        }

        private void UpdateDatabase(string website_base, string update_dir, string dist_directory)
        {
            Console.WriteLine("Preparing to run database-update scripts...");
            SafeDeleteDirectory(Path.Combine(website_base, update_dir, "UpdateScripts"));

            var update_dist = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.database_update, VersionNumberFromArchiveFileName);
            Console.WriteLine($"Deploying {update_dist}");

            DeployTools.DeployApp(Path.Combine(website_base, update_dir), Path.Combine(dist_directory, update_dist), environment);

            Console.WriteLine("Updating Database");
            CustomStream.PauseFiltering();
            try
            {
                new RunProcessAndStreamOutput(Settings.NUnit, Path.Combine(website_base, update_dir, $"{update_dir}.dll")).RunAndGetSuccess();
            }
            finally
            {
                CustomStream.ResumeFiltering();
            }
        }

        private void RebuildDatabase(string website_base, string dist_directory)
        {
            Console.WriteLine("Preparing to run database-rebuild scripts...");

            var rebuild_dist = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.database_rebuild, VersionNumberFromArchiveFileName);
            Console.WriteLine($"Deploying {rebuild_dist}");

            var rebuild_dir = DeployDirSettings.database_rebuild;
            DeployTools.DeployApp(Path.Combine(website_base, rebuild_dir), Path.Combine(dist_directory, rebuild_dist), environment);

            Console.WriteLine("Rebuilding Database");

            new RunProcessAndStreamOutput(Settings.NUnit, Path.Combine(website_base, rebuild_dir, $"{rebuild_dir}.dll")).RunAndGetSuccess();
        }

        protected override string TextBefore { get; }
    }
}