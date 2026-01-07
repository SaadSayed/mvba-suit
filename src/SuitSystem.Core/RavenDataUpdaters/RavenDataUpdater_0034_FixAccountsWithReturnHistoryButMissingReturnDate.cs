using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0034_FixAccountsWithReturnHistoryButMissingReturnDate : IRavenDataUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0034_FixAccountsWithReturnHistoryButMissingReturnDate(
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

			var jurisdictions = _mediator.GetAllJurisdictions().Where(x => !x.Inactive);
			var numUpdated = 0;
			foreach (var jurisdiction in jurisdictions)
			{
				List<EnterprisePropertyAccount> items;
				using (var session = _ravenDbRepository.OpenSessionForQuery)
				{
					var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
						.Where(x => x.JurisdictionKey == jurisdiction.Key)
						.Where(x=>!x.ReturnDate.HasValue);
					items = session.GetAllFrom(query)
						.ToList();
				}

				using (var session = _ravenDbRepository.OpenSessionForUpdate)
				{
					session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
					foreach (var item in items)
					{
						var lastHistory = item.History.LastOrDefault();
						if (lastHistory is null)
						{
							continue;
						}

						if (lastHistory.TypeCode != PropertyAccountHistoryType.AddressHistory.Description)
						{
							continue;
						}

                        if (lastHistory.OwnerDetails?.Address?.ReturnDate is null)
						{
							continue;
						}

                        if (!(item.CurrentOwner.Address is null))
                        {
                            item.CurrentOwner.Address.ReturnDate = lastHistory.OwnerDetails.Address.ReturnDate;
                            item.CurrentOwner.Address.ReturnType = lastHistory.OwnerDetails.Address.ReturnType;
                            item.CurrentOwner.Address.ReturnedByLoginName = lastHistory.OwnerDetails.Address.ReturnedByLoginName;
                        }

                        numUpdated++;
						session.Store(item);
					}

					session.SaveChanges("recover account current owner return info from history");
				}
			}

			Console.WriteLine("Updated "+numUpdated+" accounts.");
			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}