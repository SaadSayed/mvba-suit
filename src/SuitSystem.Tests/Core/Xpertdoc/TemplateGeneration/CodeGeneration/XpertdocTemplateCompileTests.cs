using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using RunTimeCodeGenerator.AssemblyGeneration;
using RunTimeCodeGenerator.ClassGeneration;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Tests.Core.Common.Xpertdoc;
using SuitSystem.Tests.Core.Common.Xpertdoc.CodeGeneration;

using PathUtility = SuitSystem.Tests.Core.Common.PathUtility;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.CodeGeneration
{
	[UsedImplicitly]
	public class XpertdocTemplateCompileTests
	{
		[TestFixture]
		[Ignore("manual")]
		public class When_asked_to_compile_an_Xpertdoc_Template
		{
			private AssemblyAttributes _assemblyAttributes;
			private string _templatesDir;

			[OneTimeSetUp]
			public void BeforeFirstTest()
			{
				_assemblyAttributes = new AssemblyAttributes(TestSettings.XpertdocTemplateAssembly);
				_templatesDir = PathUtility.FindDirectory("Templates");

				var includeDirectory = Path.Combine(_templatesDir, "include");

				var wordDocumentGeneratorAssemblyPath = Path.Combine(includeDirectory, $"{typeof(GenerateWordDocument).Assembly.GetName().Name}.dll");
				_assemblyAttributes.References.Add(wordDocumentGeneratorAssemblyPath);

				var petitionTemplateDataAssemblyPath = Path.Combine(includeDirectory, $"{typeof(NewCaseTemplateData).Assembly.GetName().Name}.dll");
				_assemblyAttributes.References.Add(petitionTemplateDataAssemblyPath);

				var mvbaCoreAssemblyPath = Path.Combine(includeDirectory, $"{typeof(NamedConstant<SecretaryOfStateType>).Assembly.GetName().Name}.dll");
				_assemblyAttributes.References.Add(mvbaCoreAssemblyPath);

				var buildDirPath = GetBuildDirPath();

				var thisAssemblyPath = Path.Combine(Path.Combine(PathUtility.FindDirectory("SuitSystem.Tests"), buildDirPath), $"{GetType().Assembly.GetName().Name}.dll");
				_assemblyAttributes.References.Add(thisAssemblyPath);
			}

			[TearDown]
			public void AfterEachTest()
			{
				var files = new DirectoryInfo(Directory.GetCurrentDirectory()).GetFiles("*.cs");
				foreach (var file in files)
				{
					File.Delete(file.FullName);
				}
				File.Delete(TestSettings.XpertdocTemplateAssembly + ".dll");
			}

			[SetUp]
			public void BeforeEachTest()
			{
				if (Directory.Exists(TestSettings.AssemblyGenerationLogDirectory))
				{
					Directory.Delete(TestSettings.AssemblyGenerationLogDirectory, true);
				}
			}

			[Test][Retry(2)]
			[Ignore("manual")]

			public void Should_extract_code_from_CauseList_template_and_create_a_class_file()
			{
				const string templateName = "CauseListTemplate.docx";
				ExtractCodeFromTemplateAndCreateAClassFile(templateName);
			}

			[Test][Retry(2)]
			[Ignore("manual")]
			public void Should_extract_code_from_DefendantServiceDescriptionSubTemplate_and_create_a_class_file()
			{
				const string templateName = "DefendantServiceDescriptionSubTemplate.docx";
				ExtractCodeFromTemplateAndCreateAClassFile(templateName);
			}

			[Test][Retry(2)]
			[Explicit]
			public void Test_generated_template_class_file_against_captured_data()
			{
				// 1) capture the output of the conversion in the Template Generator to a JSON file
				//    e.g. in PleaOfInterventionTemplateGenerator use 
				//	     pleaOfInterventionTemplate.templateData.SerializeToJsonFile(@"D:\projects\Enterprise\WorkingCopy\src\Mvba.Enterprise.Xpertdoc.Tests\CodeGeneration\TestData\PleaOfInterventionTemplateData.json");
				//    and use the user interface to cause a Plea of Intervention to be generated. Save it before
				//    calling generate so that even if the template throws an exception the data file will be generated.

				// 2) verify that TemplateTestData.Populate... method for your template is configured to read that file

				// 3) run the appropriate Should_extract ... method in this class for the template you're testing

				// 4) include the generated CS file for that template from the bin/debug directory of this project

				// 5) create a new instance of the template the code and call its Execute() method
				//    e.g. 

//				new DefendantServiceDescriptionSubTemplate().Execute();

				// 6) when you are done DELETE the generated CS file from the project so you
				//    don't accidentally check it in
			}

			// private static void DisplayOutputOnConsole(IEnumerable<List<string>> result)
			// {
			// 	var loopCount = 1;
			// 	foreach (var loopItem in result)
			// 	{
			// 		Console.WriteLine(" -- Looping through results " + loopCount++);
			// 		foreach (var outputLine in loopItem)
			// 		{
			// 			Console.WriteLine("   " + (outputLine.StartsWith("if") || outputLine.StartsWith("else") ? "" : "   ") + outputLine);
			// 		}
			// 	}
			// }

			private void ExtractCodeFromTemplateAndCreateAClassFile(string templateName)
			{
				try
				{
					var xpertdocTemplateAssembly = TestSettings.XpertdocTemplateAssembly;
// ReSharper disable once AssignNullToNotNullAttribute
					var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), $"{templateName}.{xpertdocTemplateAssembly}");

					_assemblyAttributes.Name =  fullPath;
				}
				catch (Exception exception)
				{
					Console.WriteLine(exception);
					throw;
				}
				var codeGenerator = new XpertdocTemplateCodeGenerator();
				var classAttributesBuilder = new ClassAttributesBuilder(new XpertdocCodeTagReader());

				var classAttributesList = new List<ClassAttributes>();

				foreach (var docsTemplate in Directory.GetFiles(_templatesDir, templateName)
// ReSharper disable once PossibleNullReferenceException
				                                      .Where(x => !Path.GetFileName(x).StartsWith("~")))
				{
					var buildFromDocxFile = classAttributesBuilder.BuildFromDocxFile(docsTemplate, GetType().Namespace);
					buildFromDocxFile.UsingNamespaces.Add(typeof(TemplateTestData).Namespace);
					classAttributesList.Add(buildFromDocxFile);
				}

// ReSharper disable once UnusedVariable
				foreach (var result in codeGenerator.GetResults(classAttributesList, _assemblyAttributes).Where(x => !(x is null)))
				{
					// Uncomment it to display output on console
					//DisplayOutputOnConsole(result);
				}
			}

            private static string GetBuildDirPath()
			{
#if DEBUG
				return @"bin\debug";
#else
				return @"bin\release";
#endif
			}
		}
	}
}