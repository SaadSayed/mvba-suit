using System;
using System.IO.Compression;
using System.Web.Mvc;

using log4net;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class CompressResponseAttribute : ActionFilterAttribute
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (!(filterContext.Result is JsonResult) && !(filterContext.Result is FilePathResult))
            {
                return;
            }

            var encodingsAccepted = filterContext.HttpContext.Request.Headers["Accept-Encoding"];
            if (string.IsNullOrEmpty(encodingsAccepted))
            {
                return;
            }

            encodingsAccepted = encodingsAccepted.ToLowerInvariant();
            var response = filterContext.HttpContext.Response;

            if (filterContext.HttpContext.Request.FilePath.Contains("?debug"))
            {
                return;
            }

            if (response.StatusCode != 200 && response.StatusCode != 403 && response.StatusCode != 404 && response.StatusCode != 408 && response.StatusCode != 422)
            {
                var errorReported = "error-reported".TryGetBoolFromSessionStorage(false);
                if (!errorReported)
                {
                    aeridyAndDevLogger.Error("Server error getting " + filterContext.HttpContext.Request.FilePath);
                }
                else
                {
                    ThreadExtensions.RemoveKey("error-reported");
                }

                return;
            }

            if (encodingsAccepted.Contains("gzip"))
            {
                response.AppendHeader("Content-encoding", "gzip");
                response.Filter = new GZipStream(response.Filter, CompressionMode.Compress);
            }
            else if (encodingsAccepted.Contains("deflate"))
            {
                response.AppendHeader("Content-encoding", "deflate");
                response.Filter = new DeflateStream(response.Filter, CompressionMode.Compress);
            }
        }
    }
}