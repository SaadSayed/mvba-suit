using System;
using System.IO;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class UIEFilingTests : TaskHandler
    {
        public const string Name = ":ui_efiling_tests";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var success = RunNUnitGetSuccess();
            if (!success)
            {
                Console.Error.WriteLine(TaskName+" failed");
                Environment.Exit(19);
            }
        }

        protected override string TextBefore { get; }

        private bool RunNUnitGetSuccess()
        {
            var testAssemblyPath = GetTestAssemblyPath(Path.Combine(settings[SettingKeysUsedByTasks.Website], DeployDirSettings.tests),  Tests.web_ui_efiling);
            var success = new RunProcessAndStreamOutput(Settings.NUnit, testAssemblyPath).RunAndGetSuccess();

            TryKillProcessByName("chromedriver.exe");
            return success;
        }
    }
}