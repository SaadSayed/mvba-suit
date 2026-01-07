using System;
using System.Web;
using System.Web.Mvc;

using Elmah;

using log4net;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Web.Wrappers
{
    /// <summary>
    ///     from: http://www.codeproject.com/KB/trace/mvc_logging.aspx
    ///     cites: http://stackoverflow.com/questions/766610/
    /// </summary>
    public class HandleErrorWithElmahAttribute : HandleErrorAttribute
    {
	    private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private bool IsFiltered(ExceptionContext context)
        {
            if (EnvironmentExtensions.IsProgrammerBox())
            {
                return true;
            }

            var request = context.RequestContext.HttpContext.Request;
            var isAjaxRequest = request.IsAjaxRequest();
            if (isAjaxRequest)
            {
                LogException(context.Exception);
                return true;
            }

            if (!(context.HttpContext.GetSection("elmah/errorFilter") is ErrorFilterConfiguration config))
            {
                return false;
            }

            var testContext = new ErrorFilterModule.AssertionHelperContext(
                context.Exception, HttpContext.Current);

	        try
	        {
		        return config.Assertion.Test(testContext);
	        }
	        catch (Exception)
	        {
		        return false;
	        }
        }

        private void LogException(Exception e)
        {
            try
            {
                var context = HttpContext.Current;
                ErrorLog.GetDefault(context).Log(new Error(e, context));
            }
            catch (Exception exception)
            {
	            developerLogger.Error("Caught Exception in "+GetType().Name, exception);
            }
        }

        public override void OnException(ExceptionContext context)
        {
            base.OnException(context);

            var e = context.Exception;
            if (IsFiltered(context) // filtered?
                || RaiseErrorSignal(e)) // prefer signaling, if possible
            {
                return;
            }

            LogException(e);
        }

        private static bool RaiseErrorSignal(Exception e)
        {
            return e.LogToElmah();
        }
    }
}