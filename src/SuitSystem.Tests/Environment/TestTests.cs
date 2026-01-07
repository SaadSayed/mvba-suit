using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

namespace SuitSystem.Tests.Environment
{
	[TestFixture]
	public class TestTests
	{
		[Test][Retry(2)]
		[Ignore("manual")]
		public void All_test_method_names_should_contain_a__should__clause()
		{
			var applicableAssemblyNames = new[] { "SuitSystem.Tests" };
			var testMethodsWithoutShould = applicableAssemblyNames
				.Select(Assembly.Load)
				.SelectMany(x => x.GetTypes())
				.Where(x => x.GetCustomAttributes(typeof(TestFixtureAttribute), true).Any())
				.Where(x => !x.GetCustomAttributes(typeof(IgnoreAttribute), true).Any())
				.SelectMany(x => x.GetMethods())
				.Where(x => x.GetCustomAttributes(typeof(TestAttribute), false).Any())
				.Where(x => !x.GetCustomAttributes(typeof(IgnoreAttribute), false).Any())
				.Where(x => x.Name.IndexOf("should", StringComparison.CurrentCultureIgnoreCase) == -1)
// ReSharper disable once PossibleNullReferenceException
				.Select(x => x.DeclaringType.Name + "." + x.Name + "()")
				.ToArray()
				.Join(System.Environment.NewLine);
			if (testMethodsWithoutShould.Length > 0)
			{
				Assert.Fail("The following test methods do not contain a 'should' clause" + System.Environment.NewLine + System.Environment.NewLine + testMethodsWithoutShould);
			}
		}
	}
}