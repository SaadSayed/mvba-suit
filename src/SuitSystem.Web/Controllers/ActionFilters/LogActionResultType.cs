using System;
using System.Web.Mvc;

using MvbaCore;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Web;
using SuitSystem.Web.Wrappers;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class LogActionResultType : NamedConstant<LogActionResultType>
    {
        public static readonly LogActionResultType DeletingFileResult = new LogActionResultType(typeof(DeletingFileResult), filterContext => null);
        public static readonly LogActionResultType QueuedDeleteFileResult = new LogActionResultType(typeof(QueuedDeleteFileResult), filterContext => null);
        public static readonly LogActionResultType QueuedFileResult = new LogActionResultType(typeof(QueuedFileResult), filterContext => null);
        public static readonly LogActionResultType FilePathResult = new LogActionResultType(typeof(FilePathResult), filterContext => null);
        public static readonly LogActionResultType FileResult = new LogActionResultType(typeof(FileResult), filterContext => null);
        public static readonly LogActionResultType JsonResult = new LogActionResultType(typeof(JsonResult),
            filterContext =>
            {
                var result = ((JsonResult)filterContext.Result).Data;
                if (result is IHaveAlert alert)
                {
                    return new Message(alert.Alert);
                }
                var message = result is IHaveMessage hasMessage ? hasMessage.Message : Message.Empty;
                return message;
            });
        public static readonly LogActionResultType JsonNetResult = new LogActionResultType(typeof(JsonNetFilterAttribute.JsonNetResult),
            filterContext =>
            {
                var result = ((JsonNetFilterAttribute.JsonNetResult)filterContext.Result).Data;
                if (result is IHaveAlert alert)
                {
                    return new Message(alert.Alert);
                }
                var message = result is IHaveMessage hasMessage ? hasMessage.Message : Message.Empty;
                return message;
            });
        public static readonly LogActionResultType RedirectResult = new LogActionResultType(typeof(RedirectResult), filterContext => null);
        public static readonly LogActionResultType RedirectToRouteResult = new LogActionResultType(typeof(RedirectToRouteResult), filterContext => filterContext.Controller.TempData.TryGetValue("message", out var tempData) ? (Message)tempData : Message.Empty);
        public static readonly LogActionResultType ViewResult = new LogActionResultType(typeof(ViewResult), filterContext => ((IMessageProvider)((ViewResult)filterContext?.Result)?.ViewData?.Model)?.Message);
        public static readonly LogActionResultType EmptyResult = new LogActionResultType(typeof(EmptyResult), filterContext => Message.Empty);

        private LogActionResultType(Type type, Func<ActionExecutedContext, Message> getMessageProvider)
        {
            GetMessageProvider = getMessageProvider;
            Add(type.Name, this);
        }

        public Func<ActionExecutedContext, Message> GetMessageProvider { get; }

        public static LogActionResultType GetFor(ActionResult key)
        {
            var type = key.GetType();
            return GetFor(type.Name);
        }
    }
}