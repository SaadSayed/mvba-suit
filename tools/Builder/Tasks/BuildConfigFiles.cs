using System;
using System.Collections.Specialized;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class BuildConfigFiles : TaskHandler
    {
        public const string Name = ":default_config";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        protected override string TextBefore => "Replacing Web.Config and App.Config files with the environment specific information ...";
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            foreach (var property in typeof(ConfigFileSettings).GetProperties())
            {
                var configFilePath = (string)property.GetValue(ConfigFiles);
                var templateFilePath = configFilePath + ".template";
                WriteConfig(configFilePath, templateFilePath, settings);
            }
        }

        public static void WriteConfig(string configFilePath, string templateFilePath, StringDictionary envSettings)
        {
            Console.WriteLine("Generating "+configFilePath);

            var contents = File.ReadAllText(templateFilePath);
            var parts = contents.Split(new []{"<%="}, StringSplitOptions.None);
            for (var index = 1; index < parts.Length; index++)
            {
                var part = parts[index];
                var subParts = part.Split(new []{"%>"}, StringSplitOptions.None);
                if (subParts.Length != 2)
                {
                    var end = part.IndexOf("\n", StringComparison.CurrentCulture);
                    if (end != -1)
                    {
                        part = part.Substring(0, end);
                    }
                    Console.Error.WriteLine("Could not find end marker for replacement: " + part + " found in file " + templateFilePath);
                    Environment.Exit(7);
                }

                var key = subParts[0].Trim();
                if (!envSettings.ContainsKey(key))
                {
                    if (!envSettings.ContainsKey(":" + key))
                    {
                        Console.Error.WriteLine("\tCould not find replacement for key: " + key +" found in file "+templateFilePath);
                        // Environment.Exit(6);
                    }
                    else
                    {
                        key = ":" + key;
                    }
                }

                subParts[0] = envSettings[key];
                parts[index] = string.Join("", subParts);
            }

            contents = string.Join("", parts);
            File.WriteAllText(configFilePath, contents);
        }
    }
}