using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class InstallMessageProcessor : TaskHandler
    {
        public const string Name = ":install_message_processor";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var exePath = Path.Combine(settings[SettingKeysUsedByTasks.Website], "SuitSystem.MessageProcessor", DeployMessageProcessor.MessageProcessorExeName);
            Console.WriteLine($"installing {exePath}");

            // run message processor with 'install' flag
            var workingDirectory = Path.Combine(settings[SettingKeysUsedByTasks.Website], "SuitSystem.MessageProcessor");
            new RunProcessAndStreamOutput(exePath, "install", workingDirectory).RunAndGetSuccess();
        }

        protected override string TextBefore { get; }
    }
}