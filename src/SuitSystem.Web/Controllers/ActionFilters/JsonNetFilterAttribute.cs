using System;
using System.Web.Mvc;

using JetBrains.Annotations;

using Newtonsoft.Json;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    /// <summary>
    /// source: https://stackoverflow.com/a/28939110
    /// </summary>
    public class JsonNetFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (filterContext.Result is JsonResult == false)
            {
                return;
            }

            filterContext.Result = new JsonNetResult(
                (JsonResult)filterContext.Result);
        }

        internal class JsonNetResult : JsonResult
        {
            public JsonNetResult(JsonResult jsonResult)
            {
                ContentEncoding = jsonResult.ContentEncoding;
                ContentType = jsonResult.ContentType;
                Data = jsonResult.Data;
                JsonRequestBehavior = jsonResult.JsonRequestBehavior;
                MaxJsonLength = jsonResult.MaxJsonLength;
                RecursionLimit = jsonResult.RecursionLimit;
            }

            public override void ExecuteResult([CanBeNull] ControllerContext context)
            {
                if (context is null)
                {
                    throw new ArgumentNullException(nameof(context));
                }

                var isMethodGet = string.Equals(
                    context.HttpContext.Request.HttpMethod,
                    "GET",
                    StringComparison.OrdinalIgnoreCase);

                if (JsonRequestBehavior == JsonRequestBehavior.DenyGet
                    && isMethodGet)
                {
                    throw new InvalidOperationException(
                        "GET not allowed! Change JsonRequestBehavior to AllowGet.");
                }

                var response = context.HttpContext.Response;

                response.ContentType = string.IsNullOrEmpty(ContentType)
                    ? "application/json"
                    : ContentType;

                if (!(ContentEncoding is null))
                {
                    response.ContentEncoding = ContentEncoding;
                }

                if (!(Data is null))
                {
                    response.Write(JsonConvert.SerializeObject(Data));
                }
            }
        }
    }
}