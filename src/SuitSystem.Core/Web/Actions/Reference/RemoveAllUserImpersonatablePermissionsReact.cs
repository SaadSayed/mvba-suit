using System.Linq;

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
    public sealed class RemoveAllUserImpersonatablePermissionsReact : RequestHandler<RemoveAllUserImpersonatablePermissionsReact.Request, ReactResponseModel<PermissionReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveAllUserImpersonatablePermissionsReact(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private PermissionReactModel RemoveAll()
        {
            var user = _mediator.CurrentUser();
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName) ?? GetUserPermissionsReact.ConvertToRavenUserImpersonationPermission(user);

            var properties = typeof(RavenUserImpersonationPermission).GetProperties()
                .Where(x => x.Name != nameof(ravenPermission.CanImpersonatePermissions))
                .Where(x => x.PropertyType == typeof(bool))
                .ToList();
            foreach (var property in properties)
            {
                property.SetValue(ravenPermission, false);
            }

            _mediator.SaveToRavenDb(ravenPermission);

            return _mediator.Send(new GetUserPermissionsReact.Request()).Result;
        }

        protected override ReactResponseModel<PermissionReactModel> Handle(Request request)
        {
            return new ReactResponseModel<PermissionReactModel>(RemoveAll(), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<PermissionReactModel>>
        {
        }
    }
}