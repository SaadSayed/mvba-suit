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
    public class RavenDataUpdater_0068_FixBastropAccountsWithDuplicateTaxRecords : IRavenDataUpdater
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0068_FixBastropAccountsWithDuplicateTaxRecords(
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

            // affects jurisdictions that use CapitalAppraisalGroup software
            var jurisdiction = _mediator.GetJurisdiction("L011");
            var numUpdated = 0;
            {
                List<EnterprisePropertyAccount> items;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdiction.Key);
                    items = session.GetAllFrom(query)
                        .ToList();
                }

                // applies to accounts where the tax record is duplicated
                items = AccountsWithDuplicateTaxRecords(items).ToList();

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
                    foreach (var account in items)
                    {
                        account.TaxRecords = account.TaxRecords.GroupBy(x => x.Key).Select(x => x.First()).ToList();
                        numUpdated++;
                        session.Store(account);
                    }

                    session.SaveChanges("drop duplicate Bastrop tax records");
                }
            }

            Console.WriteLine("Updated "+numUpdated+" accounts.");
            Console.WriteLine(GetType().Name + " ends...");
        }

        private static IEnumerable<EnterprisePropertyAccount> AccountsWithDuplicateTaxRecords(List<EnterprisePropertyAccount> accounts)
        {
            foreach (var propertyAccount in accounts)
            {
                var duplicateKeys = propertyAccount.TaxRecords.Select(x => x.Key).GroupBy(x => x).Where(x => x.Count() > 1).ToList();
                if (!duplicateKeys.Any())
                {
                    continue;
                }

                yield return propertyAccount;
            }
        }
    }
}