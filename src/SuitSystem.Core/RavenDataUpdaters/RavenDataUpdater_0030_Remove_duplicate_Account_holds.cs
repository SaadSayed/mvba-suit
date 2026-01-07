using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0030_Remove_duplicate_Account_holds : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0030_Remove_duplicate_Account_holds(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			var countOfAccountsWithDuplicateHolds = 0;

			List<EnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session
					.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
					.Where(x => x.HoldKeys.Any());
				accounts = session
					.GetAllFrom(query)
					.Where(x => x.HoldKeys.Count != x.HoldKeys.Distinct().Count())
					.ToList();
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var account in accounts)
				{
					// ReSharper disable once AssignNullToNotNullAttribute
					var groupedHolds = account.Holds.GroupBy(x => x.HoldKey).ToList();
					var toRemove = new List<PropertyAccountHold>();
					foreach (var groupedHold in groupedHolds)
					{
						var items = groupedHold.OrderBy(x=>x.Date).ThenBy(x=>x.AlteringUser == Common.Messaging.Constants.DataloadUserLoginName ? 0 : 10).ToList();
						if (items.Count < 2)
						{
							continue;
						}
						toRemove.AddRange(items.Skip(1));
					}

					if (toRemove.Count == 0)
					{
						continue;
					}

					foreach (var item in toRemove)
					{
						account.Holds.Remove(item);
					}
					countOfAccountsWithDuplicateHolds++;

					session.Store(account);
				}
				session.SaveChanges("remove duplicate account holds");
			}

			if (countOfAccountsWithDuplicateHolds > 0)
			{
				Console.WriteLine("Removed duplicate holds from " + countOfAccountsWithDuplicateHolds + " accounts.");
			}
			else
			{
				Console.WriteLine("No accounts had duplicate holds.");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}