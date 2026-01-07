using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DisableEFiling : RequestHandler<DisableEFiling.Request, DashboardModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public DisableEFiling(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private DashboardModel Disable()
        {
            var result = new DashboardModel();
            if (!_mediator.CurrentUserPermissions().IsAdmin)
            {
                result.Alert = Alert.Failure("You do not have permission to Disable EFiling.");
                return result;
            }

            var setting = _ravenDbRepository.Get<SystemSetting>(SystemSettings.Keys.CanEFile);
            if (setting is null)
            {
                result.Alert = Alert.Failure("System Setting CanEFile not found!");
                return result;
            }

            result.CanEFile = false;
            setting.Value = result.CanEFile.ToString();

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                session.Store(setting);
                session.SaveChanges("update setting for " + nameof(DisableEFiling));
            }

            result.Alert = Alert.Success("eFiling disabled.");
            return result;
        }

        protected override DashboardModel Handle(Request request)
        {
            return Disable();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DashboardModel>
        {
        }
    }
}