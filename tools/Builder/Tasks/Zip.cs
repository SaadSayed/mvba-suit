using System;
using System.IO;
using Builder.Domain;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace Builder.Tasks
{
    internal class Zip : TaskHandler
    {
        public const string Name = ":zip";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var zipFolder = Path.Combine(props.archive, "zip");
            Directory.CreateDirectory(zipFolder);

            var buildNumber = BuildNumber;
            Console.WriteLine($"Building archives for {CompileMode} mode of version {buildNumber} in {zipFolder}");

            ZipFiles(Path.Combine(props.archive, BuildSettings.web), $"{DeployDirSettings.web}_{buildNumber}", zipFolder);
            ZipFiles(Path.Combine(props.archive, BuildSettings.processor), $"{DeployDirSettings.processor}_{buildNumber}", zipFolder);
            ZipFiles(Path.Combine(props.archive, BuildSettings.tests), $"{DeployDirSettings.tests}_{buildNumber}", zipFolder);
            ZipFiles(Path.Combine(props.archive, BuildSettings.database_rebuild), $"{DeployDirSettings.database_rebuild}_{buildNumber}", zipFolder);
            ZipFiles(Path.Combine(props.archive, BuildSettings.database_update), $"{DeployDirSettings.database_update}_{buildNumber}", zipFolder);
            ZipFiles(Path.Combine(props.archive, BuildSettings.tools), $"{DeployDirSettings.tools}_{buildNumber}", zipFolder);

            foreach (var file in Directory.GetFiles(Path.Combine(props.archive, BuildSettings.deploy), "*.bat"))
            {
                File.Copy(file, Path.Combine(zipFolder, Path.GetFileName(file)));
            }
            SafeDeleteDirectory(Path.Combine(props.archive, BuildSettings.deploy));

            if (!settings.ContainsKey(SettingKeysUsedByTasks.DistDirectory) || settings[SettingKeysUsedByTasks.DistDirectory] == "")
            {
                Console.Error.WriteLine();
                Console.Error.WriteLine("There is not a dist_directory setting in the settings file or it is blank.");
                Console.Error.WriteLine("The build artifacts were not copied to a distribution folder.");
            }
            else
            {
                Directory.CreateDirectory(settings[SettingKeysUsedByTasks.DistDirectory]);
                Console.WriteLine($"Copying the archive files from {zipFolder} to ${settings[SettingKeysUsedByTasks.DistDirectory]}");
                CopyFiles(zipFolder, settings[SettingKeysUsedByTasks.DistDirectory], deleteDest:false);
            }

            if (settings.ContainsKey(SettingKeysUsedByTasks.DistDirectory2) && settings[SettingKeysUsedByTasks.DistDirectory2] != "")
            {
                Directory.CreateDirectory(settings[SettingKeysUsedByTasks.DistDirectory2]);
                Console.WriteLine($"Copying the archive files from {zipFolder} to {settings[SettingKeysUsedByTasks.DistDirectory2]}");
                CopyFiles(zipFolder, settings[SettingKeysUsedByTasks.DistDirectory2], deleteDest: false);
            }

            SafeDeleteDirectory(zipFolder);
        }

        private static void ZipFiles(string directoryToZip, string zipFileName, string zipFolder)
        {
            CreateZipArchive(directoryToZip, Path.Combine(zipFolder, $"{zipFileName}.zip"));
            SafeDeleteDirectory(directoryToZip);
        }

        private static void CreateZipArchive(string sourceFolderPath, string destinationZipPath)
        {
            using (var fsOut = File.Create(destinationZipPath))
            {
                using (var zipStream = new ZipOutputStream(fsOut))
                {
                    CompressFolder(sourceFolderPath, zipStream, sourceFolderPath);
                }
            }
        }


        private static void CompressFolder(string path, ZipOutputStream zipStream, string basePath)
        {
            // https://github.com/icsharpcode/SharpZipLib/wiki/Create-a-Zip-with-full-control-over-content
            var files = Directory.GetFiles(path);

            foreach (var filename in files)
            {
                var fi = new FileInfo(filename);

                // Make the name in zip based on the folder
                var entryName = filename.Substring(basePath.Length+1);

                // Remove drive from name and fix slash direction
                entryName = ZipEntry.CleanName(entryName);

                var newEntry = new ZipEntry(entryName)
                {
                    // Note the zip format stores 2 second granularity
                    DateTime = fi.LastWriteTime,
                    // Specifying the AESKeySize triggers AES encryption. 
                    // Allowable values are 0 (off), 128 or 256.
                    // A password on the ZipOutputStream is required if using AES.
                    //   newEntry.AESKeySize = 256;
                    // To permit the zip to be unpacked by built-in extractor in WinXP and Server2003,
                    // WinZip 8, Java, and other older code, you need to do one of the following: 
                    // Specify UseZip64.Off, or set the Size.
                    // If the file may be bigger than 4GB, or you do not need WinXP built-in compatibility, 
                    // you do not need either, but the zip will be in Zip64 format which
                    // not all utilities can understand.
                    //   zipStream.UseZip64 = UseZip64.Off;
                    Size = fi.Length
                };

                zipStream.PutNextEntry(newEntry);

                // Zip the file in buffered chunks
                // the "using" will close the stream even if an exception occurs
                var buffer = new byte[4096];
                using (var fsInput = File.OpenRead(filename))
                {
                    StreamUtils.Copy(fsInput, zipStream, buffer);
                }
                zipStream.CloseEntry();
            }

            // Recursively call CompressFolder on all folders in path
            var folders = Directory.GetDirectories(path);
            foreach (var folder in folders)
            {
                CompressFolder(folder, zipStream, basePath);
            }
        }

        protected override string TextBefore => "Zipping up the build artifacts and copying them to the distribution folder...";
    }
}