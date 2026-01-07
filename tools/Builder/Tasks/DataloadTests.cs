using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class DataloadTests : TaskHandler
    {
        public const string Name = ":dataload_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { CompileSuitSolution.Name };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName+" failed");
                Environment.Exit(10);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = GetTestAssemblyPath(TestsPath.dataload_tests,  Tests.dataload_tests);
            var success = new RunProcessAndStreamOutput(Settings.NUnitDoubleCheck, "-afta=AfterEachFailedTestAttribute -btfa=OneTimeSetUpAttribute -atfa=OneTimeTearDownAttribute " + testAssemblyPath).RunAndGetSuccess();
            return success;
        }
    }
}