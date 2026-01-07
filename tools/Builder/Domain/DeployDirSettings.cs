namespace Builder.Domain
{
    internal class DeployDirSettings
    {
        public const string web = "SuitSystem.Web";
        public const string processor = "SuitSystem.MessageProcessor";
        public const string tests = "SuitSystem.Tests";
        public const string tools = "SuitSystem.DeployTools";
        public const string database_rebuild = "SuitSystem.Utilities.DatabaseRebuild";
        public const string database_update = "SuitSystem.Utilities.DatabaseUpdate";
    }
}