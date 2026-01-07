using Builder.Domain;

namespace Builder.Tasks
{
    internal class StopWebServer : TaskHandler
    {
        internal const string IisServiceName = "w3svc";

        public const string Name = ":stop_web_server";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            DeployTools.StopService(IisServiceName);
        }

        protected override string TextBefore { get; }
    }
}