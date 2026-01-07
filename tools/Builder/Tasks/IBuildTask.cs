namespace Builder.Tasks
{
    internal interface IBuildTask
    {
        string TaskName { get; }
        string[] Prerequisites { get; }

        void Run(Settings settings);

    }
}