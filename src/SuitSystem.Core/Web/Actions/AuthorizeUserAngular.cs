using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AuthorizeUserAngular : RequestHandler<AuthorizeUserAngular.Request, UserAuthorizationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AuthorizeUserAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private UserAuthorizationModel Authorize()
        {
            var userAuthorizationModel = new UserAuthorizationModel();
            Add(userAuthorizationModel);
            return userAuthorizationModel;
        }

        private void Add(UserAuthorizationModel userAuthorizationModel)
        {
            userAuthorizationModel.Permission = _mediator.CurrentUserPermissions();
            userAuthorizationModel.LoginName = userAuthorizationModel.Permission.Actual.LoginName;
            userAuthorizationModel.IsTestServer = EnvironmentExtensions.IsTestServer();
            userAuthorizationModel.MinifyFiles = EnvironmentExtensions.IsProductionServer();
        }

        protected override UserAuthorizationModel Handle(Request request)
        {
            return Authorize();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<UserAuthorizationModel>
        {
        }
    }
}