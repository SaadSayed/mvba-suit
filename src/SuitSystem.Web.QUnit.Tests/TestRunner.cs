using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace SuitSystem.Web.QUnit.Tests
{
	public interface ITestRunner
	{
		IEnumerable<JSTest> RunTests(string jsFilePath);
	}

	public class TestRunner : ITestRunner
	{
		private const string PhantomJs = @"..\..\..\..\tools\phantomjs\phantomjs.exe";
        private const string RunQunit = @"..\..\..\..\tools\phantomjs\run-qunit.js";
		private readonly List<JSTest> _jSTests = new List<JSTest>();

		public IEnumerable<JSTest> RunTests(string baseQunitDir)
		{
			var filesBeingTested =
				new List<string>
					{
						"*.htm",
						"*.html"
					}.SelectMany(
						filter => Directory.EnumerateFiles(baseQunitDir, filter, SearchOption.AllDirectories));

			foreach (var fileBeingTested in filesBeingTested)
			{
				var location = Path.GetDirectoryName(fileBeingTested);
// ReSharper disable AssignNullToNotNullAttribute
				string jsFilePath;
				try
				{
					jsFilePath = Directory.GetFiles(location, "*.js").Single();
				}
				catch
				{
					NUnit.Framework.Assert.Fail("There are multiple .js files in " + location);
					throw;
				}
				var jsFile = Path.GetFileName(jsFilePath);
// ReSharper restore AssignNullToNotNullAttribute
				var template = File.ReadAllText(fileBeingTested);

				foreach (var module in GetModules(jsFilePath))
				{
					var lines = module.ToList();
					if (lines.Count == 0)
					{
						continue;
					}
					var name = new string(lines.First().Trim().Replace("module(\"", "").Where(x => char.IsLetterOrDigit(x) || x == ' ').ToArray()).Replace(' ', '_');
// ReSharper disable once AssignNullToNotNullAttribute
					var testPath = Path.Combine(location, name);
					try
					{
						File.WriteAllLines(testPath + ".js", lines);
						var modifiedTemplate = template.Replace("src=\"" + jsFile + "\"", "src=\"" + name + ".js\"");
						File.WriteAllText(testPath + ".htm", modifiedTemplate);
						RunTest(fileBeingTested, testPath);
					}
					finally
					{
						if (File.Exists(testPath + ".htm"))
						{
							File.Delete(testPath + ".htm");
						}
						if (File.Exists(testPath + ".js"))
						{
							File.Delete(testPath + ".js");
						}
					}
				}
			}
			return _jSTests;
		}

		private static IEnumerable<IEnumerable<string>> GetModules(string fileBeingTested)
		{
			var lines = File.ReadAllLines(fileBeingTested).Where(x => x.Length > 0 && char.IsWhiteSpace(x[0]));
			return lines.Group((current, prev) => current.TrimStart().StartsWith("module(") && prev.TrimStart().StartsWith("module(") || !current.TrimStart().StartsWith("module("));
		}

		private void RunTest(string fileBeingTested, string testPath)
		{
			var process = new Process
				              {
					              StartInfo = new ProcessStartInfo
						                          {
							                          FileName = PhantomJs,
													  
							                          RedirectStandardOutput = true,
							                          UseShellExecute = false,
							                          CreateNoWindow = true
						                          }
				              };
			process.StartInfo.Arguments = $"--web-security=no '{RunQunit}' 'file:///{testPath.Replace("\\", "/") + ".htm"}'";
			process.Start();
			var message = process.StandardOutput.ReadToEnd();

			if (message.Length > 0)
			{
				var fileName = fileBeingTested;
				var messageSplits = message.Split(';');
				for (var i = 0; i < messageSplits.Length - 1; i++)
				{
					var test = messageSplits[i];
					var splitResults = test.Split('#');
					var testName = splitResults.FirstOrDefault();
					if (!(testName is null))
					{
						var passed = (splitResults.Skip(1).FirstOrDefault() ?? "") == "pass";
						_jSTests.Add(new JSTest
							             {
								             FileName = fileName,
								             Test = testName.Replace("Test:", "").Replace("\"", "").Trim(),
								             Passed = passed,
								             Message = passed ? "" : splitResults.LastOrDefault()
							             });
					}
				}
			}
			process.WaitForExit();
		}
	}

	public class JSTest
	{
        public string FileName { get; set; }
		public string Message { get; set; }
		public bool Passed { get; set; } = true;
        public string Test { get; set; }

		public override string ToString()
		{
			return $"{FileName} >>> {Test}";
		}
	}
}