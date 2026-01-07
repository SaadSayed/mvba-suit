using System.IO;

namespace Builder.Tasks
{
    internal class CopyXpertdocDllToTemplateIncludeFolder : TaskHandler
    {
        public const string Name = ":include_xpertdoc";
        protected override string TextAfter { get; }
        public override string TaskName => Name;
        public override string[] Prerequisites => new string[] { };

        protected override void Handle()
        {
            File.Copy("./lib/XDDNDK2/XDDNDK2.dll", "src/Templates/Include/XDDNDK2.dll", true);
            File.Copy("./lib/MvbaCore/MvbaCore.dll", "src/Templates/Include/MvbaCore.dll", true);
        }

        protected override string TextBefore => "Copying XDDNDK2.dll to Templates folder ...";
    }
}