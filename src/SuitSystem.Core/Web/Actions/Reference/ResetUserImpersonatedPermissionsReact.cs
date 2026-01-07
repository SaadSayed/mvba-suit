using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ResetUserImpersonatedPermissionsReact : RequestHandler<ResetUserImpersonatedPermissionsReact.Request, ReactResponseModel<PermissionReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ResetUserImpersonatedPermissionsReact(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private PermissionReactModel Reset()
        {
            var user = _mediator.CurrentUser();
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName);
            if (!(ravenPermission is null))
            {
                _ravenDbSaveService.Delete(ravenPermission);
            }

            return _mediator.Send(new GetUserPermissionsReact.Request()).Result;
        }

        protected override ReactResponseModel<PermissionReactModel> Handle(Request request)
        {
            return new ReactResponseModel<PermissionReactModel>(Reset(), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<PermissionReactModel>>
        {
        }
    }
}