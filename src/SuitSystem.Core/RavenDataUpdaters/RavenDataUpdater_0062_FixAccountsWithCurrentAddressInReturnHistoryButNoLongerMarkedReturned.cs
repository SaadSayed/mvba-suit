using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
	public class RavenDataUpdater_0062_FixAccountsWithCurrentAddressMarkedReturnedButNoMatchingHistoryEntries : IRavenDataUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0062_FixAccountsWithCurrentAddressMarkedReturnedButNoMatchingHistoryEntries(
			IRavenDbRepository ravenDbRepository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_mediator = mediator;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
            // bugz 169441 - issue 5
            Console.WriteLine(GetType().Name + " starts...");

            // affects jurisdictions that use CapitalAppraisalGroup software
			var jurisdictions = _mediator.GetAllJurisdictions()
                .Where(x => !x.Inactive)
                .Where(x => x.ClientSoftware == ClientSoftwareType.CapitalAppraisalGroup)
                .ToList();
			var numUpdated = 0;
            var currentDateTime = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            var user = _mediator.CurrentUser();
			foreach (var jurisdiction in jurisdictions)
			{
                // applies to accounts that have a return date
				List<EnterprisePropertyAccount> items;
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
						.Where(x => x.JurisdictionKey == jurisdiction.Key)
						.Where(x=>x.ReturnDate.HasValue);
					items = session.GetAllFrom(query)
						.ToList();
				}

                // applies to accounts where the current address was marked returned by dataload
                items = AccountsWhereReturnForCurrentAddressCameFromDataload(items).ToList();

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
				{
					session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
					foreach (var account in items)
					{
                        if (account.CurrentOwner.Address is null)
                        {
                            continue; // should be impossible due to ravendb query
                        }

                        account.CurrentOwner.Address.ReturnDate = null;
                        account.CurrentOwner.Address.ReturnType = null;
                        account.CurrentOwner.Address.ReturnedByLoginName = null;

                        account.History.Add(new PropertyAccountHistory
                        {
                            CreateDate = currentDateTime,
                            EventDate = currentDateTime,
                            User = user.Key,
                            TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
                            Description = PropertyAccountHistory.MailReturnRemovedForMessage,
                            OwnerDetails = account.CurrentOwner
                        });

                        numUpdated++;
						session.Store(account);
					}

					session.SaveChanges("drop return mail if no substantiating history");
				}
			}

			Console.WriteLine("Updated "+numUpdated+" accounts.");
			Console.WriteLine(GetType().Name + " ends...");
		}

        private static IEnumerable<EnterprisePropertyAccount> AccountsWhereReturnForCurrentAddressCameFromDataload(List<EnterprisePropertyAccount> accounts)
        {
            foreach (var account in accounts)
            {
                if (account.CurrentOwner is null)
                {
                    continue;
                }

                if (FilterDataloadAccounts.KeepReturnDate(account.History, account.CurrentOwner.Address, account.CurrentOwner.Address?.ReturnType, false))
                {
                    continue;
                }

                yield return account;
            }
        }
    }
}