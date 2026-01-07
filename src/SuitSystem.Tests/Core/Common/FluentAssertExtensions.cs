using System.Diagnostics.CodeAnalysis;
using System.Reflection;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common
{
	[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
	public static class FluentAssertExtensions
	{
		public static void PropertiesShouldBeEqualTo<T>(this T actual, T expected)
		{
			actual.PropertiesShouldBeEqualTo(expected, "");
		}

		public static void PropertiesShouldBeEqualTo<T>(this T actual, T expected, string message)
		{
			var expectedProperties = expected.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
			foreach (var expectedProperty in expectedProperties)
			{
				// ReSharper disable once PossibleMistakenCallToGetType.2
				var actualProperty = actual.GetType().GetProperty(expectedProperty.Name);
				Assert.That(actualProperty, Is.Not.Null);
				Assert.That(actualProperty.GetValue(actual, null), Is.EqualTo(expectedProperty.GetValue(expected, null)), message);
			}
		}
	}
}