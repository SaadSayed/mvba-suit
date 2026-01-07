using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class CopyDist : TaskHandler
    {
        public const string Name = ":copy_dist";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var toolsZip = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.tools, VersionNumberFromArchiveFileName);
            if (VersionNumberFromArchiveFileName is null)
            {
                var version = GetVersionFromFilePath(toolsZip);
                VersionNumberFromArchiveFileName = version.ToString(); // force all to use same build as above
            }

            var webZip = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.web, VersionNumberFromArchiveFileName);
            var processorZip = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.processor, VersionNumberFromArchiveFileName);
            var databaseRebuildQueuedCommandZip = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.database_rebuild, VersionNumberFromArchiveFileName);
            var databaseUpdateQueuedCommandZip = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.database_update, VersionNumberFromArchiveFileName);

            if (!settings.ContainsKey(SettingKeysUsedByTasks.DistDirectory) || settings[SettingKeysUsedByTasks.DistDirectory] == "")
            {
                Console.Error.WriteLine();
                Console.Error.WriteLine("There is not a dist_directory setting in the settings file or it is blank.");
                Console.Error.WriteLine("Can not copy files from the distribution folder.");
            }
            else if (!settings.ContainsKey(SettingKeysUsedByTasks.CopyDistDirectory) || settings[SettingKeysUsedByTasks.CopyDistDirectory] == "")
            {
                Console.Error.WriteLine();
                Console.Error.WriteLine("There is not a copy_dist_directory setting in the settings file or it is blank.");
                Console.Error.WriteLine("Can not copy files to the deployment folder.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Copying files from distribution to deployment folder...");
                Console.WriteLine();
                Console.WriteLine($"Copying the following files from the {settings[SettingKeysUsedByTasks.DistDirectory]} folder");
                Console.WriteLine($"to the {settings[SettingKeysUsedByTasks.CopyDistDirectory]} folder:");
                Console.WriteLine();
                Console.WriteLine($"   {toolsZip}");
                Console.WriteLine($"   {webZip}");
                Console.WriteLine($"   {processorZip}");
                Console.WriteLine($"   {databaseRebuildQueuedCommandZip}");
                Console.WriteLine($"   {databaseUpdateQueuedCommandZip}");
                Console.WriteLine();

                // try
                // {
                //     Directory.CreateDirectory(settings[SettingKeysUsedByTasks.CopyDistDirectory]);
                // }
                // catch (IOException e)
                // {
                //     // create directory failed, that would only be a problem if it doesn't exist, so try to keep going
                //     Console.WriteLine(e);
                // }
                File.Copy(toolsZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], Path.GetFileName(toolsZip)), true);
                File.Copy(webZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], Path.GetFileName(webZip)), true);
                File.Copy(processorZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], Path.GetFileName(processorZip)), true);
                File.Copy(databaseRebuildQueuedCommandZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], Path.GetFileName(databaseRebuildQueuedCommandZip)), true);
                File.Copy(databaseUpdateQueuedCommandZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], Path.GetFileName(databaseUpdateQueuedCommandZip)), true);

                foreach (var file in Directory.GetFiles(settings[SettingKeysUsedByTasks.DistDirectory], "*.bat"))
                {
                    File.Copy(file, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], Path.GetFileName(file)), true);
                }

                File.AppendAllLines(Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory], "deploy.log"), new []{ DateTime.Now+": Deployed " + Path.GetFileName(webZip) });

                if (!settings.ContainsKey(SettingKeysUsedByTasks.CopyDistDirectory2) || settings[SettingKeysUsedByTasks.CopyDistDirectory2] == "")
                {
                    return;
                }

                Console.WriteLine($"Copying the same files from the {settings[SettingKeysUsedByTasks.DistDirectory]} folder");
                Console.WriteLine($"to the {settings[SettingKeysUsedByTasks.CopyDistDirectory2]} folder.");

                try
                {
                    File.Copy(toolsZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory2], Path.GetFileName(toolsZip)), true);
                    File.Copy(webZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory2], Path.GetFileName(webZip)), true);
                    File.Copy(processorZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory2], Path.GetFileName(processorZip)), true);
                    File.Copy(databaseRebuildQueuedCommandZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory2], Path.GetFileName(databaseRebuildQueuedCommandZip)), true);
                    File.Copy(databaseUpdateQueuedCommandZip, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory2], Path.GetFileName(databaseUpdateQueuedCommandZip)), true);

                    foreach (var file in Directory.GetFiles(settings[SettingKeysUsedByTasks.DistDirectory], "*.bat"))
                    {
                        File.Copy(file, Path.Combine(settings[SettingKeysUsedByTasks.CopyDistDirectory2], Path.GetFileName(file)), true);
                    }
                }
                catch (IOException exception)
                {
                    if (exception.Message.Contains("The user name or password is incorrect"))
                    {
                        // this is some Microsoft identity issue - don't fail the build for this
                    }
                    else
                    {
                        Console.WriteLine(exception);
                        throw;
                    }
                }
            }
        }

        protected override string TextBefore { get; }
    }
}