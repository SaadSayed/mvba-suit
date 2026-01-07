using System.Web.Mvc;

using FluentAssert.Exceptions;

using SuitSystem.Core;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests
{
    public static class ActionResultExtensions
	{

// ReSharper disable UnusedParameter.Global
		public static Alert GetMessage<T>(this ActionResult actionResult, T controller) where T : AuditControllerBase
// ReSharper restore UnusedParameter.Global
		{
			return controller.Alert;
		}

		public static void AlertTypeShouldBeSuccess(this Alert alert)
		{
			if (alert.Type != Alert.SuccessAlertType)
			{
				throw new ShouldBeEqualAssertionException($"expected message type Success but was Failure with message: Failure: {alert.Text}");
			}
		}
	}
}