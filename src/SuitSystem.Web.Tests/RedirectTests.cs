using System;
using System.Linq.Expressions;
using System.Web.Mvc;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

namespace SuitSystem.Web.Tests
{
	[UsedImplicitly]
	public class RedirectTests
	{
		[TestFixture]
		public class When_asked_to_redirect_to_action
		{
			[Test]
			public void Should_redirect_to_the_specified_action()
			{
				Expression<Func<RedirectController, object>> expression = x => x.List();
				var result = Redirect.To(expression);
				result.ShouldBeOfType<RedirectToRouteResult>();
				result.ShouldNotBeNull();
				result.ActionShouldBeEqualTo(Reflection.GetMethodName(expression));
			}

			[Test]
			public void Should_redirect_to_the_specified_controller()
			{
				var result = Redirect.To<RedirectController>(x => x.List());
				result.ShouldBeOfType<RedirectToRouteResult>();
				result.ShouldNotBeNull();
				result.ControllerShouldBeEqualTo(Redirect.GetControllerName<RedirectController>());
			}

			public class RedirectController : Controller
			{
				public RedirectToRouteResult List()
				{
					throw new NotImplementedException();
				}
			}
		}
	}
}