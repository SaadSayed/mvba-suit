using System;

namespace Builder.Tasks
{
    internal class RunUiEFilingTests : TaskHandler
    {
        public const string Name = ":uiefilingtests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { UIEFilingTests.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}