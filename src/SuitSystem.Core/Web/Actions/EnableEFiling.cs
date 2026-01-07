using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class EnableEFiling : RequestHandler<EnableEFiling.Request, DashboardModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public EnableEFiling(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private DashboardModel Enable()
        {
            var result = new DashboardModel();
            if (!_mediator.CurrentUserPermissions().IsAdmin)
            {
                result.Alert = Alert.Failure("You do not have permission to Enable EFiling.");
                return result;
            }

            var setting = _ravenDbRepository.Get<SystemSetting>(SystemSettings.Keys.CanEFile);
            if (setting is null)
            {
                result.Alert = Alert.Failure("System Setting CanEFile not found!");
                return result;
            }

            result.CanEFile = true;
            setting.Value = result.CanEFile.ToString();

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                session.Store(setting);
                session.SaveChanges("update setting in " + nameof(EnableEFiling));
            }

            result.Alert = Alert.Success("eFiling enabled.");
            return result;
        }

        protected override DashboardModel Handle(Request request)
        {
            return Enable();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DashboardModel>
        {
        }
    }
}