using System;

namespace Builder.Tasks
{
    internal class Dist : TaskHandler
    {
        public const string Name = ":dist";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { Copy.Name, CustomConfig.Name, Zip.Name };

        protected override void Handle()
        {
            Console.WriteLine($"Build Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}