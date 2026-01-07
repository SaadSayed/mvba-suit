using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Raven.Client.Documents;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RestoreAccounts : RequestHandler<RestoreAccounts.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RestoreAccounts(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private Alert Restore()
        {
            var directory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.BackupRavenObjectsDirectory);
            var restoredCount = 0;
            var unchangedCount = 0;
            var removedCount = 0;
            var notification = new Notification();
            var jurisdictions = _mediator.GetAllJurisdictions().ToList();

            try
            {
                foreach (var jurisdiction in jurisdictions)
                {
                    var seen = new HashSet<string>();
                    Dictionary<string, PropertyAccountHashIndexRow> existing;
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<PropertyAccountHashIndexRow, PropertyAccountHashIndex>()
                            .Where(x => x.JurisdictionKey == jurisdiction.Key)
                            .ProjectInto<PropertyAccountHashIndexRow>();

                        existing = session.GetAllFrom(query).ToDictionary(x => x.AccountNumber, x => x);
                    }

                    List<EnterprisePropertyAccount> accounts = null;
                    using (new AppPoolUserImpersonator())
                    {
                        var backupFileName = Path.Combine(directory, jurisdiction.Key + "_" + BackupAccounts.BackupAccountsFileName);
                        if (_mediator.FileExists(backupFileName))
                        {
                            accounts = (List<EnterprisePropertyAccount>)new JsonReaderWriter()
                                .DeserializeFromJsonFile(backupFileName, typeof(List<EnterprisePropertyAccount>));
                        }
                    }

                    if (!(accounts is null))
                    {
                        foreach (var accountSet in accounts.InSetsOf(100))
                        {
                            using (var session = _ravenDbRepository.OpenSessionForUpdate)
                            {
                                var anyChanged = false;
                                foreach (var account in accountSet)
                                {
                                    restoredCount++;
                                    seen.Add(account.AccountNumber);
                                    if (existing.TryGetValue(account.AccountNumber, out var existingAccount))
                                    {
                                        if (account.Hash == existingAccount.Hash &&
                                            account.HistoryHash == existingAccount.HistoryHash &&
                                            account.HoldsHash == existingAccount.HoldsHash)
                                        {
                                            unchangedCount++;
                                            continue;
                                        }
                                    }

                                    anyChanged = true;
                                    session.Store(account);
                                }

                                if (anyChanged)
                                {
                                    session.SaveChanges("restore accounts");
                                }
                            }
                        }
                    }

                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        foreach (var removedAccountNumber in existing.Keys.Except(seen))
                        {
                            removedCount++;
                            session.Delete<EnterprisePropertyAccount>(removedAccountNumber);
                        }

                        session.SaveChanges("delete removed accounts");
                    }
                }
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            if (!notification.IsValid)
            {
                return Alert.Failure(notification.ToString());
            }

            return Alert.Success("Successfully restored " + restoredCount + " (" + unchangedCount + " unchanged) and removed " + removedCount + " accounts.");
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