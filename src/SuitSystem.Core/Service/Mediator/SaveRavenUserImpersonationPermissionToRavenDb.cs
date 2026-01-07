using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenUserImpersonationPermissionToRavenDb : RequestHandler<SaveRavenUserImpersonationPermissionToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenUserImpersonationPermissionToRavenDb(
            IRavenDbSaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            _saveService.Save(request.Permissions);
            return Alert.Success(nameof(RavenUserImpersonationPermission) + " was successfully saved");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenUserImpersonationPermission permissions)
            {
                Permissions = permissions;
            }

            public RavenUserImpersonationPermission Permissions { get; }
        }
    }
}