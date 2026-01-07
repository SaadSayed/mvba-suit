using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Builder.Tasks;
using NDesk.Options;

namespace Builder
{
    static class Program
    {
        public static void Main(string[] args)
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            Console.WriteLine("Starting Builder.exe version "+ version);
            DeleteGuidDirectories();
            var settings = Configure(args);

            if (settings.WaitInactive.HasValue && settings.WaitInactive > 0)
            {
                settings.Tasks[WaitForUserActivityToStop.Name].Run(settings);
            }

            TextWriter originalStdOut = null;
            if (settings.Quiet)
            {
                originalStdOut = Console.Out;
                Console.SetOut(new StreamWriter(new CustomStream(originalStdOut)));
            }
            else
            {
                new DisplayYamlSettings().Run(settings);
            }

            var messages_dir = settings.Yaml[SettingKeysUsedByTasks.SuitSystemMessages];
            Console.WriteLine($"Ensuring Messages Dir {messages_dir} exists");
            if (!Directory.Exists(messages_dir))
            {
                Console.WriteLine($"Creating Messages Dir: {messages_dir}");
                Directory.CreateDirectory(messages_dir);
            }
            else
            {
                Console.WriteLine($"Messages Dir {messages_dir} exists");
            }

            settings.Tasks[settings.TaskName].Run(settings);

            if (settings.Quiet)
            {
                Console.Out.Close();
                // ReSharper disable once AssignNullToNotNullAttribute
                Console.SetOut(originalStdOut);
                Console.WriteLine();
            }

            Console.WriteLine("Done...");
            Environment.Exit(0);
        }

        private static IEnumerable<Type> GetAllTypesThatImplementInterface<T>()
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(x=>!x.IsAbstract)
                .Where(p => typeof(T).IsAssignableFrom(p) && !p.IsInterface);
        }

        private static Settings Configure(string[] args)
        {
            var buildTasks = GetAllTypesThatImplementInterface<IBuildTask>()
                .Select(x=>(IBuildTask)Activator.CreateInstance(x))
                .ToDictionary(x=>x.TaskName, x=>x);

            // verify that prerequisites are valid
            foreach (var task in buildTasks.Values.Where(x => x.Prerequisites.Length > 0))
            {
                var missingPrerequisites = task.Prerequisites.Where(x => !buildTasks.ContainsKey(x)).ToList();
                if (!missingPrerequisites.Any())
                {
                    continue;
                }

                Console.Error.WriteLine("build task " + task.TaskName + " has undefined prerequisite task(s): " + string.Join(", ", missingPrerequisites));
                Environment.Exit(1);
            }

            var settings = new Settings(buildTasks);
            
            ProcessArgs(settings, args);
            settings.Yaml = CustomConfig.ReadYaml(Settings.SETTINGS_DIR, settings.Environment);


            return settings;
        }

        private static void ProcessArgs(Settings settings, IEnumerable<string> args)
        {
            var options = new OptionSet
            {
                {
                    "environment=", "Which settings/.yaml file to use", HandleEnvironment
                },
                {
                    "compile_mode=", "Debug or Release", HandleCompileMode
                },
                {
                    "build=", "Which build to use", v => TaskHandler.VersionNumberFromArchiveFileName = v
                },
                {
                    "q|quiet", "Quiet", v => 
                    { 
                        settings.Quiet = true;
                    }
                },
                {
                    "nq|noquiet", "No Quiet", v =>
                    {
                        settings.Quiet = false;
                    }
                },
                {
                    "w=|wait_inactive=", "Wait for the system to be inactive at least N minutes", v => settings.WaitInactive = int.Parse(v)
                },
                { "<>", v =>
                    {
                        if (v.StartsWith("environment="))
                        {
                            var parts = v.Split('=');
                            var env = parts[1];

                            HandleEnvironment(env);
                            return;
                        }

                        if (v.StartsWith("compile_mode="))
                        {
                            var parts = v.Split('=');
                            var compileMode = parts[1];
                            HandleCompileMode(compileMode);
                            return;
                        }
                        var taskName = ":" + v;
                        if (!settings.Tasks.ContainsKey(taskName))
                        {
                            Console.Error.WriteLine("'"+v+"' is not a valid build task name");
                            Environment.Exit(4);
                        }
                        settings.TaskName = taskName;
                    }
                }
            };
            options.Parse(args);
            if (string.IsNullOrEmpty(settings.CompileMode))
            {
                settings.CompileMode = "Debug";
            }

            return;

            void HandleCompileMode(string v)
            {
                if (v != "Debug" && v != "Release")
                {
                    Console.Error.WriteLine("compile_mode should be Debug or Release");
                    Environment.Exit(3);
                }

                settings.CompileMode = v;
            }

            void HandleEnvironment(string v)
            {
                v = v.Replace("'", "");
                if (!File.Exists(Path.Combine(".", "settings\\" + v + ".yaml")))
                {
                    Console.Error.WriteLine("Can't find setting file settings\\" + v + ".yaml");
                    Environment.Exit(2);
                }

                settings.Environment = v;
            }
        }

        private static void DeleteGuidDirectories()
        {
            var currentDirectory = Environment.CurrentDirectory;
            Console.WriteLine($"The current directory is {currentDirectory}");

            var dirs = Directory.GetDirectories(".").ToList();
            dirs = dirs
                .Where(x=>Regex.IsMatch(Path.GetFileName(x), "[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}$"))
                .ToList();
            if (dirs.Count == 0)
            {
                return;
            }

            foreach (var dir in dirs)
            {
                Directory.Delete(dir);
            }
        }
    }
}
