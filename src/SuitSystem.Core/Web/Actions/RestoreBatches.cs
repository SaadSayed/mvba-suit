using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RestoreBatches : RequestHandler<RestoreBatches.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RestoreBatches(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Restore()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            var backupFileName = Path.Combine(directory, BackupBatches.BackupBatchesFileName);
            int count;
            var alert = Alert.Empty();
            using (new AppPoolUserImpersonator())
            {
                if (!_mediator.FileExists(backupFileName))
                {
                    return Alert.Warning("Failed to find backup file: " + backupFileName, 422);
                }

                var batches = (List<RavenBatch>)new JsonReaderWriter()
                    .WithNamedConstantSupport()
                    .DeserializeFromJsonFile(backupFileName, typeof(List<RavenBatch>));

                count = batches.Count;
                foreach (var batch in batches)
                {
                    var result = _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Result;
                    if (!result.IsSuccess())
                    {
                        alert = result;
                    }
                }
            }

            if (!alert.IsSuccess())
            {
                return Alert.Failure(alert.Text);
            }

            return Alert.Success("Successfully restored " + count + " batches.");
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