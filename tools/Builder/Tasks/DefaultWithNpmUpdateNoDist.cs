using System;

namespace Builder.Tasks
{
    internal class DefaultWithNpmUpdateNoDist : TaskHandler
    {
        public const string Name = ":default_with_npm_update_no_dist";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { DisplayYamlSettings.Name, CompileSuitSolution.Name, IntegrationTests.Name, RunReactPrep.Name, UpdateNpm.Name, CompileReactAndUpdateIndex.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}