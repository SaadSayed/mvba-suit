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
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ChangeUserImpersonatedPermissionReact : RequestHandler<ChangeUserImpersonatedPermissionReact.Request, ReactResponseModel<PermissionReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeUserImpersonatedPermissionReact(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private PermissionReactModel Change(PropertyInfo property)
        {
            var user = _mediator.CurrentUser();
            var ravenPermission = _ravenDbRepository.Get<RavenUserImpersonationPermission>(user.LoginName) ?? GetUserPermissionsReact.ConvertToRavenUserImpersonationPermission(user);

            var currentValue = (bool)property.GetValue(ravenPermission);
            property.SetValue(ravenPermission, !currentValue); // reverse it
            _mediator.SaveToRavenDb(ravenPermission);

            return _mediator.Send(new GetUserPermissionsReact.Request()).Result;
        }

        protected override ReactResponseModel<PermissionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<PermissionReactModel>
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
                return new ReactResponseModel<PermissionReactModel>
                {
                    Alert = Alert.Failure("'" + request.PermissionName + "' is not a valid permission, options are: " + options)
                };
            }

            return new ReactResponseModel<PermissionReactModel>(Change(property), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<PermissionReactModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string PermissionName { get; set; } = "";
        }
    }
}