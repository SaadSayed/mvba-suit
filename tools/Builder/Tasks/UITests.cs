using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class UITests : TaskHandler
    {
        public const string Name = ":ui_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName+" failed");
                Environment.Exit(21);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = GetTestAssemblyPath(Path.Combine(settings[SettingKeysUsedByTasks.Website], DeployDirSettings.tests),  Tests.web_ui);
            Console.WriteLine("Settings.NUnitDoubleCheck = "+ Settings.NUnitDoubleCheck);
            var success = new RunProcessAndStreamOutput(Settings.NUnitDoubleCheck, " -afta=AfterEachFailedTestAttribute -btfa=OneTimeSetUpAttribute -atfa=OneTimeTearDownAttribute " + testAssemblyPath).RunAndGetSuccess();
            TryKillProcessByName("chromedriver.exe");
            return success;
        }
    }
}