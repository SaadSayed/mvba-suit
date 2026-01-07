using System;

namespace Builder.Tasks
{
    internal class CompileRunDataloadTests : TaskHandler
    {
        public const string Name = ":dataloadtests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { CompileSuitSolution.Name, DataloadTests.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}