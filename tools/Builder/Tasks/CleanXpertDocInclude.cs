using System.IO;

namespace Builder.Tasks
{
    internal class CleanXpertDocInclude : TaskHandler
    {
        public const string Name = ":clean_xpertdoc_include";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            SafeDeleteDirectory("./src/Templates/Include");
            Directory.CreateDirectory("./src/Templates/Include");
        }

        protected override string TextBefore => "Deleting files from Templates/Include folder ...";
    }
}

