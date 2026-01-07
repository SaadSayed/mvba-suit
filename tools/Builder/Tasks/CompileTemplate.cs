using System;
using System.IO;
using System.Linq;
using Builder.Domain;

namespace Builder.Tasks
{
    internal class CompileTemplate : TaskHandler
    {
        const string xpertdocLicenseInfo = "\"Production\" \"MVBA LAW\" \"SS61C-31N36-6H1J6-8WA56-DNR61\"";
        public const string Name = ":compiletemplate";

        protected override string TextAfter { get; }
        public override string TaskName => Name;

        public override string[] Prerequisites => new[] { CompileSuitSolution.Name };

        protected override void Handle()
        {
            const string template_directory = "src/Templates";

            var output_directory = Path.Combine(template_directory, "Assemblies");
            CompileXpertdocTemplate(template_directory, output_directory);
        }

        private static void CompileXpertdocTemplate(string template_directory, string output_directory)
        {
            var templates = Directory.GetFiles(template_directory, "*.docx").Where(x => !x.StartsWith("~")).ToList();
            var xdcmd = @"C:\Program Files\Xpertdoc Technologies Inc\Xpertdoc Designer\xdcmd.exe";
            if (!File.Exists(xdcmd))
            {
                xdcmd = @"C:\Program Files (x86)\Xpertdoc Technologies Inc\Xpertdoc Designer\xdcmd.exe";
            }

            foreach (var template in templates)
            {
                if (Compile(output_directory, xdcmd, template))
                {
                    continue;
                }
                Console.Error.WriteLine("Failed to compile template: "+template);
                Environment.Exit(9);
            }
        }

        private static bool Compile(string output_directory, string xdcmd, string template)
        {
            var success = new RunProcessAndStreamOutput(xdcmd, $"/Action Compile /TemplateFile \"{template}\" /OutputPath \"{output_directory}\" /LicenseInfo {xpertdocLicenseInfo}").RunAndGetSuccess();
            return success;
        }

        protected override string TextBefore { get; }
    }
}