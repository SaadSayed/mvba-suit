using System;

namespace Builder.Tasks
{
    internal class UiTestsDist : TaskHandler
    {
        public const string Name = ":uitests_dist";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] {UITests.Name, CopyDist.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}