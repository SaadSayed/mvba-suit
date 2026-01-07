using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.CodeGeneration
{
	[UsedImplicitly]
	public class XpertdocStructureGenerator
	{
        [TestFixture]
        [Explicit]
        public class When_asked_to_create_a_list_of_distinct_statements_from_all_the_Xpertdoc_templates
		{
			private string _sampleCodeSnippetsFile;
			private string _templatesDir;

			[OneTimeSetUp]
			public void BeforeFirstTest()
			{
				_templatesDir = PathUtility.FindDirectory("Templates");
				_sampleCodeSnippetsFile = Path.Combine(_templatesDir, "SampleCodeSnippets.txt");
			}

			[SetUp]
			public void BeforeEachTest()
			{
				File.Delete(_sampleCodeSnippetsFile);
			}

			[Test][Retry(2)]
			public void Should_generate_tags_ordered_by_the_statement_type()
			{
				var fileStream = new FileStream(_sampleCodeSnippetsFile, FileMode.OpenOrCreate, FileAccess.Write);
				using (var writer = new StreamWriter(fileStream))
				{
					IEnumerable<string> codeTags = new List<string>();
					writer.WriteLine("Following templates were used to generate this document:");
					foreach (var docsTemplate in Directory.GetFiles(_templatesDir, "*.docx")
//// ReSharper disable PossibleNullReferenceException
						         .Where(x => !Path.GetFileName(x).StartsWith("~")))
//// ReSharper restore PossibleNullReferenceException
					{
						writer.WriteLine(Path.GetFileNameWithoutExtension(docsTemplate));
						codeTags = new XpertdocCodeTagReader().ReadCodeTags(docsTemplate,
							new List<string>
							{
								"{",
								"}",
								"}else{",
								"} else {"
							}).Values.Distinct();
					}

					var allCodeTags = codeTags.ToList();

					writer.Write(allCodeTags, "if statement:", x => x.StartsWith("if"));
					writer.Write(allCodeTags, "foreach statement:", x => x.StartsWith("foreach"));
					writer.Write(allCodeTags, "Change Grammar of words:", x => x.StartsWith("\""));
					writer.Write(allCodeTags, "Expressions", x => !x.StartsWith("if") && !x.StartsWith("foreach") && !x.StartsWith("\""));
				}
			}
		}
	}

	public static class StreamWriterExtensions
	{
		public static void Write(this StreamWriter writer, IEnumerable<string> tags, string label,
		                         Func<string, bool> condition)
		{
			writer.WriteLine();
			writer.WriteLine(label);
			foreach (var item in tags.Where(condition).OrderBy(x => x))
			{
				writer.WriteLine(item);
			}
		}
	}
}