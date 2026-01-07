using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class SuitSystemTests : TaskHandler
    {
        public const string Name = ":suit_system_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName+" failed");
                Environment.Exit(15);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = GetTestAssemblyPath(TestsPath.tests, Tests.tests);
            var success = new RunProcessAndStreamOutput("cmd", Settings.NUnit+" /framework=\"" + Settings.CLR_TOOLS_VERSION + "\"" + testAssemblyPath, TestsPath.tests).RunAndGetSuccess();
            return success;
        }
    }
}