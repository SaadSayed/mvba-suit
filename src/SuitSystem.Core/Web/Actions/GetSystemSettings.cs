using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSystemSettings : RequestHandler<GetSystemSettings.Request, SystemSettings>
    {

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSystemSettings(IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        protected override SystemSettings Handle(Request request)
        {
            return new SystemSettings
            {
                IsTestServer = EnvironmentExtensions.IsTestServer(),
                EFilingIsEnabled = _ravenDbRepository.Get<SystemSetting>(SystemSettings.Keys.CanEFile)?.Value == true.ToString()
            };
        }

        [ExportTsInterface, TsIgnoreBase]

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SystemSettings>
        {
        }
    }
}