using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0039_Remove_MvbaOwner_from_all_Accounts : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0039_Remove_MvbaOwner_from_all_Accounts(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

            var numAccountsAffected = 0;

			List<EnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session
					.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
					.Where(x => x.HasMvbaOwner);
				accounts = session
					.GetAllFrom(query)
					.ToList();
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{

				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));

				foreach (var account in accounts)
                {
                    account.MvbaOwner = null;
					numAccountsAffected++;

					session.Store(account);
				}
				session.SaveChanges("remove MvbaOwner from all accounts");
			}

			if (numAccountsAffected > 0)
			{
				Console.WriteLine("Removed MvbaOwners from " + numAccountsAffected + " accounts.");
			}
			else
			{
				Console.WriteLine("No accounts had MvbaOwners.");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}