using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class UpdateNpm : TaskHandler
    {
        public const string Name = ":update_npm";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNpmInstallAndGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine("npm install failed");
                Environment.Exit(23);
            }
        }

        protected override string TextBefore { get; }

        private static bool RunNpmInstallAndGetSuccess()
        {
            var npmPath = FindNpmPath();
            var success = new RunProcessAndStreamOutput(npmPath, " install", "./src/SuitSystem.UI").RunAndGetSuccess();
            return success;
        }
    }
}