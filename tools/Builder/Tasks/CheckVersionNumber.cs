using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class CheckVersionNumber : TaskHandler
    {
        public const string Name = ":check_version_number";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var web_dist = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.web, VersionNumberFromArchiveFileName);
            if (VersionNumberFromArchiveFileName is null)
            {
                var version = GetVersionFromFilePath(web_dist);
                VersionNumberFromArchiveFileName = version.ToString(); // force all to use same build as above
            }
            Console.WriteLine("\tVersion number is: "+VersionNumberFromArchiveFileName);
        }

        protected override string TextBefore { get; }
    }
}