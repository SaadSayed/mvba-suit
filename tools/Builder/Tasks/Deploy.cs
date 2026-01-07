namespace Builder.Tasks
{
    internal class Deploy : TaskHandler
    {
        public const string Name = ":deploy";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[]
        {
            CheckVersionNumber.Name,
            StopWebServer.Name, 
            DeployMessageProcessor.Name, 
            DeployWebApp.Name, 
            UpdateSqlServerAndRavenDb.Name, 
            InstallMessageProcessor.Name, 
            StartMessageProcessor.Name,
            StartWebServer.Name
        };

        protected override void Handle()
        {
        }

        protected override string TextBefore => $"All files will be deployed to {settings[SettingKeysUsedByTasks.Website]}";
    }
}