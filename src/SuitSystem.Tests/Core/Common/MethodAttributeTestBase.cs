using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

namespace SuitSystem.Tests.Core.Common
{
	public abstract class MethodAttributeTestBase
	{
		private StringBuilder _result = new StringBuilder();
		protected abstract IEnumerable<Type> Types { get; }

		private void CheckMethodParameters(Type type)
		{
			var methods = type.GetMethods();
			foreach (var methodInfo in methods)
			{
				if (IsSpecialMethod(methodInfo))
				{
					continue;
				}

				foreach (var parameter in methodInfo.GetParameters())
				{
					if (!Reflection.CouldBeNull(parameter.ParameterType) ||
					    Reflection.IsNullableValueType(parameter.ParameterType))
					{
						continue;
					}

					if (parameter.GetCustomAttributes<CanBeNullAttribute>(false).Any() ||
					    parameter.GetCustomAttributes<NotNullAttribute>(false).Any())
					{
						continue;
					}

					_result.AppendFormat("{0}Please add a [CanBeNull] or [NotNull] attribute to {1}.{2}() parameter '{3}' {0}", System.Environment.NewLine, type.Name, methodInfo.Name, parameter.Name);
				}
			}
		}

		private void CheckMethods(Type type)
		{
			var methods = type.GetMethods();
			foreach (var methodInfo in methods)
			{
				var returnType = methodInfo.ReturnType;
				if (IsSpecialMethod(methodInfo) ||
				    !Reflection.CouldBeNull(returnType) ||
				    Reflection.IsNullableValueType(returnType))
				{
					continue;
				}

				if (methodInfo.GetCustomAttributes<CanBeNullAttribute>(false).Any() ||
				    methodInfo.GetCustomAttributes<NotNullAttribute>(false).Any())
				{
					continue;
				}

				_result.AppendFormat("{0}Please add a [CanBeNull] or [NotNull] attribute to the return type of {1}.{2}(){0}", System.Environment.NewLine, type.Name, methodInfo.Name);
			}
		}

		private void CheckMethods(Type implementationType, Type interfaceType)
		{
			var interfaceMethods = interfaceType.GetMethods().ToDictionary(x => x.Name + "|" + GetParameterTypeNames(x), x => x);
			var implementationMethods = implementationType.GetMethods().ToDictionary(x => x.Name + "|" + GetParameterTypeNames(x), x => x);
			foreach (var methodPair in interfaceMethods
				.Select(x => new
					{
						InterfaceMethod = x.Value,
						ImplementationMethod = implementationMethods[x.Key]
					})
				.Where(x => x.ImplementationMethod != null)) // *** do not replace != with is check here
			{
				var interfaceMethodInfo = methodPair.InterfaceMethod;
				var returnType = interfaceMethodInfo.ReturnType;
				if (IsSpecialMethod(interfaceMethodInfo) ||
				    !Reflection.CouldBeNull(returnType) ||
				    Reflection.IsNullableValueType(returnType))
				{
					continue;
				}

				var interfaceHasCanBeNull = interfaceMethodInfo.GetCustomAttributes<CanBeNullAttribute>(false).Any();
				var interfaceHasNotNull = interfaceMethodInfo.GetCustomAttributes<NotNullAttribute>(false).Any();

				if (!(interfaceHasCanBeNull || interfaceHasNotNull))
				{
					_result.AppendFormat("{0}return type of {1}.{2}() should be marked [NotNull] or [CanBeNull] as appropriate. {0}", System.Environment.NewLine, interfaceType.Name, interfaceMethodInfo.Name);
				}
			}
		}

		private void CheckParameterNames(Type implementationType, Type interfaceType)
		{
			var interfaceMethods = interfaceType.GetMethods().ToDictionary(x => x.Name + "|" + GetParameterTypeNames(x), x => x);
			var implementationMethods = implementationType.GetMethods().ToDictionary(x => x.Name + "|" + GetParameterTypeNames(x), x => x);
			foreach (var methodPair in interfaceMethods
				.Select(x => new
					{
						InterfaceMethod = x.Value,
						ImplementationMethod = implementationMethods[x.Key]
					})
				.Where(x => x.ImplementationMethod != null)) // *** do not replace != with is check here
			{
				var interfaceMethodInfo = methodPair.InterfaceMethod;
				var implementationMethodInfo = methodPair.ImplementationMethod;

				var interfaceMethodParameters = interfaceMethodInfo.GetParameters().Select(x => x.Name).ToArray();
				var implementationMethodParameters = implementationMethodInfo.GetParameters().Select(x => x.Name).ToArray();

				for (var i = 0; i < interfaceMethodParameters.Length; i++)
				{
					if (interfaceMethodParameters[i] == implementationMethodParameters[i])
					{
						continue;
					}

					_result.AppendFormat("{0} parameter '{3}' of interface {1}.{2}() has a different name in the implementation. Please make them match. {0}", System.Environment.NewLine, interfaceType.Name, interfaceMethodInfo.Name, interfaceMethodParameters[i]);
				}
			}
		}

		private void CheckParameterTypes(Type implementationType, Type interfaceType)
		{
			var interfaceMethods = interfaceType.GetMethods().ToDictionary(x => x.Name + "|" + GetParameterTypeNames(x), x => x);
			var implementationMethods = implementationType.GetMethods().ToDictionary(x => x.Name + "|" + GetParameterTypeNames(x), x => x);
			foreach (var methodPair in interfaceMethods
				.Select(x => new
					{
						InterfaceMethod = x.Value,
						ImplementationMethod = implementationMethods[x.Key]
					})
				.Where(x => x.ImplementationMethod != null)) // *** do not replace != with is check here
			{
				var interfaceMethodInfo = methodPair.InterfaceMethod;
				var implementationMethodInfo = methodPair.ImplementationMethod;

				if (IsSpecialMethod(implementationMethodInfo))
				{
					continue;
				}

				var interfaceMethodParameters = interfaceMethodInfo.GetParameters();

				foreach (var interfaceMethodParameter in interfaceMethodParameters)
				{
					if (!Reflection.CouldBeNull(interfaceMethodParameter.ParameterType) ||
						Reflection.IsNullableValueType(interfaceMethodParameter.ParameterType))
					{
						continue;
					}
					var interfaceHasCanBeNull = interfaceMethodParameter.GetCustomAttributes<CanBeNullAttribute>(false).Any();
					var interfaceHasNotNull = interfaceMethodParameter.GetCustomAttributes<NotNullAttribute>(false).Any();

					if (!(interfaceHasCanBeNull || interfaceHasNotNull))
					{
						_result.AppendFormat("{0}parameter '{3}' of {1}.{2}() should be marked [NotNull] or [CanBeNull] as appropriate. {0}", System.Environment.NewLine, interfaceType.Name, interfaceMethodInfo.Name, interfaceMethodParameter.Name);
					}
				}
			}
		}

		private IEnumerable<KeyValuePair<Type, Type>> GetImplementationsAndInterfaces()
		{
			var interfaces = Types.Where(x => x.IsInterface)
				.ToDictionary(x => x.Name + "|" + x.Namespace, x => x);
			var implementations = Types.Where(x => !x.IsInterface)
				.ToDictionary(x => x.Name + "|" + x.Namespace, x => x);
			return from keyValuePair in interfaces.Where(x => implementations.ContainsKey(x.Key.Substring(1)))
			       let implementationType = implementations[keyValuePair.Key.Substring(1)]
			       select new KeyValuePair<Type, Type>(implementationType, keyValuePair.Value);
		}

		private static string GetParameterTypeNames(MethodInfo methodInfo)
		{
			var result = new StringBuilder();
			foreach (var parameter in methodInfo.GetParameters())
			{
				result.Append(parameter.ParameterType.FullName);
			}
			return result.ToString();
		}

		[Test][Retry(2)]
		[Ignore("manual")]
		public void Given_method_parameter_types()
		{
			_result = new StringBuilder();
			foreach (var type in Types)
			{
				CheckMethodParameters(type);
			}
			if (_result.Length > 0)
			{
				Assert.Fail(_result.ToString());
			}
		}

		[Test][Retry(2)]
		public void Given_parameter_names_of_interfaces_and_their_implementations()
		{
			_result = new StringBuilder();
			foreach (var keyValuePair in GetImplementationsAndInterfaces())
			{
				CheckParameterNames(keyValuePair.Key, keyValuePair.Value);
			}
			if (_result.Length > 0)
			{
				Assert.Fail(_result.ToString());
			}
		}

		[Test][Retry(2)]
		public void Given_parameter_types_of_interfaces_and_their_implementations()
		{
			_result = new StringBuilder();
			foreach (var keyValuePair in GetImplementationsAndInterfaces())
			{
				CheckParameterTypes(keyValuePair.Key, keyValuePair.Value);
			}
			if (_result.Length > 0)
			{
				Assert.Fail(_result.ToString());
			}
		}

		[Test][Retry(2)]
		[Ignore("manual")]
		public void Given_return_types()
		{
			_result = new StringBuilder();
			foreach (var type in Types)
			{
				CheckMethods(type);
			}
			if (_result.Length > 0)
			{
				Assert.Fail(_result.ToString());
			}
		}

		[Test][Retry(2)]
		public void Given_return_types_of_interfaces_and_their_implementations()
		{
			_result = new StringBuilder();
			foreach (var keyValuePair in GetImplementationsAndInterfaces())
			{
				CheckMethods(keyValuePair.Key, keyValuePair.Value);
			}
			if (_result.Length > 0)
			{
				Assert.Fail(_result.ToString());
			}
		}

// ReSharper disable once SuggestBaseTypeForParameter
		private static bool IsSpecialMethod(MethodInfo methodInfo)
		{
// ReSharper disable once PossibleNullReferenceException
			if (methodInfo.DeclaringType.Name == "Object")
			{
				return true;
			}
			if (methodInfo.IsSpecialName)
			{
				// e.g. get_Property
				return true;
			}

			return false;
		}
	}
}