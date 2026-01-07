using System;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class CompileSuitSolution : TaskHandler
    {
        public const string Name = ":compile";
        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[]
        {
            BuildConfigFiles.Name, 
            CheckConfigAssemblyBindingVersions.Name, 
            CreateCommonAssemblyInfo.Name, 
            CleanXpertDocInclude.Name, 
            CopyXpertdocDllToTemplateIncludeFolder.Name, 
            CreateViewsDir.Name, 
            StopWebServer.Name, 
            StartWebServer.Name
        };

        protected override void Handle()
        {
            Console.WriteLine($"\nCompiling SuitSystem in {CompileMode} mode...\n");

            CompileAndGetResult();
        }

        protected override string TextBefore { get; }

        private bool CompileAndGetResult()
        {
            var success = new RunProcessAndStreamOutput(MsBuild, $"{(Quiet ? "/verbosity:quiet" : "/verbosity:minimal")} /target:Rebuild /nologo /p:Configuration={CompileMode} ./src/SuitSystem.sln").RunAndGetSuccess();
            return success;
        }
    }
}