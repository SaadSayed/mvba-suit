using System;
using System.IO;

namespace Builder.Tasks
{
    internal class CreateViewsDir : TaskHandler
    {
        public const string Name = ":create_views_dir";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            Console.WriteLine("\nCreating src/SuitSystem.Web/Views/UI directory\n");

            Directory.CreateDirectory("./src/SuitSystem.Web/Views");
            Directory.CreateDirectory("./src/SuitSystem.Web/Views/UI");
        }

        protected override string TextBefore { get; }
    }
}