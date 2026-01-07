using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class TestReact : TaskHandler
    {
        public const string Name = ":test_react";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNpmTestAndGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine("npm run test failed");
                Environment.Exit(18);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNpmTestAndGetSuccess()
        {
            var npmPath = FindNpmPath();
            TextWriter originalStdErr = null;
            if (Quiet)
            {
                originalStdErr = Console.Out;
                Console.SetError(new StreamWriter(new CustomStream(originalStdErr)));
            }
            var success = new RunProcessAndStreamOutput(npmPath, " run test", "./src/SuitSystem.UI").RunAndGetSuccess();
            if (Quiet)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                Console.SetError(originalStdErr);
            }
            return success;
        }
    }
}