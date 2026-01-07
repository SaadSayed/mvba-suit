namespace Builder.Tasks
{
    internal class CompileReactAndUpdateIndex : TaskHandler
    {
        public const string Name = ":compile_react_and_update_index";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { CompileReact.Name, RebuildReactIndexFile.Name };

        protected override void Handle()
        {
        }

        protected override string TextBefore { get; }
    }
}