using Builder.Domain;

namespace Builder.Tasks
{
    internal class StartWebServer : TaskHandler
    {
        public const string Name = ":start_web_server";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            DeployTools.StartService(StopWebServer.IisServiceName);
        }

        protected override string TextBefore { get; }
    }
}