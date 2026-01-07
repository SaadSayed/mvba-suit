using System;

namespace Builder.Tasks
{
    internal class DefaultWithNpmUpdate : TaskHandler
    {
        public const string Name = ":default_with_npm_update";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { DisplayYamlSettings.Name, CompileSuitSolution.Name, IntegrationTests.Name, RunReactPrep.Name, UpdateNpm.Name, CompileReactAndUpdateIndex.Name, Dist.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}