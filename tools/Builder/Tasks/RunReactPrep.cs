using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class RunReactPrep : TaskHandler
    {
        public const string Name = ":prep";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunAndGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine("npm run prep failed");
                Environment.Exit(14);
            }
        }

        protected override string TextBefore { get; }

        private static bool RunAndGetSuccess()
        {
            var npmPath = FindNpmPath();
            var success = new RunProcessAndStreamOutput(npmPath, " run prep").RunAndGetSuccess();
            return success;
        }
    }
}