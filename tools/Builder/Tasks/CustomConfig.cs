using System;
using System.Collections.Specialized;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class CustomConfig : TaskHandler
    {
        public const string Name = ":custom_config";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
			GenerateCustomConfigs($"{ConfigFiles.web}.template", Path.Combine(props.archive, BuildSettings.web, "Web.config"), "testmaster", "testrelease", "prod", "impactWeb-Test_impact-test-master", "impactWeb-Test_impact-test-release", "devAgentMaster_uitests", "devAgentRelease_uitests");
			GenerateCustomConfigs($"{ConfigFiles.processor}.template", Path.Combine(props.archive, BuildSettings.processor, $"{DeployDirSettings.processor}.exe.config"), "testmaster", "testrelease", "prod", "impactWeb-Test_impact-test-master", "impactWeb-Test_impact-test-release", "devAgentMaster_uitests", "devAgentRelease_uitests");
			GenerateCustomConfigs($"{ConfigFiles.web_ui_tests}.template", Path.Combine(props.archive, BuildSettings.tests, "SuitSystem.Web.UI.Tests.dll.config"), "devAgentMaster_uitests", "devAgentRelease_uitests");
			GenerateCustomConfigs($"{ConfigFiles.ui_other_tests}.template", Path.Combine(props.archive, BuildSettings.tests, "SuitSystem.Tests.Slow.dll.config"), "devAgentMaster_uitests", "devAgentRelease_uitests");
			GenerateCustomConfigs($"{ConfigFiles.web_ui_efiling_tests}.template", Path.Combine(props.archive, BuildSettings.tests, "SuitSystem.Web.UI.EFiling.Tests.dll.config"), "devAgentMaster_uitests", "devAgentRelease_uitests");
			GenerateCustomConfigs($"{ConfigFiles.database_rebuild}.template", Path.Combine(props.archive, BuildSettings.database_rebuild, $"{DeployDirSettings.database_rebuild}.dll.config"), "testmaster", "testrelease", "impactWeb-Test_impact-test-master", "impactWeb-Test_impact-test-release", "devAgentMaster_uitests", "devAgentRelease_uitests");
			GenerateCustomConfigs($"{ConfigFiles.database_update}.template", Path.Combine(props.archive, BuildSettings.database_update, $"{DeployDirSettings.database_update}.dll.config"), "testmaster", "testrelease", "prod", "impactWeb-Test_impact-test-master", "impactWeb-Test_impact-test-release", "devAgentMaster_uitests", "devAgentRelease_uitests");

		}

		private void GenerateCustomConfigs(string templateFilePath, string outputFile, params string[] environments)
        {
            foreach (var env in environments)
            {
                GenerateConfig(props.settings_directory, env, templateFilePath, $"{outputFile}.{env}");
            }
        }

        private static void GenerateConfig(string settingsDirectory, string env, string templateFilePath, string configFilePath)
        {
            var envSettings = ReadYaml(settingsDirectory, env);
            BuildConfigFiles.WriteConfig(configFilePath, templateFilePath, envSettings);
        }

        public static StringDictionary ReadYaml(string settingsDir, string environment)
        {
            var yaml = new StringDictionary();
            var defaultYamlFile = $"{settingsDir}\\{environment}.default.yaml";
            if (File.Exists(defaultYamlFile))
            {
                yaml = ParseYaml(defaultYamlFile);
            }
            var overrideYamlFile = $"{settingsDir}\\{environment}.yaml";
            if (File.Exists(overrideYamlFile))
            {
                var overrides = ParseYaml(overrideYamlFile);
                foreach (string key in overrides.Keys)
                {
                    yaml[key] = overrides[key];
                }
            }

            return yaml;
        }

        private static StringDictionary ParseYaml(string source)
        {
            var items = new StringDictionary();
            var yaml = File.ReadLines(source);
            foreach (var line in yaml)
            {
                var colonSpaceIdx = line.IndexOf(": ", StringComparison.CurrentCulture);
                if (colonSpaceIdx == -1)
                {
                    continue;
                }

                var key = line.Substring(0, colonSpaceIdx).Trim();
                var value = line.Substring(colonSpaceIdx + ": ".Length);
                if (value.StartsWith("'") && value.EndsWith("'") || value.StartsWith("\"") && value.EndsWith("\""))
                {
                    value = value.Substring(1, value.Length - 2);
                }

                items[key] = value;
                // if (key.StartsWith(":"))
                // {
                //     key = key.Substring(1);
                // }
                // items[key] = value;
            }
            return items;
        }

        protected override string TextBefore { get; }
    }
}