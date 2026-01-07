using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Builder.Domain;
using ICSharpCode.SharpZipLib.Zip;

namespace Builder.Tasks
{
    internal abstract class TaskHandler : IBuildTask
    {
        private Settings _settings;
        protected abstract void Handle();

        protected abstract string TextBefore { get; }
        protected abstract string TextAfter { get; }

        public abstract string TaskName { get; }
        public abstract string[] Prerequisites { get; }

        #region Settings

        public static string VersionNumberFromArchiveFileName { get; set; }

        protected string BuildNumber
        {
            get
            {
                var gitTag = BuildNumberWithGitHash; // looks something like v0.1.0-63-g3f10c2e
                var parts = gitTag.Split('-');
                var baseVersion = parts[0].Substring(1);
                var gitBuildRevisionNumber = parts[1];
                var buildNumber = $"{baseVersion}.{gitBuildRevisionNumber}";
                return buildNumber;
            }
        }

        protected string BuildNumberWithGitHash
        {
            get
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = settings[SettingKeysUsedByTasks.GitExe],
                        Arguments = "describe --long",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };

                process.Start();

                var output = process.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit();
                return output;
            }
        }

        protected ConfigFileSettings ConfigFiles { get; private set; }
        protected TestsSettings Tests { get; private set; }
        protected TestsPathSettings TestsPath { get; private set; }
        protected StringDictionary settings => _settings.Yaml;
        protected string environment => _settings.Environment;
        protected PropSettings props { get; private set; }
        protected DateTime Beginning { get; private set; }
        protected string CompileMode => _settings.CompileMode;
        protected int? WaitInactive => _settings.WaitInactive;

        protected static string MsBuild
        {
            get
            {
                var expectedLocations = new[]
                {
	                @"C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\",
					@"C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\",
                    @"C:\Program Files (x86)\Microsoft Visual Studio\2017\BuildTools\MSBuild\15.0\Bin\",
                    @"C:\Program Files (x86)\Microsoft Visual Studio\2017\Professional\MSBuild\15.0\Bin\", // path when VS is installed
                    @"C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\"
                };
                var loc = expectedLocations.FirstOrDefault(Directory.Exists);
                if (loc is null)
                {
                    Console.Error.WriteLine("Can't find MSBUILD");
                    Environment.Exit(17);
                }

                return Path.Combine(loc, "msbuild.exe");
            }
        }

        protected string COPYRIGHT => _settings.COPYRIGHT;
        protected bool Quiet => _settings.Quiet;
        public const string TASK_PREFIX = "-----------------";
        #endregion

        public void Run(Settings s)
        {
            if (s.TasksExecuted.Contains(TaskName))
            {
                Console.WriteLine("-- Ignoring duplicate task " + TaskName);
                return;
            }
            s.TasksExecuted.Add(TaskName);

            Beginning = DateTime.Now;
            _settings = s;

            SetProperties();

            ExecutePrerequisites();

            Console.WriteLine(TASK_PREFIX+" Running " + TaskName + (TextBefore?.Length > 0 ? " -- " + TextBefore : ""));
            Console.Out.Flush();
            Handle();
            Console.WriteLine(TASK_PREFIX+" Ran " + TaskName + (TextAfter?.Length > 0 ? " -- " + TextAfter : ""));
            Console.Out.Flush();
        }

        public static string FindNpmPath()
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c where npm",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };

            try
            {
                using (var process = Process.Start(processStartInfo))
                {
                    if (process == null) return null;
                    string output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();

                    if (process.ExitCode == 0 && !string.IsNullOrEmpty(output))
                    {
                        // The output will be the full path, e.g., C:\Program Files\nodejs\npm
                        // We need to add ".cmd" to it to make it an executable
                        string npmPath = output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)[0];
                        return npmPath + ".cmd";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finding npm path: {ex.Message}");
            }

            return null;
        }
    private void SetProperties()
        {
            props = new PropSettings
            {
                archive = "build_suit",
                web = "src/SuitSystem.Web",
                ui = "src/SuitSystem.UI",
                processor = "src/SuitSystem.MessageProcessor",
                messages_dir = "src/SuitSystem.Messages",
                settings_directory = "settings"
            };
            Tests = new TestsSettings
            {
                tests = "SuitSystem.Tests",
                qunit_tests = "SuitSystem.Web.QUnit.Tests",
                web_ui = "SuitSystem.Web.UI.Tests",
                ui_other = "SuitSystem.Tests.Slow",
                web_ui_efiling = "SuitSystem.Web.UI.EFiling.Tests",
                web_tests = "SuitSystem.Web.Tests",
                dataload_tests = "SuitSystem.Tests.Dataload",
                database_rebuild = "SuitSystem.Utilities.DatabaseRebuild",
                database_update = "SuitSystem.Utilities.DatabaseUpdate",
                fakes = "Tests.Fakes"
            };

            ConfigFiles = new ConfigFileSettings
            {
                web = Path.Combine(props.web, "Web.config"),
                processor = Path.Combine(props.processor, "App.config"),
                web_ui_tests = Path.Combine("src", Tests.web_ui, "App.config"),
                tests = Path.Combine("src", Tests.tests, "App.config"),
                qunit_tests = Path.Combine("src", Tests.qunit_tests, "App.config"),
                web_tests = Path.Combine("src", Tests.web_tests, "App.config"),
                ui_other_tests = Path.Combine("src", Tests.ui_other, "App.config"),
                web_ui_efiling_tests = Path.Combine("src", Tests.web_ui_efiling, "App.config"),
                database_rebuild = Path.Combine("src", Tests.database_rebuild, "App.config"),
                database_update = Path.Combine("src", Tests.database_update, "App.config"),
                dataload_tests = Path.Combine("src", Tests.dataload_tests, "App.config"),
            };

            TestsPath = new TestsPathSettings
            {
                tests = Path.Combine("src", Tests.tests, "bin", CompileMode),
                web_ui = Path.Combine("src", Tests.web_ui, "bin", CompileMode),
                ui_other = Path.Combine("src", Tests.ui_other, "bin", CompileMode),
                web_ui_efiling = Path.Combine("src", Tests.web_ui_efiling, "bin", CompileMode),
                web = Path.Combine("src", Tests.web_tests, "bin", CompileMode),
                database_rebuild = Path.Combine("src", Tests.database_rebuild, "bin", CompileMode),
                database_update = Path.Combine("src", Tests.database_update, "bin", CompileMode),
                dataload_tests = Path.Combine("src", Tests.dataload_tests, "bin", CompileMode),
                fakes = Path.Combine("src", Tests.fakes, "bin", CompileMode)
            };
        }

        private void ExecutePrerequisites()
        {
            if (!Prerequisites.Any())
            {
                return;
            }
            Console.WriteLine(TASK_PREFIX + " Running prerequisites for " + TaskName);
            foreach (var prerequisite in Prerequisites)
            {
                _settings.Tasks[prerequisite].Run(_settings);
                _settings.TasksExecuted.Add(prerequisite);
            }
        }

        protected static string GetTestAssemblyPath(string path, string assembly)
        {
            return $"{path}/{assembly}.dll".Replace("/", "\\");
        }

        protected internal static void SafeDeleteDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                return;
            }
            Console.WriteLine($"Deleting {path}");
            Directory.Delete(path, true);
        }

        protected static void CopyFiles(string source, string dest, string[] excludes = null, bool deleteDest = false)
        {
            Console.WriteLine("\tCopying files from "+source+" to "+dest);
            var files = Directory.GetFiles(source)
                .Where(x => excludes is null || excludes.Length == 0 || !FileMatchesExclude(x))
                .ToList();
            if (deleteDest)
            {
                SafeDeleteDirectory(dest);
            }
            Directory.CreateDirectory(dest);

            foreach (var file in files)
            {
                var destFileName = Path.Combine(dest, Path.GetFileName(file));
                File.Copy(file, destFileName, true);
            }

            foreach (var subDir in Directory.GetDirectories(source))
            {
                if (!(excludes is null))
                {
                    var subDirName = Path.GetFileName(subDir);
                    if (excludes.Contains(subDirName))
                    {
                        continue;
                    }
                }
                var newDestinationDir = Path.Combine(dest, Path.GetFileName(subDir));
                CopyFiles(subDir, newDestinationDir, excludes, deleteDest);
            }

            return;

            bool FileMatchesExclude(string uri)
            {
                var fullPath = Path.GetFullPath(uri);
                var file = Path.GetFileName(fullPath);
                foreach (var exclude in excludes)
                {
                    if (exclude.StartsWith("."))
                    {
                        return uri.EndsWith(exclude);
                    }

                    if (file == exclude)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        protected static string GetZip(string dir, string fileStartsWith, string buildNumber=null)
        {
            Console.WriteLine($"{nameof(GetZip)} - dir: {dir}");
            Console.WriteLine($"{nameof(GetZip)} - file starts with: {fileStartsWith}");
            if (!string.IsNullOrEmpty(buildNumber))
            {
                Console.WriteLine($"{nameof(GetZip)} - requested build number: {buildNumber}");
                return Path.Combine(dir, $"{fileStartsWith}_{buildNumber}.zip");
            }

            var mostRecentFile = GetMostRecentFile(dir, $"{fileStartsWith}_*.zip");
            return mostRecentFile;
        }

        protected internal static void Unzip(string zipFilePath, string outputFolderPath)
        {
            using (var zipStream = new ZipInputStream(File.OpenRead(zipFilePath)))
            {
                ZipEntry entry;
                while ((entry = zipStream.GetNextEntry()) != null)
                {
                    var entryName = entry.Name;
                    var entryPath = Path.Combine(outputFolderPath, entryName);

                    if (string.IsNullOrEmpty(entryName))
                    {
                        continue;
                    }
                    if (entry.IsDirectory)
                    {
                        Directory.CreateDirectory(entryPath);
                        continue;
                    }
                    
                    var directoryName = Path.GetDirectoryName(entryPath);
                    if (!Directory.Exists(directoryName))
                    {
                        // ReSharper disable once AssignNullToNotNullAttribute
                        Directory.CreateDirectory(directoryName);
                    }

                    using (var fileStream = File.Create(entryPath))
                    {
                        var buffer = new byte[4096];
                        int bytesRead;
                        while ((bytesRead = zipStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fileStream.Write(buffer, 0, bytesRead);
                        }
                    }
                }
            }
        }

        private static string GetMostRecentFile(string path, string searchPattern)
        {
            var entries = GetFilesMatching(path, searchPattern);
            return !entries.Any() ? null : entries.Last();
        }

        private static List<string> GetFilesMatching(string path, string searchPattern)
        {
            Console.WriteLine($"{nameof(GetMostRecentFile)} - path: {path}");
            Console.WriteLine($"{nameof(GetMostRecentFile)} - search pattern: {searchPattern}");
            var entries = Directory.GetFiles(path, searchPattern).Where(x=>!x.Contains(" - Copy")).OrderBy(GetVersionFromFilePath).ToList();
            return entries;
        }

        protected static Version GetVersionFromFilePath(string filePath)
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            var versionString = new string(fileName.Reverse().TakeWhile(x => char.IsDigit(x) || x == '.').Reverse().ToArray());
            try
            {
                var version = new Version(versionString);
                return version;
            }
            catch (ArgumentException _)
            {
                Console.WriteLine("Found version "+versionString+" in "+fileName);
                throw;
            }
        }

        protected static void TryKillProcessByName(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName)) throw new ArgumentException("Process name cannot be null or empty.", nameof(processName));

            try
            {
                var processes = Process.GetProcessesByName(processName);
                if (processes.Length == 0)
                {
                    Console.WriteLine($"No processes found with the name '{processName}'.");
                    return;
                }

                foreach (var process in processes)
                {
                    try
                    {
                        Console.WriteLine($"Attempting to kill process: {process.ProcessName} with ID: {process.Id}");

                        // Use the no-argument overload for older .NET versions
                        process.Kill();

                        // Wait for the process to exit, with a timeout
                        process.WaitForExit(5000);

                        if (process.HasExited)
                        {
                            Console.WriteLine($"Successfully killed process '{processName}' (ID: {process.Id}).");
                        }
                        else
                        {
                            Console.WriteLine($"Process '{processName}' (ID: {process.Id}) did not exit within the timeout.");
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine($"Process '{processName}' (ID: {process.Id}) has already exited.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to kill process '{processName}' (ID: {process.Id}): {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while trying to find processes by name '{processName}': {ex.Message}");
            }
        }
    }
}