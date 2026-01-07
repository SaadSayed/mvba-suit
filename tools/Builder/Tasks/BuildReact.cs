using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class BuildReact : TaskHandler
    {
        public const string Name = ":build_react";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { UpdateNpm.Name };

        protected override void Handle()
        {
            var success = RunNpmTestAndGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine("npm run build failed");
                Environment.Exit(8);
            }
        }

        protected override string TextBefore { get; }

        private static bool RunNpmTestAndGetSuccess()
        {
            var npmPath = FindNpmPath();
            var success = new RunProcessAndStreamOutput(npmPath, " run build", "./src/SuitSystem.UI").RunAndGetSuccess();
            return success;
        }
    }
}