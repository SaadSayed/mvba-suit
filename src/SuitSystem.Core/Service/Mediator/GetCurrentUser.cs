using System.Security.Principal;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{

    [UsedImplicitly]
    public sealed class GetCurrentUser : RequestHandler<GetCurrentUser.Request, User>
    {
	    private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private readonly IMediator _mediator;

	    [System.Diagnostics.DebuggerStepThrough]
	    public GetCurrentUser(
		    IMediator mediator)
	    {
		    _mediator = mediator;
	    }
	    [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<User>
	    {
	    }

	    protected override User Handle(Request request)
        {
            var loginName = Thread.CurrentPrincipal.Identity?.Name??"";
            if (string.IsNullOrEmpty(loginName))
            {
				loginName = new WindowsPrincipal(WindowsIdentity.GetCurrent()).Identity.Name;
            }

            if (string.IsNullOrEmpty(loginName) && EnvironmentExtensions.IsProgrammerBox())
            {
                loginName = _mediator.GetApplicationConfigurationSetting("Dev.DefaultUserLoginName").EmptyToNull();
            }

            var userByLoginName = _mediator.Send(new TryGetUserByLoginNameResolveAlias.Request(loginName)).Result;
            if (userByLoginName is null)
            {
	            aeridyAndDeveloperLogger.Warn(nameof(GetCurrentUser)+" unable to find an iMPACT user with login name '" + loginName + "'");
            }
            return userByLoginName;
        }
    }
}