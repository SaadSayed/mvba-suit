using Builder.Domain;

namespace Builder.Tasks
{
    internal class StopMessageProcessor : TaskHandler
    {
        public const string Name = ":stop_message_processor";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { WaitForMessagesToProcess.Name };

        protected override void Handle()
        {
            DeployTools.StopService(settings[SettingKeysUsedByTasks.MessageProcessorServiceName]);
        }

        protected override string TextBefore { get; }
    }
}