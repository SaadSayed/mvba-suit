using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ResetUserImpersonatedPermissionsAngular : RequestHandler<ResetUserImpersonatedPermissionsAngular.Request, PermissionModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ResetUserImpersonatedPermissionsAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private PermissionModel Reset()
        {
            var user = _mediator.CurrentUser();
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName);
            if (!(ravenPermission is null))
            {
                _ravenDbSaveService.Delete(ravenPermission);
            }

            return _mediator.CurrentUserPermissions();
        }

        protected override PermissionModel Handle(Request request)
        {
            return Reset();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PermissionModel>
        {
        }
    }
}