using System.Collections.Generic;
using System.IO;

using RunTimeCodeGenerator.ClassGeneration;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.CodeGeneration
{
	public class ClassAttributesBuilder
	{
		private readonly XpertdocCodeTagReader _tagReader;

		public ClassAttributesBuilder(XpertdocCodeTagReader tagReader)
		{
			_tagReader = tagReader;
		}

		public ClassAttributes BuildFromDocxFile(string docsTemplate, string classNamespace)
		{
			var classAttributes = new ClassAttributes(GetClassName(docsTemplate))
				{
					UsingNamespaces = _tagReader.GetUsingNamespaces(docsTemplate),
					Namespace = classNamespace
				};

			classAttributes.UsingNamespaces.Add("System");

			var method = new Method
				{
					AccessLevel = AccessLevel.Public,
					Name = "Execute",
					ReturnType = "List<List< string>>"
				};

			var codeTags = _tagReader.ReadCodeTags(docsTemplate, new List<string>());
			var guidsInOrder = _tagReader.ReadDocumentGuids(docsTemplate);

			method.Body.Add("List<List<string>> resultLines = new List<List<string>>();");
			method.Body.Add("List<string> result = new List<string>();");
			method.Body.Add("try{");
			method.Body.AddRange(_tagReader.GetMethodDeclarations(docsTemplate));

			var lastIf = "";
			foreach (var guid in guidsInOrder)
			{
				var codeInOrder = codeTags[guid];
				if (!codeInOrder.EndsWith("}") && !codeInOrder.EndsWith("{"))
				{
					codeInOrder = "result.Add(ConvertToString(" + codeInOrder + "));";
					method.Body.Add(codeInOrder);
				}
				else
				{
					method.Body.Add(codeInOrder);
					if (!codeInOrder.StartsWith("foreach") && codeInOrder != "}")
					{
						if (codeInOrder.StartsWith("if") || codeInOrder.StartsWith("} else if"))
						{
							lastIf = codeInOrder;
						}
						else if (codeInOrder.StartsWith("} else {"))
						{
							codeInOrder = codeInOrder.Trim('}', '{', ' ') + " // not " + lastIf;
						}
						method.Body.Add("result.Add(\"" + codeInOrder.Trim('}', '{', ' ').Replace("\"", @"\""") + "\");");
					}
				}
			}

			method.Body.Insert(method.Body.LastIndex(), "resultLines.Add(result);");
			method.Body.Insert(method.Body.LastIndex(), "result = new List<string>();");

			method.Body.Add("}catch(Exception e){");
			method.Body.Add("result.Add(e.Message);");
			method.Body.Add("result.Add(e.StackTrace);");
			method.Body.Add("resultLines.Add(result);");
			method.Body.Add("throw;");
			method.Body.Add("}");
			method.Body.Add("return resultLines;");
			classAttributes.AddMethod(method);

			var toStringMethod = new Method
				{
					AccessLevel = AccessLevel.Private,
					Name = "ConvertToString",
					ReturnType = "string",
					Parameters = new List<Parameter>
						{
							new Parameter("object", "input")
						}
				};
			toStringMethod.Body.Add("return input is null ? \"\" : input.ToString();");
			classAttributes.AddMethod(toStringMethod);

			return classAttributes;
		}

		private static string GetClassName(string classFileName)
		{
//// ReSharper disable PossibleNullReferenceException
			return Path.GetFileNameWithoutExtension(classFileName).Replace(".", "_");
//// ReSharper restore PossibleNullReferenceException
		}
	}
}