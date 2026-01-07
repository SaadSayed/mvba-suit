using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class BackupAccounts : RequestHandler<BackupAccounts.Request, Alert>
    {
        internal const string BackupAccountsFileName = "accounts.json";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public BackupAccounts(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Backup()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            var jurisdictionCount = 0;
            var jurisdictions = _mediator.GetAllJurisdictions().ToList();
            foreach (var jurisdiction in jurisdictions.OrderBy(x => x.Key)) // todo one-off enterprise property accounts
            {
                try
                {
                    using (new AppPoolUserImpersonator())
                    {
                        Directory.CreateDirectory(directory);
                        var backupFileName = Path.Combine(directory, jurisdiction.Key + "_" + BackupAccountsFileName);
                        IEnumerable<EnterprisePropertyAccount> items;
                        using (var session = _ravenDbRepository.OpenSessionForQuery)
                        {
                            var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>() // any index that gets them all
                                .Where(x => x.JurisdictionKey == jurisdiction.Key).OrderBy(x => x.AccountNumber);
                            items = session.GetAllFrom(query).ToList();
                        }

                        if (!items.Any())
                        {
                            continue;
                        }

                        jurisdictionCount++;
                        new JsonReaderWriter()
                            .WithConverter(new NamedConstantJsonConverter())
                            .SerializeToJsonFile(items, backupFileName);
                    }
                }
                catch (Exception exception)
                {
                    return Alert.Failure(exception.Message + " exporting accounts for " + jurisdiction.JurisdictionCode, 500);
                }
            }

            return Alert.Success("Successfully backed-up accounts in " + jurisdictionCount + " jurisdictions.");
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