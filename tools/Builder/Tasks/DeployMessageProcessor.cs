using System;
using System.Collections.Generic;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class DeployMessageProcessor : TaskHandler
    {
        public const string MessageProcessorExeName = "SuitSystem.MessageProcessor.exe";
        public const string Name = ":deploy_message_processor";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new [] { StopMessageProcessor.Name, UninstallMessageProcessor.Name };

        protected override void Handle()
        {
            var website_base = settings[SettingKeysUsedByTasks.Website];
            var dist_directory = settings[SettingKeysUsedByTasks.DistDirectory];
            var services = new Dictionary<string, ServiceDefinition>
            {
                {
                    settings[SettingKeysUsedByTasks.MessageProcessorServiceName], new ServiceDefinition
                    {
                        dir = DeployDirSettings.processor,
                        dist = GetZip(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.processor, VersionNumberFromArchiveFileName),
                        exe = Path.Combine(settings[SettingKeysUsedByTasks.DistDirectory], DeployDirSettings.processor, MessageProcessorExeName),
                    }
                }
            };

            foreach (var serviceDefinition in services.Values)
            {
                Console.WriteLine($"Deploying service {serviceDefinition.dist}");
                var servicePath = Path.Combine(website_base, serviceDefinition.dir);
                Console.WriteLine($"servicePath: {servicePath}");
                Console.WriteLine($"dist directory: {dist_directory}");
                Console.WriteLine($"dist archive: {serviceDefinition.dist}");
                var distPath = Path.Combine(dist_directory, serviceDefinition.dist);
                DeployTools.DeployApp(servicePath, distPath, environment);
            }
        }

        protected override string TextBefore { get; }
    }
}