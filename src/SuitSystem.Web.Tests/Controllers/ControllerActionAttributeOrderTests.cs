using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

using NUnit.Framework;

using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Tests.Controllers
{
	[TestFixture]
	public class ControllerActionAttributeOrderTests
	{
		internal const string AssemblyName = "SuitSystem.Web";
		private Type[] _controllers;

		[OneTimeSetUp]
		public void BeforeFirstTest()
		{
			var assembly = Assembly.Load(AssemblyName);
			_controllers = assembly.GetTypes()
				.Where(x => typeof(Controller).IsAssignableFrom(x))
				.ToArray();
		}

		[Test][Retry(2)]
		public void Given_DisplayErrorMessageIfTheIdIsNonZeroAndInvalidForTypeAttribute_is_present__it_should_have_an_Order_value_in_the_range_10_to_19()
		{
			var errors = new StringBuilder("[DisplayErrorMessageIfTheIdIsNonZeroAndInvalidForTypeAttribute] should have an Order value in the range 10..19");
			var haveErrors = false;
			foreach (var controller in _controllers)
			{
				var actions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public);
				foreach (var action in actions)
				{
					// ReSharper disable once UseMethodIsInstanceOfType
					// ReSharper disable once UseIsOperator.1
					var attributes = action.GetCustomAttributes()
						.Where(x => typeof(ActionFilterAttribute).IsAssignableFrom(x.GetType()))
						.Where(x => x.GetType().Name.StartsWith("DisplayErrorMessageIfTheIdIsNonZeroAndInvalidForTypeAttribute"))
						.Cast<ActionFilterAttribute>()
						.ToArray();
					if (!attributes.Any())
					{
						continue;
					}

					var outOfRange = attributes.Where(x => x.Order < 10 || x.Order > 19).ToArray();
					if (!outOfRange.Any())
					{
						continue;
					}
					haveErrors = true;
					errors.AppendLine(controller.Name + "." + action.Name);
				}
			}

			if (haveErrors)
			{
				Assert.Fail(errors.ToString());
			}
		}

		[Test][Retry(2)]
		public void Given_DoesNotWriteToSqlServerAttribute_is_present__it_should_be_the_only_ActionFilterAttribute_that_does_not_have_an_Order_specified()
		{
			var errors = new StringBuilder("[DoesNotWriteToSqlServer] should be the only ActionFilterAttribute without an Order= for the following controller Actions ");
			var haveErrors = false;
			foreach (var controller in _controllers)
			{
				var actions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public);
				foreach (var jsonAction in actions)
				{
					// ReSharper disable once UseMethodIsInstanceOfType
					// ReSharper disable once UseIsOperator.1
					var attributes = jsonAction.GetCustomAttributes()
						.Where(x => typeof(ActionFilterAttribute).IsAssignableFrom(x.GetType()))
						.Cast<ActionFilterAttribute>()
						.OrderBy(x => x.Order)
						.ToArray();
					if (!attributes.Any())
					{
						continue;
					}

					var haveDoesNotWriteToSqlServerAttribute = attributes.Any(x => x is DoesNotWriteToSqlServer);
					if (!haveDoesNotWriteToSqlServerAttribute)
					{
						continue;
					}

					if (attributes.Length == 1)
					{
						continue;
					}

					var doesNotWriteToSqlServerAttribute = attributes.Single(x => x is DoesNotWriteToSqlServer);

					var sameExecutionOrder = attributes.Where(x => x.Order == doesNotWriteToSqlServerAttribute.Order).ToArray();
					if (sameExecutionOrder.Length == 1)
					{
						continue;
					}
					haveErrors = true;
					errors.AppendLine(controller.Name + "." + jsonAction.Name);
				}
			}

			if (haveErrors)
			{
				Assert.Fail(errors.ToString());
			}
		}

		[Test][Retry(2)]
		public void Given_RedirectXXXAttribute_is_present__it_should_have_an_Order_value_in_the_range_10_to_19()
		{
			var errors = new StringBuilder("[RedirectXXX] should have an Order value in the range 10..19");
			var haveErrors = false;
			foreach (var controller in _controllers)
			{
				var actions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public);
				foreach (var action in actions)
				{
					// ReSharper disable once UseMethodIsInstanceOfType
					// ReSharper disable once UseIsOperator.1
					var attributes = action.GetCustomAttributes()
						.Where(x => typeof(ActionFilterAttribute).IsAssignableFrom(x.GetType()))
						.Where(x => x.GetType().Name.StartsWith("Redirect"))
						.Cast<ActionFilterAttribute>()
						.ToArray();
					if (!attributes.Any())
					{
						continue;
					}

					if (attributes.Length == 1)
					{
						continue;
					}

					var outOfRange = attributes.Where(x => x.Order < 10 || x.Order > 19).ToArray();
					if (!outOfRange.Any())
					{
						continue;
					}
					haveErrors = true;
					errors.AppendLine(controller.Name + "." + action.Name);
				}
			}

			if (haveErrors)
			{
				Assert.Fail(errors.ToString());
			}
		}

		[Test][Retry(2)]
		public void Given_RequiresXXXAttribute_is_present__it_should_have_an_Order_value_in_the_range_20_to_29()
		{
			var errors = new StringBuilder("[RequiresXXX] should have an Order value in the range 20..29 for controller actions: ");
			var haveErrors = false;
			foreach (var controller in _controllers)
			{
				var actions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public);
				foreach (var action in actions)
				{
					// ReSharper disable once UseMethodIsInstanceOfType
					// ReSharper disable once UseIsOperator.1
					var attributes = action.GetCustomAttributes()
						.Where(x => typeof(ActionFilterAttribute).IsAssignableFrom(x.GetType()))
						.Where(x => x.GetType().Name.StartsWith("Requires"))
						.Cast<ActionFilterAttribute>()
						.ToArray();
					if (!attributes.Any())
					{
						continue;
					}

					if (attributes.Length == 1)
					{
						continue;
					}

					var outOfRange = attributes.Where(x => x.Order < 20 || x.Order > 29).ToArray();
					if (!outOfRange.Any())
					{
						continue;
					}
					haveErrors = true;
					errors.AppendLine(controller.Name + "." + action.Name);
				}
			}

			if (haveErrors)
			{
				Assert.Fail(errors.ToString());
			}
		}
	}
}