using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Commands.Batches;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0072_Change_RavenBankruptcyCaseTract_Ids : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0072_Change_RavenBankruptcyCaseTract_Ids(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/724
            Console.WriteLine(GetType().Name + " starts...");

            var numUpdated = 0;
            {
                List<RavenBankruptcyCaseTract> items;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = _ravenDbRepository.Query<RavenBankruptcyCaseTract>(session);
                    items = session.GetAllFrom(query)
                        .ToList();
                }

                foreach (var grp in items.InSetsOf(1000))
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
                        foreach (var item in grp)
                        {
                            session.Advanced.Defer(new DeleteCommandData(
                                (item.BankruptcyCaseId + "_" + item.TractId).ToFullyQualifiedRavenDbId<RavenBankruptcyCaseTract>(),
                                null
                            ));

                            numUpdated++;
                            session.Store(item); // .Id is already changed
                        }

                        session.SaveChanges(GetType().Name);
                    }
                }
            }

            Console.WriteLine("Updated " + numUpdated + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}