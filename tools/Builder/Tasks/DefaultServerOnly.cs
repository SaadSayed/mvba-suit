using System;

namespace Builder.Tasks
{
    internal class DefaultServerOnly : TaskHandler
    {
        public const string Name = ":default_server_only";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { DisplayYamlSettings.Name, CompileSuitSolution.Name, IntegrationTests.Name, Dist.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}