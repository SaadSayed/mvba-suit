namespace Builder.Tasks
{
    internal class CompileReact : TaskHandler
    {
        public const string Name = ":compile_react";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { BuildReact.Name, TestReact.Name, RebuildReactIndexFile.Name };

        protected override void Handle()
        {
        }

        protected override string TextBefore { get; }
    }
}