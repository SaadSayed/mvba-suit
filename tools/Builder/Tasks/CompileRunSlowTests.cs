using System;

namespace Builder.Tasks
{
    internal class CompileRunSlowTests : TaskHandler
    {
        public const string Name = ":slowtests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { CompileSuitSolution.Name, SlowTests.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}