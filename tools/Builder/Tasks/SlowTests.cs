using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class SlowTests : TaskHandler
    {
        public const string Name = ":slow_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] {CompileSuitSolution.Name };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName + " failed");
                Environment.Exit(20);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = Path.GetFileName(GetTestAssemblyPath(TestsPath.ui_other, Tests.ui_other));
            var success = new RunProcessAndStreamOutput(Settings.NUnitDoubleCheck, "-afta=AfterEachFailedTestAttribute -btfa=OneTimeSetUpAttribute -atfa=OneTimeTearDownAttribute " + testAssemblyPath, TestsPath.ui_other).RunAndGetSuccess();
            return success;
        }
    }
}