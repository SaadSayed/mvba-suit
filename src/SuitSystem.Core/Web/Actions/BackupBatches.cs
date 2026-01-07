using System.Collections.Generic;
using System.IO;
using System.Linq;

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
    public sealed class BackupBatches : RequestHandler<BackupBatches.Request, Alert>
    {
        internal const string BackupBatchesFileName = "batches.json";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public BackupBatches(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Backup()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            int count;
            using (new AppPoolUserImpersonator())
            {
                Directory.CreateDirectory(directory);
                var backupFileName = Path.Combine(directory, BackupBatchesFileName);
                List<RavenBatch> batches;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<RavenBatch, BatchSearchIndex>(); // any index that gets them all
                    batches = session.GetAllFrom(query).ToList();
                }

                count = batches.Count;
                new JsonReaderWriter()
                    .WithConverter(new NamedConstantJsonConverter())
                    .SerializeToJsonFile(batches, backupFileName);
            }

            return Alert.Success("Successfully backed-up " + count + " batches.");
        }

        protected override Alert Handle(Request request)
        {
            return Backup();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}