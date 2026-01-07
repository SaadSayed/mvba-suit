namespace Builder.Tasks
{
    internal class BuildReactIndexFile : TaskHandler
    {
        public const string Name = ":build_react_index_file";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { BuildReact.Name, RebuildReactIndexFile.Name };

        protected override void Handle()
        {
        }

        protected override string TextBefore { get; }
    }
}