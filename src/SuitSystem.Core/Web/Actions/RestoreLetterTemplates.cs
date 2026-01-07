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
    public sealed class RestoreLetterTemplates : RequestHandler<RestoreLetterTemplates.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public RestoreLetterTemplates(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Restore()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            var backupFileName = Path.Combine(directory, BackupLetterTemplates.BackupLetterTemplatesFileName);
            int count;
            using (new AppPoolUserImpersonator())
            {
                if (!_mediator.FileExists(backupFileName))
                {
                    return Alert.Warning("Failed to find backup file: " + backupFileName, 422);
                }

                var letterTemplates = JsonReaderWriter.DeserializeFromJsonFile<List<RavenLetterTemplate>>(backupFileName);
                count = letterTemplates.Count;
                foreach (var letterTemplate in letterTemplates)
                {
                    _ravenDbSaveService.Save(letterTemplate);
                }
            }

            return Alert.Success("Successfully restored " + count + " letter templates.");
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