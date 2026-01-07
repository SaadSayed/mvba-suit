using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UserNotFoundAngular : RequestHandler<UserNotFoundAngular.Request, Alert>
    {
        private static Alert NotFound(ITempDataWrapper tempData, MvbaHttpContextWrapper httpContext)
        {
            var alert = (Alert)tempData["alert"];
            tempData.Remove("alert");
            httpContext.Response.StatusCode = 404;
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return NotFound(request.TempData, request.HttpContext);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(ITempDataWrapper tempData, MvbaHttpContextWrapper httpContext)
            {
                TempData = tempData;
                HttpContext = httpContext;
            }

            public ITempDataWrapper TempData { get; }
            public MvbaHttpContextWrapper HttpContext { get; }
        }
    }
}