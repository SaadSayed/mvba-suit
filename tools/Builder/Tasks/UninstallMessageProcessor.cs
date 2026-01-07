using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class UninstallMessageProcessor : TaskHandler
    {
        public const string Name = ":uninstall_message_processor";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] {  };

        protected override void Handle()
        {
            var exePath = Path.Combine(settings[SettingKeysUsedByTasks.Website], "SuitSystem.MessageProcessor", DeployMessageProcessor.MessageProcessorExeName);
            Console.WriteLine($"uninstalling {exePath}");

            // run message processor with 'uninstall' flag
            var workingDirectory = Path.Combine(settings[SettingKeysUsedByTasks.Website], "SuitSystem.MessageProcessor");
            new RunProcessAndStreamOutput(exePath, "uninstall", workingDirectory).RunAndGetSuccess();
        }

        protected override string TextBefore { get; }
    }
}