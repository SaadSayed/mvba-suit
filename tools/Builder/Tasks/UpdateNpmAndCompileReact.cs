namespace Builder.Tasks
{
    internal class UpdateNpmAndCompileReact : TaskHandler
    {
        public const string Name = ":update_npm_and_compile_react";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { UpdateNpm.Name, CompileReactAndUpdateIndex.Name };

        protected override void Handle()
        {
        }

        protected override string TextBefore { get; }
    }
}