using System.Collections.Generic;
using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Tests.Core.Common;

namespace SuitSystem.Web.QUnit.Tests
{
	[UsedImplicitly]
	public class JavaScriptTester
	{
		[TestFixture]
		public class When_asked_to_run_QUnit_tests
		{
			private readonly ITestRunner _testRunner = new TestRunner();

			[Test][Retry(2)]
			[TestCaseSource(nameof(RunQUnitTests))]
			public void Test(JSTest jsTest)
			{
				jsTest.Passed.ShouldBeTrue(jsTest.Message);
			}

			private IEnumerable<JSTest> RunQUnitTests()
			{
				var jsFilePath = Path.Combine(PathUtility.SuitSystemWebQUnitTests(), "Tests");
				Directory.CreateDirectory(jsFilePath);
				return _testRunner.RunTests(jsFilePath);
			}
		}
	}
}