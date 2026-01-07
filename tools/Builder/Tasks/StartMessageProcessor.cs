using Builder.Domain;

namespace Builder.Tasks
{
    internal class StartMessageProcessor : TaskHandler
    {
        public const string Name = ":start_message_processor";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            DeployTools.StartService(settings[SettingKeysUsedByTasks.MessageProcessorServiceName]);
        }

        protected override string TextBefore { get; }
    }
}