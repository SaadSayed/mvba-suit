using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0032_Bell_CAD_CauseNumber_Conversion : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0032_Bell_CAD_CauseNumber_Conversion(
			IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

            const string jurisdictionKey = "L014";

			UpdateRavenDbAccounts(jurisdictionKey);

			Console.WriteLine(GetType().Name + " ends...");
		}

		private void UpdateRavenDbAccounts(string jurisdictionKey)
		{
			var numCauseNumbersChanged = 0;

			List<EnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session
					.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
					.Where(x => x.JurisdictionKey == jurisdictionKey);
				accounts = session
					.GetAllFrom(query)
					.Where(x=>!string.IsNullOrEmpty(x.GetSuitCauseNumber()))
					.Where(x => Regex.IsMatch(x.GetSuitCauseNumber(), "\\d{3},\\d{3}\\-[CB]"))
					.ToList();
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(10), throwOnTimeout: false);
				foreach (var account in accounts)
				{
					var causeNumber = account.GetSuitCauseNumber();
					if (causeNumber != account.MvbaSuitCauseNumber)
					{
						continue; // only change the ones we control
					}
					var newCauseNumber = causeNumber.Substring(0, 3) + causeNumber.Substring(4, 3);
					account.SetSuitCauseNumber(newCauseNumber, InformationSource.MVBA);
					numCauseNumbersChanged++;

					session.Store(account);
				}

				session.SaveChanges("perform Bell CAD cause number conversion");
			}

			Console.WriteLine("Num accounts matching pattern in RavenDb: " + accounts.Count);
			Console.WriteLine("Num accounts where cause number was changed: " + numCauseNumbersChanged);
			Console.WriteLine("Num accounts unchanged: " + (accounts.Count - numCauseNumbersChanged));
		}
    }
}