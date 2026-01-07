namespace Builder.Domain
{
    internal class BuildSettings
    {
        public const string web = "SuitSystemWebBuild";
        public const string processor = "SuitSystemMessageProcessorBuild";
        public const string database_rebuild = "SuitSystemDatabaseRebuild";
        public const string database_update = "SuitSystemDatabaseUpdate";
        public const string tests = "SuitSystemTestsBuild";
        public const string tools = "SuitSystemDeployTools";
        public const string deploy = "BaseDeploy";
    }
}