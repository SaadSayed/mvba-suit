using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class CheckConfigAssemblyBindingVersions : TaskHandler
    {
        public const string Name = ":check_config_assembly_binding_versions";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        protected override string TextBefore => "Checking assembly binding versions in Web.Config and App.Config files ...";
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var assemblyVersions = new Dictionary<string, List<UsageInfo>>();
            foreach (var property in typeof(ConfigFileSettings).GetProperties())
            {
                var configFilePath = (string)property.GetValue(ConfigFiles);

                ReadAssemblyVersions(assemblyVersions, configFilePath);
            }

            var assembliesWithMultipleVersions = assemblyVersions.Values.Where(x => x.Select(y => y.Version).Distinct().Count() > 1).ToList();
            if (!assembliesWithMultipleVersions.Any())
            {
                return;
            }

            Console.Error.WriteLine("The following config files have conflicting assembly binding versions:");
            foreach (var lst in assembliesWithMultipleVersions)
            {
                var versions = lst.Select(x => x.Version).Distinct().OrderBy(x=>x).ToList();
                var assemblyName = lst.First().AssemblyName;
                foreach (var version in versions)
                {
                    Console.Error.WriteLine("Assembly: "+assemblyName);
                    Console.Error.WriteLine("Version: "+version);
                    Console.Error.WriteLine("Files: ");
                    var matches = lst.Where(x => x.Version == version).ToList();
                    foreach (var match in matches)
                    {
                        Console.Error.WriteLine("\t"+match.ConfigFile);
                    }
                }
            }
            Environment.Exit(122);
        }

        private void ReadAssemblyVersions(IDictionary<string, List<UsageInfo>> assemblyVersions, string configFilePath)
        {
            Console.WriteLine("Reading "+configFilePath);

            var contents = File.ReadAllLines(configFilePath);
            var assemblyLines = contents.Where(x => x.Contains("assemblyIdentity")).ToList();
            var bindingLines = contents.Where(x => x.Contains("bindingRedirect")).ToList();
            if (assemblyLines.Count != bindingLines.Count)
            {
                Console.Error.WriteLine($"** {configFilePath} has {assemblyLines.Count} assemblyIdentity lines but {bindingLines.Count} bindingRedirect lines");
                Environment.Exit(123);
            }

            foreach (var usageInfo in assemblyLines.Zip(bindingLines, CreateUsageInfo))
            {
                if (!assemblyVersions.TryGetValue(usageInfo.AssemblyName, out var lst))
                {
                    lst = new List<UsageInfo>();
                    assemblyVersions.Add(usageInfo.AssemblyName, lst);
                }
                lst.Add(usageInfo);
            }

            return;

            UsageInfo CreateUsageInfo(string assemblyLine, string bindingLine)
            {
                // assembly line example: <assemblyIdentity name="System.Buffers" publicKeyToken="cc7b13ffcd2ddd51" culture="neutral" />
                // binding line example: <bindingRedirect oldVersion="0.0.0.0-4.0.3.0" newVersion="4.0.3.0" />

                var assemblyNameAttribute = assemblyLine.Split(' ').FirstOrDefault(x => x.StartsWith("name"));
                if (string.IsNullOrEmpty(assemblyNameAttribute))
                {
                    Console.Error.WriteLine($"** {configFilePath} assembly line does not have a name attribute: "+assemblyLine);
                    Environment.Exit(124);
                }

                var bindingVersionAttribute = bindingLine.Split(' ').FirstOrDefault(x => x.StartsWith("newVersion"));
                if (string.IsNullOrEmpty(bindingVersionAttribute))
                {
                    Console.Error.WriteLine($"** {configFilePath} assembly line does not have a name attribute: " + bindingLine);
                    Environment.Exit(125);
                }

                var assemblyName = assemblyNameAttribute.Split('"')[1];
                var bindingVersion = bindingVersionAttribute.Split('"')[1];
                return new UsageInfo
                {
                    ConfigFile = configFilePath,
                    Version = new Version(bindingVersion),
                    AssemblyName = assemblyName
                };
            }
        }

        private class UsageInfo
        {
            public string ConfigFile { get; set; }
            public Version Version { get; set; }
            public string AssemblyName { get; set; }
        }
    }
}