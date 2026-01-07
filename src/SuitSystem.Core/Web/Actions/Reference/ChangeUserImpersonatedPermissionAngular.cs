using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ChangeUserImpersonatedPermissionAngular : RequestHandler<ChangeUserImpersonatedPermissionAngular.Request, PermissionModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeUserImpersonatedPermissionAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private PermissionModel Change(PropertyInfo property)
        {
            var user = _mediator.CurrentUser();
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName) ?? GetUserPermissionsAngular.ConvertToRavenUserImpersonationPermission(user);

            var currentValue = (bool)property.GetValue(ravenPermission);
            property.SetValue(ravenPermission, !currentValue); // reverse it
            _mediator.SaveToRavenDb(ravenPermission);

            return _mediator.CurrentUserPermissions();
        }

        protected override PermissionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PermissionModel
                {
                    Alert = alert
                };
            }
            var property = typeof(RavenUserImpersonationPermission).GetProperty(request.PermissionName);
            if (property is null && request.PermissionName.StartsWith("To"))
            {
                var permissionName = "Can" + request.PermissionName.Substring(2);
                property = typeof(RavenUserImpersonationPermission).GetProperty(permissionName);
            }

            if (property is null)
            {
                var options = typeof(RavenUserImpersonationPermission).GetProperties()
                    .Select(x => x.Name)
                    .Where(x => x.StartsWith("Can") || x.StartsWith("Is"))
                    .ToList()
                    .CombineAsEnglishSentence();
                return new PermissionModel
                {
                    Alert = Alert.Failure("'" + request.PermissionName + "' is not a valid permission, options are: " + options)
                };
            }
            return Change(property);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PermissionModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string PermissionName { get; set; } = "";
        }
    }
}