using System;

namespace Builder.Tasks
{
    internal class Quick : TaskHandler
    {
        public const string Name = ":quick";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { DisplayYamlSettings.Name, CompileSuitSolution.Name, UnitTests.Name, RunReactPrep.Name , CompileReact.Name, Dist.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}