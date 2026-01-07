using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.CodeGeneration
{
	public class XpertdocCodeTagReader
	{
		private static string ConvertMultipleLinesToOne(string code)
		{
			var result = new StringBuilder();
			var lines = code.Trim().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (var line in lines)
			{
				if (line.Trim().StartsWith("//"))
				{
					continue;
				}
				result.Append(line);
			}
			return result.ToString();
		}

		private static string GetDocxPart(string docxFile, string pathToFileInDocx)
		{
			using (var package = Package.Open(docxFile))
			{
				var uri = new Uri(pathToFileInDocx, UriKind.Relative);
				Assert.That(package.PartExists(uri), Is.True, "File " + docxFile + " does not contain " + uri);
				var part = package.GetPart(uri);
				Assert.That(part, Is.Not.Null);

				using (var reader = new StreamReader(part.GetStream()))
				{
					var contents = reader.ReadToEnd();
					Assert.That(contents, Is.Not.Empty);
					return contents;
				}
			}
		}

		public List<string> GetMethodDeclarations(string docxPath)
		{
			var methodDeclarations = new List<string>();
			var xmlText = GetXpertdocFile(docxPath, "http://schemas.processacademy.ca/officeDocument/relationships/xdc");

			var initialization = TryGetSubstring(TryGetSubstring(xmlText, "<Tests>", "</Tests>"), "<Initialization>", "</Initialization>");
			// if there is any initialization, add them to the class file
			if (!(initialization is null))
			{
				var initLines = initialization.Replace("&lt;", "<").Replace("&gt;", ">").Split(new[] { ';' },
				                                                                               StringSplitOptions.
				                                                                               	RemoveEmptyEntries);
				foreach (var line in initLines)
				{
					var codeLine = $"{line.Trim().Substring(0, line.IndexOf("=", StringComparison.CurrentCulture) + 1)} TemplateTestData.Populate{Path.GetFileNameWithoutExtension(docxPath)}Data()";
					var format = $"{codeLine};";
					methodDeclarations.Add(format);
				}
			}

			var variable = TryGetSubstring(xmlText, "<Object>", "</Object>");
//// ReSharper disable PossibleNullReferenceException
			var type = TryGetSubstring(variable, "<Type>", "</Type>").Replace("&lt;", "<").Replace("&gt;", ">");
//// ReSharper restore PossibleNullReferenceException
			var variableName = TryGetSubstring(variable, "<Variable>", "</Variable>");
			var value = TryGetSubstring(TryGetSubstring(variable, "<TestValue test=\"", "/TestValue"), ">", "<") 
				?? TryGetSubstring(variable, "<DefaultValue>", "</DefaultValue>");

			methodDeclarations.Add($"{type} {variableName} = {value};");
			return methodDeclarations;
		}

		public List<string> GetUsingNamespaces(string docxPath)
		{
			var usingNamespaces = new List<string>();
			var xmlText = GetXpertdocFile(docxPath, "http://schemas.processacademy.ca/officeDocument/relationships/xdc");

//// ReSharper disable PossibleNullReferenceException
			var imports = TryGetSubstring(xmlText, "<Imports>", "</Imports>").Split(new[] { "/Import>" },
//// ReSharper restore PossibleNullReferenceException
			                                                                  StringSplitOptions.RemoveEmptyEntries);
			foreach (var import in imports)
			{
				var usingStatement = TryGetSubstring(import, "<Import>", "<");
				usingNamespaces.Add(usingStatement);
			}
			return usingNamespaces;
		}

		private static string GetXpertdocFile(string docxFile, string searchKey)
		{
			const string template = "/customXml/item{0}.xml";
			foreach (var id in Enumerable.Range(1, 50))
			{
				var pathToFileInDocx = string.Format(template, id);

				var contents = GetDocxPart(docxFile, pathToFileInDocx);
				if (contents.Contains(searchKey))
				{
					return contents;
				}
			}
			throw new FileNotFoundException("Failed to find a file in " + docxFile + " containing: " + searchKey);
		}

		public Dictionary<string, string> ReadCodeTags(string docxPath, ICollection<string> ignoreList)
		{
			var codeTags = new Dictionary<string, string>();

			var xmlText = GetXpertdocFile(docxPath, "http://schemas.xpertdoc.com/officeDocument/relationships/tags");

			var tagData = xmlText.Split(new[] { "</Tag>" }, StringSplitOptions.RemoveEmptyEntries);
			foreach (var tag in tagData)
			{
				var guid = TryGetSubstring(tag, " Id=\"", "\">");
				if (guid is null)
				{
					continue;
				}
				var code = TryGetSubstring(tag, "<Code>", "</Code>");
				if (code is null)
				{
					continue;
				}

				code = ConvertMultipleLinesToOne(code)
					.Replace("if (", "if(")
					.Replace(") {", "){")
					.Replace("&amp;", "&")
					.Replace("&gt;", ">")
					.Replace("&amp;", "&");

				if (!ignoreList.Contains(code))
				{
					codeTags.Add(guid, code);
				}
			}

			return codeTags;
		}

		public List<string> ReadDocumentGuids(string docxPath)
		{
			var guidsInOrder = new List<string>();
			var xmlText = GetDocxPart(docxPath, "/word/document.xml");

			var tagData = xmlText.Split(new[] { "<w:sdt>" }, StringSplitOptions.RemoveEmptyEntries);
			foreach (var tag in tagData)
			{
				var guid = TryGetSubstring(tag, @"<w:tag w:val=""", @"""");
				if (guid is null)
				{
					continue;
				}
				guidsInOrder.Add(guid);
			}
			return guidsInOrder;
		}

		[CanBeNull]
		private static string TryGetSubstring([CanBeNull] string input, string startText, string endText)
		{
			if (input is null)
			{
				return null;
			}
			var start = input.IndexOf(startText, StringComparison.CurrentCulture);
			if (start == -1)
			{
				return null;
			}
			start = start + startText.Length;
			var end = input.IndexOf(endText, start, StringComparison.CurrentCulture);
			if (end == -1)
			{
				return null;
			}
			return input.Substring(start, end - start);
		}
	}
}