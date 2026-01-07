using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Tests
{
	[UsedImplicitly]
	public class AttributeTests
	{
		private const string AssemblyName = "SuitSystem.Web";

		[TestFixture]
		public class When_checking_Controller_action_attributes
		{
            [Test][Retry(2)]
            [Ignore("dev only")]
            public void Given_actions_that_return_JsonResult__should_have_RequiresPermissionToChangeLookupDataForAngular_attribute()
			{
				var assembly = Assembly.Load(AssemblyName);
				var controllers = assembly.GetTypes()
					.Where(x => typeof(Controller).IsAssignableFrom(x))
					.ToArray();
				var errors = new StringBuilder();
				foreach (var controller in controllers)
				{
					var jsonActions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public)
						.Where(x => x.ReturnType == typeof(JsonResult))
						.ToArray();

					foreach (var jsonAction in jsonActions)
					{
						var hasDoesNotWriteToSqlServerAttribute = jsonAction.GetCustomAttributes<DoesNotWriteToSqlServer>();
						if (!hasDoesNotWriteToSqlServerAttribute.Any())
						{
							var hasRequiresPermissionAttribute = jsonAction.GetCustomAttributes<RequiresPermissionToChangeLookupDataForAttribute>();
							if (!hasRequiresPermissionAttribute.Any())
							{
								errors.AppendLine(controller.Name + "." + jsonAction.Name + "() needs " + nameof(RequiresPermissionToChangeLookupDataForAttribute));
							}
						}
					}
				}

				if (errors.Length > 0)
				{
					Assert.Fail(errors.ToString());
				}

			}
		}

		[TestFixture]
		public class When_checking_mediator_Request_objects
		{
			[Test][Retry(2)]
			public void Given_it_inherits_from_IRequest__Should_have_DebuggerStepThrough_attribute()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(IBaseRequest).IsAssignableFrom(x))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					var properties = entity.GetCustomAttributes()
						.Where(x => x is DebuggerStepThroughAttribute)
						.ToList();

					if (!properties.Any())
					{
						result.AppendLine(entity.FullName + " should have ["+nameof(DebuggerStepThroughAttribute)+"] at the class level");
					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}

		[TestFixture]
		public class When_checking_mediators
		{
			[Test][Retry(2)]
			public void Given_it_inherits_from_IRequest__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(IBaseRequest).IsAssignableFrom(x))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
			[Test][Retry(2)]
			public void Given_it_inherits_from_INotification__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => typeof(INotification).IsAssignableFrom(x))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
			[Test][Retry(2)]
			public void Given_it_inherits_from_NotificationHandler__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => null != x.BaseType && x.BaseType.IsGenericType)
					.Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(NotificationHandler<>))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
			[Test][Retry(2)]
			public void Given_it_inherits_from_RequestHandler__Should_be_marked_sealed()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var entities = assembly.GetTypes()
					.Where(x => null != x.BaseType && x.BaseType.IsGenericType)
					.Where(x => x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<>) ||
					            x.BaseType.GetGenericTypeDefinition() == typeof(RequestHandler<,>))
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var entity in entities)
				{
					if (!entity.IsSealed)
					{
						result.AppendLine(entity.FullName + " should be marked sealed");

					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}

		}

		[TestFixture]
		public class All_constructors
		{
			[Test][Retry(2)]
			public void Should_have_DebuggerStepThrough_attribute()
			{
				var result = new StringBuilder();

				var assembly = Assembly.Load(AssemblyName);
				var types = assembly.GetTypes()
					.OrderBy(x => x.Name)
					.ToList();
				foreach (var type in types)
				{
					if (type.FullName is null)
					{
						continue;
					}

					var constructors = type.GetConstructors();

					if (!constructors.Any())
					{
						continue;
					}

					var defaultConstructor = type.GetConstructor(Type.EmptyTypes);
					if (!(defaultConstructor is null))
					{
						continue; // ignore empty (default) constructors
					}

					if (type.FullName.Contains("AnonymousType") || 
					    type.FullName.Contains("+") || 
					    typeof(IUIModel).IsAssignableFrom(type) || 
					    type.IsSubclassOf(typeof(SelectableListItem)) || 
					    type.IsSubclassOf(typeof(ActionFilterAttribute)) || 
					    !(type.BaseType is null) && type.BaseType.IsGenericType && type.BaseType.GetGenericTypeDefinition() == typeof(NamedConstant<>))
					{
						if (constructors.Any(x=>x.GetCustomAttributes().Any(y => y is DebuggerStepThroughAttribute)))
						{
							result.AppendLine("constructor for "+type.FullName + " should NOT have ["+nameof(DebuggerStepThroughAttribute)+"]");
						}
						continue;
                    }

                    if (type.BaseType == typeof(MulticastDelegate))
                    {
                        continue;
                    }

                    if (constructors.Length > 1)
					{
						Console.WriteLine(type.FullName+" has multiple constructors");
						continue;
					}
					var constructor = constructors.Single();

					var stepThroughAttributes = constructor.GetCustomAttributes()
						.Where(x => x is DebuggerStepThroughAttribute)
						.ToList();

					if (!stepThroughAttributes.Any())
					{
						result.AppendLine("constructor for "+type.FullName + " should have ["+nameof(DebuggerStepThroughAttribute)+"]");
					}
				}

				if (result.Length > 0)
				{
					Assert.Fail(result.ToString());
				}
			}
		}


	}
}