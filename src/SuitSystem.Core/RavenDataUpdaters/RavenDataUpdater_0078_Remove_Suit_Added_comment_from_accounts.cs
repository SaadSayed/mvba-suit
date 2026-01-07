using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0078_Remove_Suit_Added_comment_from_accounts : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0078_Remove_Suit_Added_comment_from_accounts(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            Console.WriteLine(GetType().Name + " starts...");

            var jurisdictions = _mediator.GetAllJurisdictions();
            var jurisdictionKeys = jurisdictions.Select(x=>x.JurisdictionCode).ToList();
            var totalUpdated = 0;
            foreach (var jurisdictionKey in jurisdictionKeys)
            {
                List<EnterprisePropertyAccount> items;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdictionKey);
                    items = session.GetAllFrom(query)
                        .ToList();
                }

                items = items.Where(x => x.History.Any(y => y.TypeCode == "Legal Status Info" && (y.Description?.StartsWith("Added Suit") ?? false)))
                    .ToList();

                if (!items.Any())
                {
                    continue;
                }

                var jurisdictionUpdated = 0;
                foreach (var grp in items.InSetsOf(500))
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout:false);
                        foreach (var enterprisePropertyAccount in grp)
                        {
                            totalUpdated++;
                            jurisdictionUpdated++;
                            var history = enterprisePropertyAccount.History.Where(x => x.Description is null || !(x.TypeCode == "Legal Status Info" && x.Description.StartsWith("Added Suit"))).ToList();
                            enterprisePropertyAccount.History = history;
                            session.Store(enterprisePropertyAccount);
                        }
                        session.SaveChanges("remove Suit Added comments");
                    }
                }

                Console.WriteLine("Updated " + jurisdictionUpdated + " accounts in "+jurisdictionKey);
            }

            Console.WriteLine("Updated " + totalUpdated + " total accounts.");
            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}