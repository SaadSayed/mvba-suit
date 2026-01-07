using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace Builder.Tasks
{
    internal class WaitForMessagesToProcess : TaskHandler
    {
        public const string Name = ":wait_for_messages_to_process";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            var database_build_type = settings[SettingKeysUsedByTasks.DatabaseBuildType];

            Console.WriteLine($"Database build type: {database_build_type}");
            if (database_build_type == "rebuild")
            {
                Console.WriteLine("No need to wait for messages.");
                return;
            }

            var messages_dir = settings[SettingKeysUsedByTasks.SuitSystemMessages];
            Console.WriteLine($"Message directory: {messages_dir}");
            if (!Directory.Exists(messages_dir))
            {
                Console.Error.WriteLine($"Message directory {messages_dir} does not exist.");
                return;
            }

            if (!Directory.GetFiles(messages_dir, "*.request").Any())
            {
                Console.WriteLine("There are no messages waiting to be processed.");
                return;
            }

            Console.WriteLine("Waiting for all the messages to be processed before stopping the service");
            while (Directory.GetFiles(messages_dir, "*.request").Any())
            {
                new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(2));
                Console.WriteLine(Directory.GetFiles(messages_dir, "*.request").Length);
            }
        }

        protected override string TextBefore { get; }
    }
}