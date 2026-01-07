using System;
using System.Web.Mvc;

namespace SuitSystem.Web.Wrappers
{
	/// <summary>
	///     from: http://www.codeproject.com/KB/trace/mvc_logging.aspx
	///     This class allows an Exception filter to be injected when an MVC action is invoked
	/// </summary>
	public class ErrorHandlingActionInvoker : ControllerActionInvoker
	{
		private readonly IExceptionFilter _filter;

		/// <summary>
		///     Constructor
		/// </summary>
		/// <param name="filter">The exception filter to inject</param>
		[System.Diagnostics.DebuggerStepThrough]
		public ErrorHandlingActionInvoker(IExceptionFilter filter)
		{
			_filter = filter ?? throw new ArgumentNullException(nameof(filter));
		}

		/// <summary>
		///     This methods returns all of the normal filters used
		///     PLUS it appends our custom filter to the end of the list
		/// </summary>
		/// <param name="controllerContext">The context of the controller</param>
		/// <param name="actionDescriptor">The action descriptor</param>
		/// <returns>All of the action filters</returns>
		protected override FilterInfo GetFilters(
			ControllerContext controllerContext,
			ActionDescriptor actionDescriptor)
		{
			var filterInfo =
				base.GetFilters(controllerContext,
					actionDescriptor);

			filterInfo.ExceptionFilters.Add(_filter);

			return filterInfo;
		}
	}
}