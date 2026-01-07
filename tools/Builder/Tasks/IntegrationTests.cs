using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class IntegrationTests : TaskHandler
    {
        public const string Name = ":integration_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName+" failed");
                Environment.Exit(11);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = GetTestAssemblyPath(TestsPath.tests,  Tests.tests);
            var webTestAssemblyPath = GetTestAssemblyPath(TestsPath.web,  Tests.web_tests);
                var success = new RunProcessAndStreamOutput(Settings.NUnit, " " + testAssemblyPath + " " + webTestAssemblyPath).RunAndGetSuccess();
                return success;
            }
    }
}