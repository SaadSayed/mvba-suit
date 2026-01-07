using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Builder.Tasks
{
    internal class WaitForUserActivityToStop : TaskHandler
    {
        public const string Name = ":wait_for_user_activity_to_stop";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var logsDir = settings[SettingKeysUsedByTasks.SuitSystemLogs];
            Console.WriteLine($"Log directory: {logsDir}");
            if (!Directory.Exists(logsDir))
            {
                Console.Error.WriteLine($"Logs directory {logsDir} does not exist.");
                return;
            }

            var minGap = WaitInactive;

            Console.WriteLine($"Waiting for users to be inactive for at least {minGap} minute{(minGap == 1 ? "" : "s")}.");

            // ReSharper disable once PossibleInvalidOperationException
            var logFiles = GetRecentLogFiles(logsDir, minGap.Value);

            do
            {
                if (!logFiles.Any())
                {
                    Console.WriteLine("There is no user activity in the last "+minGap+$" minute{(minGap == 1 ? "" : "s")}.");
                    return;
                }
                Console.WriteLine($"{logFiles.Count} user {(logFiles.Count == 1 ? "activity" : "activities")} recorded in the last {minGap} minute{(minGap == 1 ? "" : "s")}.");
                new ManualResetEvent(false).WaitOne(TimeSpan.FromMinutes(1));
                logFiles = GetRecentLogFiles(logsDir, minGap.Value);
            } while (logFiles.Any());
        }

        private static List<FileSystemInfo> GetRecentLogFiles(string logsDir, int minGap)
        {
            var currentTime = DateTime.Now;

            var directoryInfo = new DirectoryInfo(logsDir);
            var logFiles = directoryInfo.GetFileSystemInfos("*.log")
                .Where(x => (currentTime - x.CreationTime).TotalMinutes < minGap)
                .ToList();
            return logFiles;
        }

        protected override string TextBefore => $"Waiting for users to be inactive for at least {WaitInactive} minutes.";
    }
}