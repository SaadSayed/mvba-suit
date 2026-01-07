using System.Linq;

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
    public sealed class RemoveAllUserImpersonatablePermissionsAngular : RequestHandler<RemoveAllUserImpersonatablePermissionsAngular.Request, PermissionModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveAllUserImpersonatablePermissionsAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private PermissionModel RemoveAll()
        {
            var user = _mediator.CurrentUser();
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName) ?? GetUserPermissionsAngular.ConvertToRavenUserImpersonationPermission(user);

            var properties = typeof(RavenUserImpersonationPermission).GetProperties()
                .Where(x => x.Name != nameof(ravenPermission.CanImpersonatePermissions))
                .Where(x => x.PropertyType == typeof(bool))
                .ToList();
            foreach (var property in properties)
            {
                property.SetValue(ravenPermission, false);
            }

            _mediator.SaveToRavenDb(ravenPermission);

            return _mediator.CurrentUserPermissions();
        }

        protected override PermissionModel Handle(Request request)
        {
            return RemoveAll();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PermissionModel>
        {
        }
    }
}