using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class UnitTests : TaskHandler
    {
        public const string Name = ":unit_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName+" failed");
                Environment.Exit(22);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = Path.GetFileName(GetTestAssemblyPath(TestsPath.tests,  Tests.tests));
            var success = new RunProcessAndStreamOutput("cmd", Settings.NUnit + " -afta=AfterEachFailedTestAttribute -btfa=OneTimeSetUpAttribute -atfa=OneTimeTearDownAttribute " + testAssemblyPath, TestsPath.tests).RunAndGetSuccess();
            return success;
        }
    }
}