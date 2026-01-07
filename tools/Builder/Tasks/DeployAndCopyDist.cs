using System;

namespace Builder.Tasks
{
    internal class DeployAndCopyDist : TaskHandler
    {
        public const string Name = ":deploy_and_copydist";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { CopyDist.Name, Deploy.Name};

        protected override void Handle()
        {
            Console.WriteLine($"Succeeded - time elapsed: {(DateTime.Now - Beginning).TotalSeconds} seconds");
        }

        protected override string TextBefore { get; }
    }
}