using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RestoreJurisdictionMassMailDefaults : RequestHandler<RestoreJurisdictionMassMailDefaults.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public RestoreJurisdictionMassMailDefaults(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert Restore()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            var backupFileName = Path.Combine(directory, BackupJurisdictionMassMailDefaults.BackupJurisdictionMassMailDefaultsFileName);
            int count;
            using (new AppPoolUserImpersonator())
            {
                if (!_mediator.FileExists(backupFileName))
                {
                    return Alert.Warning("Failed to find backup file: " + backupFileName, 422);
                }

                var defaults = (List<RavenJurisdictionMassMailDefault>)new JsonReaderWriter()
                    .WithNamedConstantSupport()
                    .DeserializeFromJsonFile(backupFileName, typeof(List<RavenJurisdictionMassMailDefault>));

                count = defaults.Count;
                foreach (var batch in defaults)
                {
                    _ravenDbSaveService.Save(batch);
                }
            }

            return Alert.Success("Successfully restored " + count + " jurisdiction mass mail defaults.");
        }

        protected override Alert Handle(Request request)
        {
            return Restore();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}