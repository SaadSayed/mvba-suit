using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

using RunTimeCodeGenerator.AssemblyGeneration;
using RunTimeCodeGenerator.ClassGeneration;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.CodeGeneration
{
	[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
	public class XpertdocTemplateCodeGenerator
	{
		public Assembly CreateAssembly(string[] classNames, AssemblyAttributes assemblyAttributes)
		{
			var generator = new AssemblyGenerator();
			var compiled = generator.Compile(classNames, assemblyAttributes);
			if (File.Exists(TestSettings.AssemblyGenerationLogFile))
			{
				var logContents = File.ReadAllText(TestSettings.AssemblyGenerationLogFile);
				if (logContents.Trim().Length > 0)
				{
					Assert.Fail("failed to compile " + classNames.First() + ": " + logContents);
				}
			}
			else if (!compiled)
			{
				Assert.Fail("failed to compile " + classNames.First());
			}
			return Assembly.LoadFrom(assemblyAttributes.FullName);
		}

		public void CreateClassFiles(List<ClassAttributes> classAttributesList)
		{
			IClassGenerator classGenerator = new ClassFileGenerator();
			classAttributesList.ForEach(classGenerator.Create);
		}

		public IEnumerable<List<List<string>>> GetResults(List<ClassAttributes> classAttributesList, AssemblyAttributes assemblyAttributes)
		{
			CreateClassFiles(classAttributesList);
			var assembly = CreateAssembly(classAttributesList.Select(x => x.FullName).ToArray(), assemblyAttributes);
			foreach (var classAttributes in classAttributesList)
			{
				var instance = assembly.CreateInstance($"{classAttributes.Namespace}.{classAttributes.Name}");
//				Console.WriteLine("Executing " + classAttributes.Name);
				// ReSharper disable once PossibleNullReferenceException
				var type = instance.GetType();
				var method = type.GetMethod(classAttributes.Methods[0].Name);
				// ReSharper disable once PossibleNullReferenceException
				yield return method.Invoke(instance, null) as List<List<string>>;
			}
		}
	}
}