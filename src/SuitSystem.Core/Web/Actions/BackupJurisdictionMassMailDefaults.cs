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
    public sealed class BackupJurisdictionMassMailDefaults : RequestHandler<BackupJurisdictionMassMailDefaults.Request, Alert>
    {
        internal const string BackupJurisdictionMassMailDefaultsFileName = "jurisdictionMassMailDefaults.json";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public BackupJurisdictionMassMailDefaults(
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
            var jurisdictions = _mediator.GetAllJurisdictions();
            using (new AppPoolUserImpersonator())
            {
                Directory.CreateDirectory(directory);
                var backupFileName = Path.Combine(directory, BackupJurisdictionMassMailDefaultsFileName);
                var defaults = new List<RavenJurisdictionMassMailDefault>();
                foreach (var jurisdiction in jurisdictions)
                {
                    var @default = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.JurisdictionCode);
                    if (!(@default is null))
                    {
                        defaults.Add(@default);
                    }
                }

                count = defaults.Count;
                new JsonReaderWriter()
                    .WithConverter(new NamedConstantJsonConverter())
                    .SerializeToJsonFile(defaults, backupFileName);
            }

            return Alert.Success("Successfully backed-up " + count + " jurisdiction mass mail defaults.");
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