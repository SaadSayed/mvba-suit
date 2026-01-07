using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common
{
	[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
	public static class ReflectionExtensions
	{
		public static void AssertMethodExists([NotNull] this Type type, [NotNull] string methodName, [CanBeNull] string message)
		{
			var methodInfo = type.GetMethod(methodName);
			Assert.That(methodInfo, Is.Not.Null, message);
		}

		public static object CreateInstance([NotNull] this Type type)
		{
			return CreateInstance<object>(type, null);
		}

		public static T CreateInstance<T>([NotNull] this Type type, [CanBeNull] params object[] constructorParameters)
		{
			return (T)type.InvokeMember(null,
			                            BindingFlags.DeclaredOnly |
			                            BindingFlags.Public |
			                            BindingFlags.NonPublic |
			                            BindingFlags.Instance |
			                            BindingFlags.CreateInstance,
			                            null,
			                            null,
			                            constructorParameters);
		}

		[NotNull]
		public static IList<string> GetPropertyNames([CanBeNull] this IList<PropertyInfo> propertyInfos)
		{
			if (propertyInfos is null || !propertyInfos.Any())
			{
				return new List<string>();
			}
			return propertyInfos
				.Select(pi => pi.Name)
				.ToList();
		}

		public static object InvokePublicInstanceMethod<T>([NotNull] this Type type, T instance, [NotNull] string methodName, [CanBeNull] object[] parameters)
			where T : class
		{
			type.AssertMethodExists(methodName, "Type " + type.Name + " must have a method named '" + methodName + "'");
			return type.InvokeMember(methodName,
			                         BindingFlags.Public |
			                         BindingFlags.Instance |
			                         BindingFlags.InvokeMethod,
			                         null,
			                         instance,
			                         parameters);
		}

		public static bool PropertyHasCustomAttribute<T>([NotNull] this Type typeThatHasTheProperty, [NotNull] string propertyName) where T : Attribute
		{
			var propertyInfo = typeThatHasTheProperty.GetProperty(propertyName);
			if (propertyInfo is null)
			{
				return false;
			}
			return propertyInfo.GetCustomAttributes(typeof(T), false).Length > 0;
		}
	}
}