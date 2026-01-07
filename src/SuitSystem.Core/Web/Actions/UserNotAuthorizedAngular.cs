using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UserNotAuthorizedAngular : RequestHandler<UserNotAuthorizedAngular.Request, Alert>
    {
        private static Alert NotAuthorized(ITempDataWrapper tempData, MvbaHttpContextWrapper httpContext)
        {
            var alert = (Alert)tempData["alert"];
            tempData.Remove("alert");
            httpContext.Response.StatusCode = 403;
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            return NotAuthorized(request.TempData, request.HttpContext);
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