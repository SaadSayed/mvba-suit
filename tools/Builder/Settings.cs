using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Builder.Tasks;

namespace Builder
{
    internal class Settings
    {
        public string Environment = "developer";
        public string CompileMode = "Debug";
        public string TaskName = DefaultNoDist.Name;

        public const string NUnit = @"tools\NUnit\nunit3-console.exe";
        public const string NUnitDoubleCheck = @"tools\NUnitDoubleCheck\Scooter.Console.exe";
        public const string CLR_TOOLS_VERSION = "v4.8";
        public const string COMPANY_NAME = "MVBA, P.C.";
        public readonly string COPYRIGHT = COMPANY_NAME + " (c) 2011-" + DateTime.Now.Year;
        public const string SETTINGS_DIR = "settings";
        public StringDictionary Yaml;

        public readonly Dictionary<string,IBuildTask> Tasks;
        public readonly List<string> TasksExecuted = new List<string>();

        public Settings(Dictionary<string, IBuildTask> tasks)
        {
            Tasks = tasks;
        }

        public bool Quiet { get; set; }
        public int? WaitInactive { get; set; }
    }
}