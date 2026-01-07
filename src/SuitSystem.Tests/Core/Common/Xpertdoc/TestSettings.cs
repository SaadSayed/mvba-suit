using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Tests.Core.Common.Xpertdoc
{
	public class TestSettings
	{
		public static readonly string AssemblyGenerationLogDirectory = "Logs";
		public static readonly string AssemblyGenerationLogFile = "Logs\\RunTimeCodeGenerator.log";

		public static readonly string XpertdocTemplateAssembly = $"{typeof(GenerateWordDocument).Assembly.GetName().Name}.Templates";
		public static readonly string XpertdocTemplateNamespace = $"{typeof(GenerateWordDocument).Assembly.GetName().Name}.Templates";
	}
}