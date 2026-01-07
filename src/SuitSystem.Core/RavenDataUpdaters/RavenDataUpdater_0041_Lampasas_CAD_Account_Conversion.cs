using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0041_Lampasas_CAD_Account_Conversion : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0041_Lampasas_CAD_Account_Conversion(
			IRavenDbRepository ravenDbRepository,
			IRepository repository,
			IMediator mediator)
		{
			_ravenDbRepository = ravenDbRepository;
			_repository = repository;
			_mediator = mediator;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			const string jurisdictionKey = "L141AD";

			var newAccountNumbers = LoadNewAccountNumbers();

			UpdateSuitAccounts(jurisdictionKey, newAccountNumbers);
			UpdateBankruptcyAccounts(jurisdictionKey, newAccountNumbers);
			UpdateRavenDbAccounts(jurisdictionKey, newAccountNumbers);

			Console.WriteLine(GetType().Name + " ends...");
		}

		private void UpdateRavenDbAccounts(string jurisdictionKey, IDictionary<string, AccountInfo> newAccountNumbers)
		{
			var numAccountCollisions = 0;
			var numAccountsNotFound = 0;
			var numAccountsNotChanged = 0;
			var numMatchedAccountsUnchanged = 0;
			var numMatchedAccountsChanged = 0;
			var numAccountsOnlyGeoChanged = 0;
			var numMatchedAccountsOnlyGeoChanged = 0;
			var numAccountNumbersChanged = 0;
			var numUnmatchedAccountsChanged = 0;
			var numUnmatchedAccountsNotChanged = 0;

			List<EnterprisePropertyAccount> accounts;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session
					.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
					.Where(x => x.JurisdictionKey == jurisdictionKey)
					.OrderBy(x => x.AccountNumber);
				accounts = session
					.GetAllFrom(query)
					.ToList();
			}

			var existingAccountNumbers = accounts
				.Select(x => new AccountInfo { AccountNumber = x.AccountNumber, GeoNumber = x.GeoNumber })
				.ToDictionary(x => x.AccountNumber);

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
				foreach (var account in accounts)
				{
					var updatedAccountNumber = GetUpdatedAccountNumber(account.AccountNumber);

					if (updatedAccountNumber.NewAccountNumber != account.AccountNumber && existingAccountNumbers.TryGetValue(updatedAccountNumber.NewAccountNumber, out var existingAccount))
					{
						numAccountCollisions++;
						if (numAccountCollisions <= 25)
						{
							Console.Error.WriteLine($"Account Number Collision: There is already an account in RavenDB with that account number {existingAccount.AccountNumber}");
						}

						continue;
					}

					if (!newAccountNumbers.TryGetValue(updatedAccountNumber.NewAccountNumber, out var newAccount))
					{
						numAccountsNotFound++;
						// when an account is not in the dataload we're using for migration
						// Aeridy wants us to update the account number
						// according to the pattern in the dataload anyway.

						// account number changed which changes the ravendb key
						// so we have to remove the old one and then save the new one

						if (account.AccountNumber == updatedAccountNumber.NewAccountNumber)
						{
							numUnmatchedAccountsNotChanged++;
							continue;
						}

						session.Delete<EnterprisePropertyAccount>(account.Id);

						account.AccountNumber = updatedAccountNumber.NewAccountNumber;
						session.Store(account, account.Id);
						numUnmatchedAccountsChanged++;
						numAccountNumbersChanged++;
						continue;
					}

					if (newAccount.AccountNumber == account.AccountNumber)
					{
						if (newAccount.GeoNumber == account.GeoNumber)
						{
							numAccountsNotChanged++;
							numMatchedAccountsUnchanged++;
							continue; //no change
						}

						numAccountsOnlyGeoChanged++;
						numMatchedAccountsOnlyGeoChanged++;
						account.GeoNumber = newAccount.GeoNumber;
						session.Store(account);
						continue;
					}

					// account number changed which changes the ravendb key
					// so we have to remove the old one and then save the new one

					session.Delete<EnterprisePropertyAccount>(account.Id);

					account.AccountNumber = newAccount.AccountNumber;
					account.GeoNumber = newAccount.GeoNumber;
					numAccountNumbersChanged++;
					numMatchedAccountsChanged++;
					session.Store(account);
				}

				session.SaveChanges("perform Comstock ISD account number conversion");
			}

			Console.Error.WriteLine($"Num account with account number collisions: {numAccountCollisions}");
			Console.WriteLine($"Num accounts not found in RavenDb: {numAccountsNotFound}");
			Console.WriteLine($"Num matched accounts changed in RavenDB: {numMatchedAccountsChanged}");
			Console.WriteLine($"Num matched accounts not changed in RavenDb: {numMatchedAccountsUnchanged}");
			Console.WriteLine($"Num matched accounts where only geo number changed in RavenDB: {numMatchedAccountsOnlyGeoChanged}");
			Console.WriteLine($"Num unmatched accounts changed in RavenDB: {numUnmatchedAccountsChanged}");
			Console.WriteLine($"Num unmatched accounts not changed in RavenDB: {numUnmatchedAccountsNotChanged}");
			Console.WriteLine($"Num accounts not changed in RavenDB {numAccountsNotChanged}");
			Console.WriteLine($"Num accounts where account number changed in RavenDB: {numAccountNumbersChanged}");
			Console.WriteLine($"Num accounts where only geo number changed in RavenDB {numAccountsOnlyGeoChanged}");
		}


		private static List<string> LoadAccountsToIgnore()
		{
			var accountsToNotChange = AccountsToIgnore
				.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(x => x)
				.ToList();

			return accountsToNotChange;
		}

		private static IDictionary<string, ManualAccountNumberMap> LoadAccountsMappedManually()
		{
			var manualAccountNumberMap = AccountsManuallyMapped
				.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(x =>
				{
					var parts = x.Split(',');
					return new ManualAccountNumberMap { OldAccountNumber = parts[0].Trim(), NewAccountNumber = parts[1].Trim() };
				})
				.ToDictionary(x => x.OldAccountNumber);

			return manualAccountNumberMap;
		}

		private static IDictionary<string, AccountInfo> LoadNewAccountNumbers()
		{
			var accountInfos = NewAccountNumbers
				.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(x =>
				{
					var parts = x.Split(',');
					return new AccountInfo { AccountNumber = parts[0].Trim(), GeoNumber = parts[1].Trim() };
				})
				.ToDictionary(x => x.AccountNumber);
			return accountInfos;
		}

		private void UpdateBankruptcyAccounts(string jurisdictionKey, IDictionary<string, AccountInfo> newAccountNumbers)
		{
			var numAccountsNotFound = 0;
			var numAccountsUnchanged = 0;
			var numAccountsOnlyGeoChanged = 0;
			var numAccountNumbersChanged = 0;
			var numMatchedAccountNumbersChanged = 0;
			var numUnmatchedAccountNumbersChanged = 0;
			var numTractAccountNumbersChanged = 0;
			var numTractAccountNumbersThatCouldNotBeChanged = 0;

			var bankruptcyAccounts = _repository
				.ExecuteRawSqlQuery(new BankruptcyAccountsInJurisdictionRawSqlQuery(jurisdictionKey))
				.Select(x => new AccountInfo
				{
					Id = int.Parse(x[nameof(AccountInfo.Id)]),
					AccountNumber = x[nameof(AccountInfo.AccountNumber)],
					GeoNumber = x[nameof(AccountInfo.GeoNumber)]
				})
				.ToList();

			foreach (var bankruptcyAccount in bankruptcyAccounts)
			{
				var propertyAccount = _mediator.GetBankruptcyPropertyAccount(bankruptcyAccount.Id);
				var updatedAccountNumber = GetUpdatedAccountNumber(bankruptcyAccount.AccountNumber);
				if (!newAccountNumbers.TryGetValue(updatedAccountNumber.NewAccountNumber, out var newAccount))
				{
					numAccountsNotFound++;
					propertyAccount.MigrationStatus = "Account Number not found in new accounts";

					if (propertyAccount.AccountNumber == updatedAccountNumber.NewAccountNumber)
					{
						propertyAccount.MigrationStatus += " - account unchanged";
						if (!string.IsNullOrEmpty(updatedAccountNumber.ConversionMethod))
						{
							propertyAccount.MigrationStatus += $" - {updatedAccountNumber.ConversionMethod}";
						}

						_mediator.SaveToSqlServer(propertyAccount);
						numAccountsUnchanged++;
						continue;
					}

					// when a suit/bankruptcy account is not in the dataload we're using for migration
					// Aeridy wants us to update the suit/bankruptcy account number, tract account number,
					// and ravendb link according to the pattern in the dataload anyway.
					propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
					propertyAccount.AccountNumber = updatedAccountNumber.NewAccountNumber;

					propertyAccount.MigrationStatus += $" - {updatedAccountNumber.ConversionMethod}";

					// Only update the link to the EnterprisePropertyAccount if one already exists.
					if (!(propertyAccount.EnterprisePropertyAccountId is null))
					{
						propertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, propertyAccount.AccountNumber);
					}

					if (UpdateBankruptcyTract(propertyAccount))
					{
						numTractAccountNumbersChanged++;
						propertyAccount.MigrationStatus += " - updated Tract AccountNumber";
					}
					else
					{
						numTractAccountNumbersThatCouldNotBeChanged++;
						propertyAccount.MigrationStatus += " - could not update Tract AccountNumber";
						if (numTractAccountNumbersThatCouldNotBeChanged <= 25)
						{
							Console.Error.WriteLine($"Bankruptcy Tract not updated. The bankruptcy account number is not in the bankruptcy tract account number:  {propertyAccount.AccountNumber}");
						}
					}

					numUnmatchedAccountNumbersChanged++;
					_mediator.SaveToSqlServer(propertyAccount);
					continue;
				}

				propertyAccount.MigrationStatus = "Account Number found in new accounts";

				if (propertyAccount.AccountNumber == newAccount.AccountNumber)
				{
					if (propertyAccount.GeoNumber == newAccount.GeoNumber)
					{
						numAccountsUnchanged++;
						propertyAccount.MigrationStatus += " - not changed";
					}
					else
					{
						propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;
						numAccountsOnlyGeoChanged++;
						propertyAccount.MigrationStatus += " - only Geo Number changed";
					}

					numMatchedAccountNumbersChanged++;
					_mediator.SaveToSqlServer(propertyAccount);
					continue;
				}

				propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
				propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;

				propertyAccount.AccountNumber = newAccount.AccountNumber;
				propertyAccount.GeoNumber = newAccount.GeoNumber;

				// Only update the link to the EnterprisePropertyAccount if one already exists.
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					propertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, propertyAccount.AccountNumber);
				}

				propertyAccount.MigrationStatus += $" - {updatedAccountNumber.ConversionMethod}";

				if (UpdateBankruptcyTract(propertyAccount))
				{
					numTractAccountNumbersChanged++;
					propertyAccount.MigrationStatus += " - updated Tract AccountNumber";
				}
				else
				{
					numTractAccountNumbersThatCouldNotBeChanged++;
					propertyAccount.MigrationStatus += " - could not update Tract AccountNumber";
					if (numTractAccountNumbersThatCouldNotBeChanged <= 25)
					{
						Console.Error.WriteLine($"Bankruptcy Tract not updated. The bankruptcy account number is not in the bankruptcy tract account number:  {propertyAccount.AccountNumber}");
					}
				}

				numMatchedAccountNumbersChanged++;
				numAccountNumbersChanged++;
				_mediator.SaveToSqlServer(propertyAccount);
			}

			Console.WriteLine($"Num client accounts not found in bankruptcies: {numAccountsNotFound}");
			Console.WriteLine($"Num bankruptcy accounts unchanged: {numAccountsUnchanged}");
			Console.WriteLine($"Num bankruptcy accounts where only geo number changed: {numAccountsOnlyGeoChanged}");
			Console.WriteLine($"Num bankruptcy accounts where account number changed: {numAccountNumbersChanged}");
			Console.WriteLine($"Num matched bankruptcy accounts where account number changed: {numMatchedAccountNumbersChanged}");
			Console.WriteLine($"Num unmatched bankruptcy accounts where the account number changed: {numUnmatchedAccountNumbersChanged}");
			Console.WriteLine($"Num bankruptcy Tract account numbers updated: {numTractAccountNumbersChanged}");
			Console.Error.WriteLine($"Num bankruptcy Tract account numbers that could not be updated: {numTractAccountNumbersThatCouldNotBeChanged}");
			Console.WriteLine();
		}

		private static UpdatedAccountNumber GetUpdatedAccountNumber(string accountNumber)
		{
			var updatedAccountNumber = new UpdatedAccountNumber();
			var accountsToIgnore = LoadAccountsToIgnore();
			if (accountsToIgnore.Contains(accountNumber))
			{
				updatedAccountNumber.NewAccountNumber = accountNumber;
				updatedAccountNumber.ConversionMethod = "account in ignore list, not changed";
				return updatedAccountNumber;
			}

			var accountsMappedManually = LoadAccountsMappedManually();
			if (accountsMappedManually.TryGetValue(accountNumber, out var manualAccountMap))
			{
				updatedAccountNumber.NewAccountNumber = manualAccountMap.NewAccountNumber;
				updatedAccountNumber.ConversionMethod = "account manually mapped";
				return updatedAccountNumber;
			}

			var paddedAccountLength = 12;
			if (accountNumber.Length >= paddedAccountLength)
			{
				updatedAccountNumber.NewAccountNumber = accountNumber;
				updatedAccountNumber.ConversionMethod = $"account already has {paddedAccountLength} or more characters, not changed";
				return updatedAccountNumber;
			}

			updatedAccountNumber.NewAccountNumber = accountNumber.PadLeft(12, '0');
			updatedAccountNumber.ConversionMethod = $"account number padded with leading zeros to {paddedAccountLength} digits";
			
			return updatedAccountNumber;
		}

		private void UpdateSuitAccounts(string jurisdictionKey, IDictionary<string, AccountInfo> newAccountNumbers)
		{
			var numAccountsNotFound = 0;
			var numAccountsUnchanged = 0;
			var numAccountsOnlyGeoChanged = 0;
			var numAccountNumbersChanged = 0;
			var numMatchedAccountNumbersChanged = 0;
			var numUnmatchedAccountNumbersChanged = 0;
			var numTractAccountNumbersChanged = 0;
			var numTractAccountNumbersThatCouldNotBeChanged = 0;

			var suitAccounts = _repository
				.ExecuteRawSqlQuery(new SuitAccountsInJurisdictionRawSqlQuery(jurisdictionKey))
				.Select(x => new AccountInfo
				{
					Id = int.Parse(x[nameof(AccountInfo.Id)]),
					AccountNumber = x[nameof(AccountInfo.AccountNumber)],
					GeoNumber = x[nameof(AccountInfo.GeoNumber)]
				})
				.ToList();

			foreach (var suitAccountInfo in suitAccounts)
			{
				var propertyAccount = _mediator.GetTractPropertyAccount(suitAccountInfo.Id);
				var updatedAccountNumber = GetUpdatedAccountNumber(suitAccountInfo.AccountNumber);
				if (!newAccountNumbers.TryGetValue(updatedAccountNumber.NewAccountNumber, out var newAccount))
				{
					numAccountsNotFound++;
					propertyAccount.MigrationStatus = "Account Number not found in new accounts";

					if (propertyAccount.AccountNumber == updatedAccountNumber.NewAccountNumber)
					{
						propertyAccount.MigrationStatus += " - account unchanged";
						if (!string.IsNullOrEmpty(updatedAccountNumber.ConversionMethod))
						{
							propertyAccount.MigrationStatus += $" - {updatedAccountNumber.ConversionMethod}";
						}

						_mediator.SaveToSqlServer(propertyAccount);
						numAccountsUnchanged++;
						continue;
					}

					// when a suit/bankruptcy account is not in the dataload we're using for migration
					// Aeridy wants us to update the suit/bankruptcy account number, tract account number,
					// and ravendb link according to the pattern in the dataload anyway.
					propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
					propertyAccount.AccountNumber = updatedAccountNumber.NewAccountNumber;
					propertyAccount.MigrationStatus += $" - {updatedAccountNumber.ConversionMethod}";
					
					// Only update the link to the EnterprisePropertyAccount if one already exists.
					if (!(propertyAccount.EnterprisePropertyAccountId is null))
					{
						propertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, propertyAccount.AccountNumber);
					}

					if (UpdateSuitTract(propertyAccount))
					{
						numTractAccountNumbersChanged++;
						propertyAccount.MigrationStatus += " - updated Tract AccountNumber";
					}
					else
					{
						numTractAccountNumbersThatCouldNotBeChanged++;
						propertyAccount.MigrationStatus += " - could not update Tract AccountNumber";
						if (numTractAccountNumbersThatCouldNotBeChanged <= 25)
						{
							Console.Error.WriteLine($"Suit tract not updated. The property account number is not in the tract account number:  {propertyAccount.AccountNumber}");
						}
					}

					numUnmatchedAccountNumbersChanged++;
					_mediator.SaveToSqlServer(propertyAccount);
					continue;
				}

				propertyAccount.MigrationStatus = "Account Number found in new accounts";

				if (propertyAccount.AccountNumber == newAccount.AccountNumber)
				{
					if (propertyAccount.GeoNumber == newAccount.GeoNumber)
					{
						numAccountsUnchanged++;
						propertyAccount.MigrationStatus += " - not changed";
					}
					else
					{
						propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;
						numAccountsOnlyGeoChanged++;
						propertyAccount.MigrationStatus += " - only Geo Number changed";
					}

					numMatchedAccountNumbersChanged++;
					_mediator.SaveToSqlServer(propertyAccount);
					continue;
				}

				propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
				propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;

				propertyAccount.AccountNumber = newAccount.AccountNumber;
				propertyAccount.GeoNumber = newAccount.GeoNumber;
				
				// Only update the link to the EnterprisePropertyAccount if one already exists.
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					propertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, propertyAccount.AccountNumber);
				}

				propertyAccount.MigrationStatus += $" - {updatedAccountNumber.ConversionMethod}";

				if (UpdateSuitTract(propertyAccount))
				{
					numTractAccountNumbersChanged++;
					propertyAccount.MigrationStatus += " - updated Tract AccountNumber";
				}
				else
				{
					numTractAccountNumbersThatCouldNotBeChanged++;
					propertyAccount.MigrationStatus += " - could not update Tract AccountNumber";
					if (numTractAccountNumbersThatCouldNotBeChanged <= 25)
					{
						Console.Error.WriteLine($"Suit tract not updated. The property account number is not in the tract account number:  {propertyAccount.AccountNumber}");
					}
				}

				numMatchedAccountNumbersChanged++;
				numAccountNumbersChanged++;
				_mediator.SaveToSqlServer(propertyAccount);
			}

			Console.WriteLine($"Num client accounts not found in suits: {numAccountsNotFound}");
			Console.WriteLine($"Num suit accounts unchanged: {numAccountsUnchanged}");
			Console.WriteLine($"Num suit accounts where only geo number changed: {numAccountsOnlyGeoChanged}");
			Console.WriteLine($"Num suit accounts where account number changed: {numAccountNumbersChanged}");
			Console.WriteLine($"Num matched suit accounts where account number changed: {numMatchedAccountNumbersChanged}");
			Console.WriteLine($"Num unmatched suits where the account number changed: {numUnmatchedAccountNumbersChanged}");
			Console.WriteLine($"Num suit Tract account numbers updated: {numTractAccountNumbersChanged}");
			Console.Error.WriteLine($"Num suit Tract account numbers that could not be updated: {numTractAccountNumbersThatCouldNotBeChanged}");
			Console.WriteLine();
		}

		private bool UpdateBankruptcyTract(BankruptcyPropertyAccount propertyAccount)
		{
			var tract = propertyAccount.BankruptcyTract;
			var parts = tract.AccountNumber.Split('/');
			var updatedOldAccountNumber = GetUpdatedAccountNumber(propertyAccount.OldAccountNumber);
			var key = parts.FirstOrDefault(x => GetUpdatedAccountNumber(x).NewAccountNumber == updatedOldAccountNumber.NewAccountNumber);
			if (key is null)
			{
				// old number is not in the tract account number
				return false;
			}

			var idx = parts.IndexOf(key);
			if (idx == -1)
			{
				// old number is not in the tract account number
				return false;
			}

			parts[idx] = GetUpdatedAccountNumber(propertyAccount.AccountNumber).NewAccountNumber;
			tract.AccountNumber = parts.Join("/");
			_mediator.SaveToSqlServer(tract);

			// successfully updated
			return true;
		}

		private bool UpdateSuitTract(TractPropertyAccount propertyAccount)
		{
			var tract = propertyAccount.Tract;
			var parts = tract.AccountNumber.Split('/');
			var updatedOldAccountNumber = GetUpdatedAccountNumber(propertyAccount.OldAccountNumber);
			var key = parts.FirstOrDefault(x => GetUpdatedAccountNumber(x).NewAccountNumber == updatedOldAccountNumber.NewAccountNumber);
			if (key is null)
			{
				// old number is not in the tract account number
				return false;
			}

			var idx = parts.IndexOf(key);
			if (idx == -1)
			{
				// old number is not in the tract account number
				return false;
			}

			parts[idx] = GetUpdatedAccountNumber(propertyAccount.AccountNumber).NewAccountNumber;
			tract.AccountNumber = parts.Join("/");
			_mediator.SaveToSqlServer(tract);

			// successfully updated
			return true;
		}

		private class AccountInfo
		{
			public int Id { get; set; }
			public string AccountNumber { get; set; }
			public string GeoNumber { get; set; }
		}

		private class ManualAccountNumberMap
		{
			public string OldAccountNumber { get; set; }
			public string NewAccountNumber { get; set; }
		}

		private class UpdatedAccountNumber
		{
			public string NewAccountNumber { get; set; }
			public string ConversionMethod { get; set; }
		}

		private const string AccountsToIgnore = @"1269
2258
2259
2783
2800
2975
3017
3579
3617
4228
4374
7157
7161
7312
7335
8381
8753
8982
11062
11533
12010
12298
12353
12382
12592
13622
14241
14317
14318
14723
14725
15014
15062
15123
15578
15790
18836
19225
19967
20469
22110
151134
151785
10059051
10059054
10059320
10060489
10113458
110045417";


		private const string AccountsManuallyMapped = @"15,000000030000
105,000000030004
215,000000030012
718,000000030019
730,000000030021
1521,000000030036
1906,000000030053
2902,000000030079
4421,000000030114
4861,000000030119
4936,000000030123
5735,000000030136
5738,000000030138
6267,000000030145
7820,000000030177
8464,000000030194
9476,000000030226
10888,000000030257
11662,000000030283
11665,000000030285
11666,000000030287
11908,000000030300
11909,000000030302
12118,000000030309
12138,000000030310
12370,000000030319
13662,000000030354
13787,000000030355
14983,000000030392
15002,000000030001
15051,000000030398
17576,000000017576
17577,000000017577
20406,000000030463
59001,000000000059
135001,000000000135
150954,000000030489
151083,000000030497
151466,000000030520
151467,000000030543
151468,000000030566
151469,000000030589
151470,000000030612
151471,000000030635
154578,000000030658
155948,000000030662
215002,000000030013
609001,000000000609
718002,000000030020
730002,000000030022
1269001,000000001269
1878001,000000001878
2258001,000000002258
2259001,000000002259
2783001,000000002783
2800001,000000002800
2902002,000000030080
2975001,000000002975
3017001,000000003017
3579001,000000003579
3617001,000000003617
4228001,000000004228
4374001,000000004374
4380001,000000004380
4382001,000000004382
4383001,000000004383
4421002,000000030116
4936004,000000030126
4955001,000000004955
4956001,000000004956
5028001,000000005028
5563001,000000005563
5567001,000000005567
5735002,000000030135
5738002,000000030137
6267002,000000030146
6594001,000000006594
6595001,000000006595
6933001,000000006933
6968001,000000006968
6992002,000000030158
7157001,000000007157
7161001,000000007161
7188001,000000007188
7312001,000000007312
7335001,000000007335
8000001,000000008000
8306001,000000008306
8381001,000000008381
8753001,000000008753
8982001,000000008982
9476002,000000030227
10888002,000000030258
11062001,000000011062
11533001,000000011533
11537001,000000011537
12010001,000000012010
12298001,000000012298
12353001,000000012353
12382001,000000012382
12537001,000000012537
12538001,000000012538
12592001,000000012592
13622001,000000013622
14241001,000000014241
14309001,000000014309
14317001,000000014317
14318001,000000014318
14628001,000000030383
14723001,000000014723
14725001,000000014725
15014001,000000015014
15062001,000000015062
15123001,000000015123
15578001,000000015578
15790001,000000015790
18543001,000000018543
18836001,000000018836
19225001,000000019225
19967001,000000019967
20469001,000000020469
21217001,000000021217
21255001,000000021255
22110001,000000022110
100265001,000000100265
111061001,000000111061
120000162,000120000162
151134001,000000151134
151466009,000000030516
151466010,000000030517
151466013,000000030511
151466016,000000030509
151466021,000000030506
151466022,000000030507
151466023,000000030508
151467009,000000030539
151467010,000000030540
151467013,000000030534
151467016,000000030532
151467021,000000030529
151467022,000000030530
151467023,000000030531
151468009,000000030562
151468010,000000030563
151468013,000000030557
151468016,000000030555
151468021,000000030552
151468022,000000030553
151468023,000000030554
151469009,000000030585
151469010,000000030586
151469013,000000030580
151469016,000000030578
151469021,000000030575
151469022,000000030576
151469023,000000030577
151470009,000000030608
151470010,000000030609
151470013,000000030603
151470016,000000030601
151470021,000000030598
151470022,000000030599
151470023,000000030600
151471009,000000030631
151471010,000000030632
151471013,000000030626
151471016,000000030624
151471021,000000030621
151471022,000000030622
151471023,000000030623
151785001,000000151785
152202001,000000152202
152778001,000000152778
152825001,000000152825
154578002,000000030659
154904001,000000154904
155948002,000000030663
155948003,000000030664
10000068001,000010000068
10000447001,000010000447
10047639001,000010047639
10053155001,000010053155
10053310001,000010053310
10054673001,000010054673
10058184001,000010058184
10058442001,000010058442
10058459001,000010058459
10059051001,000010059051
10059054001,000010059054
10059320001,000010059320
10059677001,000010059677
10059952001,000010059952
10060472001,000010060472
10060489001,000010060489
10113458001,000010113458
10116530001,000010116530
10116761001,000010116761
10116766001,000010116766
10116914001,000010116914
110045417001,000110045417
120000114001,000120000114
120000370001,000120000370";

		private const string NewAccountNumbers = @"000000000015,10010-009-010-00
000000000017,10010-010-003-00
000000000020,10010-010-007-00
000000000025,10010-010-012-00
000000000032,10010-012-001-00
000000000037,10010-012-008-00
000000000041,10010-014-000-10
000000000052,10010-018-001-00
000000000057,10020-027-003-00
000000000059,10020-027-006-10
000000000060,10020-027-006-20
000000000068,10020-028-005-20
000000000075,10020-028-011-30
000000000084,10020-029-010-21
000000000098,10020-031-007-10
000000000099,10020-031-007-20
000000000113,10020-033-004-00
000000000116,10020-033-007-20
000000000126,10020-034-011-10
000000000134,10020-035-009-00
000000000135,10020-035-010-00
000000000187,10020-042-003-00
000000000198,10020-043-003-00
000000000263,10020-052-006-00
000000000290,10020-058-007-00
000000000341,10040-000-011-00
000000000348,10040-000-019-00
000000000352,10040-000-023-00
000000000355,10040-000-026-00
000000000387,10050-003-007-00
000000000397,10050-004-005-00
000000000399,10050-004-007-00
000000000418,10050-006-007-00
000000000436,10060-001-001-10
000000000437,10060-001-001-20
000000000439,10060-001-002-10
000000000447,10060-001-006-20
000000000449,10060-002-001-00
000000000452,10060-002-002-20
000000000454,10060-002-005-00
000000000460,10060-003-001-20
000000000461,10060-003-002-10
000000000468,10060-005-001-00
000000000469,10060-005-001-01
000000000493,10060-008-002-20
000000000498,10060-008-006-20
000000000506,10060-009-006-10
000000000511,10060-009-014-00
000000000549,10070-002-005-00
000000000556,10080-000-006-00
000000000586,10090-002-010-00
000000000595,10100-003-003-00
000000000597,10100-003-007-00
000000000600,10100-004-003-10
000000000606,10100-008-001-00
000000000609,10100-008-005-00
000000000633,10100-016-004-00
000000000636,10100-017-006-00
000000000638,10100-017-007-10
000000000641,10100-017-012-00
000000000651,10100-021-001-00
000000000655,10100-022-004-00
000000000656,10100-023-000-10
000000000660,10100-024-007-00
000000000669,10100-025-011-00
000000000673,10100-026-003-00
000000000674,10100-026-005-00
000000000676,10100-026-005-50
000000000677,10100-026-006-00
000000000685,10100-031-011-00
000000000686,10100-031-013-00
000000000691,10100-033-011-00
000000000696,10100-037-018-00
000000000708,10100-042-003-00
000000000740,10100-046-014-00
000000000760,10110-007-000-42
000000000767,10110-008-005-00
000000000780,10110-022-000-11
000000000781,10110-022-000-20
000000000795,10120-003-001-00
000000000838,10140-001-012-00
000000000842,10140-001-016-00
000000000847,10140-002-005-00
000000000912,10150-002-015-00
000000000914,10150-002-017-00
000000000928,10150-003-007-00
000000000939,10150-004-002-00
000000000945,10150-004-008-00
000000000948,10150-004-011-00
000000000949,10150-004-012-00
000000001007,10152-000-006-10
000000001088,10170-001-014-00
000000001095,10170-001-022-00
000000001129,10180-002-005-10
000000001191,10180-012-002-20
000000001262,10180-023-003-00
000000001269,10180-024-003-00
000000001283,10180-026-007-00
000000001316,10180-031-002-00
000000001329,10180-033-007-10
000000001343,10180-035-005-00
000000001359,10180-037-007-00
000000001373,10180-039-006-00
000000001384,10180-041-002-10
000000001387,10180-042-003-00
000000001390,10180-043-003-10
000000001399,10180-044-007-20
000000001413,10180-047-001-00
000000001424,10180-047-008-10
000000001438,10180-050-001-10
000000001446,10180-051-001-10
000000001452,10180-052-001-10
000000001479,10180-056-003-00
000000001486,10180-056-010-00
000000001488,10180-057-005-00
000000001492,10180-058-007-00
000000001493,10180-058-008-00
000000001513,10180-063-007-10
000000001514,10180-063-007-20
000000001531,10180-066-002-00
000000001538,10180-067-005-00
000000001539,10180-067-007-00
000000001542,10180-068-005-10
000000001549,10180-069-005-10
000000001565,10180-072-004-00
000000001576,10180-074-001-00
000000001582,10180-075-003-00
000000001584,10180-075-005-10
000000001591,10180-077-005-10
000000001594,10180-078-001-00
000000001595,10180-078-004-00
000000001606,10180-080-001-00
000000001607,10180-080-002-00
000000001608,10180-080-008-00
000000001612,10180-081-000-50
000000001616,10180-082-006-00
000000001618,10180-082-008-00
000000001638,10180-086-001-00
000000001654,10180-089-001-00
000000001669,10180-092-007-10
000000001674,10180-093-005-00
000000001680,10180-094-007-00
000000001751,10180-107-007-00
000000001771,10180-110-006-00
000000001781,10180-112-001-00
000000001784,10180-112-004-00
000000001850,10190-004-001-00
000000001870,10190-006-005-00
000000001871,10190-006-005-10
000000001878,10190-007-007-00
000000001885,10190-008-004-10
000000001888,10190-008-008-00
000000001889,10190-008-009-00
000000001890,10190-008-010-00
000000001891,10190-008-011-00
000000001902,10190-010-003-00
000000001923,10190-013-001-00
000000001924,10190-013-002-00
000000001939,10190-014-006-00
000000001942,10190-015-001-00
000000001962,10195-000-012-00
000000001985,10210-001-005-00
000000001992,10210-001-012-00
000000001997,10210-001-017-00
000000002019,10220-005-006-00
000000002033,10220-010-008-00
000000002034,10220-010-009-00
000000002041,10220-011-008-00
000000002049,10220-013-003-10
000000002055,10220-014-007-00
000000002064,10220-015-010-00
000000002065,10220-015-012-00
000000002118,10232-001-003-00
000000002123,10232-001-008-00
000000002124,10232-002-001-00
000000002130,10240-000-002-10
000000002162,10240-007-008-00
000000002172,10240-011-007-10
000000002179,10240-012-002-00
000000002195,10240-013-007-10
000000002217,10240-016-006-10
000000002218,10240-016-006-20
000000002236,10240-017-008-20
000000002246,10240-020-002-00
000000002258,10240-022-007-10
000000002259,10240-022-007-20
000000002264,10240-023-007-00
000000002275,10240-026-004-10
000000002277,10240-026-005-10
000000002278,10240-026-006-10
000000002279,10240-026-006-20
000000002282,10250-001-001-00
000000002287,10250-001-007-00
000000002337,10260-021-001-00
000000002351,10260-022-010-00
000000002353,10260-023-002-00
000000002354,10260-023-004-00
000000002355,10260-023-005-00
000000002357,10260-023-007-10
000000002364,10260-024-007-00
000000002367,10260-025-001-20
000000002381,10260-044-001-00
000000002434,10300-001-004-00
000000002436,10300-001-006-00
000000002446,10300-001-016-00
000000002468,10300-002-014-00
000000002479,10300-003-002-00
000000002504,10300-004-009-00
000000002527,10310-001-000-40
000000002528,10310-001-000-50
000000002530,10310-002-001-00
000000002531,10310-002-002-00
000000002532,10310-002-003-00
000000002534,10310-002-005-00
000000002535,10310-002-007-00
000000002548,10320-000-006-00
000000002552,10320-000-010-00
000000002553,10320-000-011-00
000000002554,10320-000-012-00
000000002578,10320-000-042-00
000000002583,10325-000-005-00
000000002585,10325-000-007-00
000000002631,10330-001-018-00
000000002650,10330-001-037-00
000000002653,10330-001-040-00
000000002668,10330-002-001-00
000000002675,10330-002-008-00
000000002678,10330-002-011-00
000000002691,10330-002-024-00
000000002741,10330-004-019-00
000000002742,10330-004-020-00
000000002744,10330-004-022-00
000000002749,10340-001-002-00
000000002783,10340-003-010-00
000000002789,10340-004-004-00
000000002797,10340-004-012-00
000000002800,10340-004-015-00
000000002823,10340-004-041-00
000000002832,10340-005-009-00
000000002876,10360-003-007-00
000000002878,10360-003-010-00
000000002879,10360-003-011-00
000000002880,10360-003-012-00
000000002903,10370-005-001-10
000000002905,10370-005-004-00
000000002906,10370-005-006-00
000000002910,10370-006-003-00
000000002915,10370-007-001-00
000000002918,10370-008-002-00
000000002922,10380-000-002-00
000000002923,10380-000-003-00
000000002928,10380-000-008-00
000000002931,10900-000-003-00
000000002937,11000-001-002-00
000000002940,11000-001-009-00
000000002958,11000-001-028-00
000000002968,11000-002-002-00
000000002969,11000-002-003-00
000000002971,11000-002-006-00
000000002972,11000-002-007-00
000000002980,11000-002-015-00
000000002999,11000-002-034-00
000000003005,11001-001-006-00
000000003008,11001-001-009-00
000000003155,11015-001-000-80
000000003231,11017-012-000-00
000000003243,11017-016-000-10
000000003271,11017-031-000-10
000000003315,11019-005-007-00
000000003317,11019-006-001-00
000000003318,11019-006-002-00
000000003324,11019-007-004-00
000000003344,11020-001-002-00
000000003346,11020-001-004-00
000000003353,11020-002-011-00
000000003359,11020-004-012-00
000000003389,11023-010-018-00
000000003459,11027-002-019-00
000000003464,11027-003-002-00
000000003478,11027-004-010-00
000000003487,11028-001-004-00
000000003493,11028-002-004-00
000000003511,11029-001-016-00
000000003526,11029-101-002-00
000000003568,11029-202-003-00
000000003578,11029-203-005-00
000000003617,11030-001-013-00
000000003646,11030-003-005-10
000000003682,11030-004-004-00
000000003692,11031-005-003-00
000000003699,11031-005-008-20
000000003702,11031-005-010-00
000000003703,11031-005-011-00
000000003709,11031-005-016-00
000000003712,11031-006-003-00
000000003742,11031-006-022-30
000000003749,11032-007-001-10
000000003754,11032-007-005-00
000000003755,11032-007-006-00
000000003777,11032-008-008-00
000000003778,11032-008-008-10
000000003783,11032-008-010-10
000000003788,11032-008-013-00
000000003824,11033-000-004-10
000000003826,11033-000-004-30
000000003827,11033-000-004-31
000000003853,11046-003-000-80
000000003891,11048-003-003-00
000000003900,11048-003-012-00
000000004057,20570-010-000-16
000000004082,11055-003-036-00
000000004088,11055-003-042-00
000000004110,11057-000-005-00
000000004130,11058-000-008-00
000000004131,11058-000-009-00
000000004132,11058-000-010-00
000000004160,11059-000-023-00
000000004172,11059-000-034-00
000000004174,11059-000-036-00
000000004179,11059-000-041-00
000000004193,11059-100-055-00
000000004195,11059-100-057-00
000000004205,11059-100-067-00
000000004206,11059-100-068-00
000000004246,11060-000-016-00
000000004248,11060-000-018-00
000000004258,11060-000-024-00
000000004266,11060-000-030-00
000000004272,11060-000-034-10
000000004275,11060-000-036-10
000000004305,11063-000-001-00
000000004314,11063-000-009-00
000000004332,11063-000-021-10
000000004333,11063-000-021-20
000000004340,11063-000-027-00
000000004343,11063-000-029-00
000000004346,11063-000-032-00
000000004371,11065-012-000-10
000000004374,11067-001-000-00
000000004380,11068-000-001-00
000000004381,11068-000-002-00
000000004382,11068-000-003-00
000000004383,11068-000-004-00
000000004393,11070-000-005-30
000000004407,11070-000-017-10
000000004412,11070-000-022-10
000000004419,11070-000-025-11
000000004421,11070-000-027-00
000000004426,11070-000-032-00
000000004447,11070-000-051-00
000000004450,11070-000-053-00
000000004466,11070-000-065-00
000000004501,11070-000-095-00
000000004503,11070-000-096-10
000000004504,11070-000-097-00
000000004506,11070-000-099-00
000000004512,11070-000-105-00
000000004523,11070-001-001-10
000000004525,11070-001-001-30
000000004556,11072-000-031-00
000000004578,11076-000-011-00
000000004579,11076-000-012-00
000000004580,11076-000-013-00
000000004591,11077-001-010-00
000000004594,11077-001-013-00
000000004603,11078-001-000-21
000000004622,11078-007-004-10
000000004634,11078-008-003-00
000000004636,11078-008-004-00
000000004639,11078-008-007-00
000000004747,11080-000-001-11
000000004748,11080-000-002-00
000000004751,11080-000-003-10
000000004789,11083-000-011-00
000000004790,11083-000-012-00
000000004793,11083-000-015-00
000000004804,11085-000-006-00
000000004809,11085-000-010-00
000000004852,11087-000-028-00
000000004853,11087-000-029-00
000000004871,11088-003-003-00
000000004874,11089-000-001-00
000000004882,11090-000-005-10
000000004883,11090-000-006-10
000000004887,11090-000-010-00
000000004899,11090-000-020-00
000000004907,11090-000-028-00
000000004910,11090-000-029-20
000000004914,11090-000-032-00
000000004922,11090-000-038-00
000000004943,11090-000-052-70
000000004947,11090-000-055-00
000000004949,11091-000-004-10
000000004953,11091-000-008-00
000000004955,11091-000-009-10
000000004956,11091-000-010-00
000000004964,11091-000-017-00
000000004984,11091-000-036-00
000000004987,11091-000-039-00
000000004988,11091-000-040-10
000000005028,11093-000-032-00
000000005059,11095-005-000-00
000000005060,11095-005-000-10
000000005065,11096-002-000-00
000000005126,11100-000-021-00
000000005128,11100-000-023-00
000000005129,11100-000-024-00
000000005159,11100-000-041-00
000000005176,11100-000-049-00
000000005178,11100-000-050-10
000000005180,11100-000-051-00
000000005188,11100-000-054-20
000000005198,11100-000-058-10
000000005202,11101-001-018-00
000000005203,11101-001-019-00
000000005220,11101-004-004-00
000000005262,11101-008-004-00
000000005273,11102-001-011-00
000000005330,11102-005-017-00
000000005332,11102-005-019-00
000000005382,11104-000-093-00
000000005389,11104-000-100-00
000000005394,11104-000-105-00
000000005402,11104-000-113-00
000000005538,11110-000-005-00
000000005549,11110-000-014-00
000000005570,11110-000-029-00
000000005571,11110-000-030-00
000000005664,11114-002-010-00
000000005687,11115-000-026-00
000000005743,11117-000-008-10
000000005767,11120-002-002-00
000000005981,11125-000-022-00
000000005997,11125-000-037-00
000000006008,11125-000-047-00
000000006045,11130-007-001-00
000000006074,11132-003-018-00
000000006091,11133-000-024-00
000000006156,11140-000-006-00
000000006161,11140-000-010-00
000000006163,11140-000-011-00
000000006171,11140-000-017-10
000000006172,11140-000-018-00
000000006178,11140-000-023-00
000000006200,11150-001-011-10
000000006206,11150-001-017-00
000000006222,11150-006-001-00
000000006226,11151-001-003-00
000000006243,11152-000-003-00
000000006248,11152-000-008-00
000000006250,11152-000-010-00
000000006261,11160-000-004-20
000000006266,11160-000-005-40
000000006275,11160-000-007-00
000000006281,11160-000-009-00
000000006282,11160-000-009-10
000000006331,11160-000-032-00
000000006335,11160-000-036-00
000000006338,11160-000-037-10
000000006372,11160-000-063-20
000000006373,11160-000-063-30
000000006381,11160-000-066-10
000000006383,11160-000-066-30
000000006430,11160-000-092-00
000000006432,11160-000-093-00
000000006433,11160-000-093-10
000000006436,11160-000-095-00
000000006439,11160-000-097-10
000000006497,11160-000-222-20
000000006510,11160-000-232-00
000000006511,11160-000-233-00
000000006521,11160-000-247-00
000000006570,11180-000-016-00
000000006594,11180-000-027-00
000000006595,11180-000-027-01
000000006607,11180-000-030-20
000000006609,11180-000-031-20
000000006613,11180-000-033-20
000000006614,11180-000-033-30
000000006616,11180-000-034-20
000000006618,11180-000-035-00
000000006621,11180-000-035-20
000000006623,11180-000-036-00
000000006626,11180-000-036-20
000000006771,11200-001-005-00
000000006823,11210-003-010-00
000000006828,11220-000-003-00
000000006841,11220-000-018-00
000000006845,11220-000-022-00
000000006870,12170-000-023-00
000000006884,12170-000-037-00
000000006920,12170-000-073-00
000000006925,14000-001-001-00
000000006926,14000-001-004-00
000000006928,14000-002-003-00
000000006931,14000-002-008-00
000000006944,14000-007-002-00
000000006945,14000-008-001-00
000000006946,14000-009-001-00
000000006955,14000-012-001-00
000000006958,14000-012-010-00
000000006959,14000-012-012-00
000000006965,14000-016-005-00
000000006978,14000-020-001-00
000000006979,14000-020-003-00
000000006983,14000-022-002-00
000000006984,14000-023-001-00
000000006987,14000-023-007-00
000000006988,14000-023-009-00
000000006989,14000-023-011-00
000000006990,14000-023-012-00
000000006992,14000-024-004-00
000000006993,14000-024-010-00
000000006994,14000-024-011-00
000000006995,14000-024-012-00
000000006999,14000-026-001-00
000000007006,14000-027-001-00
000000007007,14000-027-002-00
000000007010,14000-027-010-00
000000007021,14000-030-015-00
000000007046,14020-017-000-00
000000007050,14050-001-002-00
000000007051,14050-001-003-00
000000007052,14050-002-001-00
000000007054,14050-002-006-00
000000007072,14050-008-010-00
000000007079,14050-010-006-00
000000007087,14070-003-011-00
000000007088,14070-003-013-00
000000007094,14070-004-017-00
000000007105,14070-007-005-00
000000007119,14070-012-004-00
000000007124,14070-014-001-00
000000007128,14070-014-007-00
000000007138,14070-016-005-00
000000007139,14070-016-008-00
000000007144,14070-019-001-00
000000007153,14070-021-005-00
000000007154,14070-021-010-00
000000007157,14070-022-002-00
000000007160,14070-023-003-00
000000007161,14070-023-003-10
000000007177,14070-031-002-50
000000007178,14070-031-003-50
000000007179,14070-031-004-00
000000007198,14070-042-001-00
000000007199,14070-042-003-00
000000007216,14070-044-007-00
000000007217,14070-044-009-00
000000007222,14070-044-013-10
000000007225,14070-044-017-00
000000007229,14070-045-006-00
000000007230,14070-045-006-10
000000007254,14070-047-010-50
000000007271,14070-051-001-00
000000007275,14070-052-003-00
000000007280,14070-053-006-00
000000007303,14070-057-002-00
000000007309,14070-060-001-00
000000007312,14070-060-004-00
000000007321,14070-062-004-00
000000007333,14070-064-004-00
000000007335,14070-064-006-00
000000007345,14070-068-004-00
000000007348,14070-069-002-00
000000007363,14070-074-001-00
000000007371,14072-000-003-00
000000007373,14072-000-005-00
000000007377,14072-000-009-00
000000007378,14072-000-010-00
000000007384,14072-000-016-00
000000007485,14090-007-001-00
000000007486,14090-008-001-00
000000007492,14100-001-006-00
000000007509,14130-015-000-00
000000007521,14150-001-002-00
000000007522,14150-001-003-00
000000007523,14150-001-005-00
000000007536,20001-030-000-20
000000007537,20001-030-000-21
000000007548,20001-030-000-61
000000007569,20002-070-000-00
000000007571,20002-070-000-20
000000007579,20002-080-000-22
000000007581,20002-080-030-00
000000007642,20002-830-000-00
000000007643,20002-840-000-00
000000007644,20002-840-000-10
000000007730,20006-100-000-00
000000007731,20006-100-000-10
000000007749,20007-060-000-11
000000007757,20008-010-000-00
000000007766,20012-010-000-00
000000007782,20016-050-000-00
000000007784,20016-050-000-20
000000007808,20024-100-000-00
000000007859,20030-080-000-00
000000007860,20030-080-000-10
000000007929,20037-020-000-10
000000007956,20038-150-000-00
000000007957,20038-160-000-00
000000007966,20040-040-000-00
000000007967,20040-040-000-10
000000007993,20042-030-000-10
000000007998,20042-060-000-00
000000008000,20042-090-000-00
000000008024,20042-200-000-20
000000008043,20042-260-000-00
000000008116,20042-702-000-00
000000008122,20042-706-000-10
000000008126,20042-707-000-00
000000008130,20042-711-000-00
000000008143,20042-721-000-10
000000008172,20042-742-000-00
000000008204,20042-764-000-00
000000008210,20042-769-000-00
000000008225,20042-775-000-00
000000008234,20042-782-000-00
000000008258,20042-800-000-00
000000008269,20042-811-000-00
000000008270,20042-812-000-00
000000008271,20042-813-000-00
000000008321,20046-070-000-00
000000008329,20047-040-000-20
000000008330,20047-040-000-30
000000008350,20052-010-000-00
000000008381,20056-062-000-10
000000008405,20058-020-000-00
000000008445,20069-040-000-00
000000008468,20084-030-000-00
000000008470,20087-020-000-00
000000008477,20089-020-000-00
000000008519,20104-040-000-10
000000008530,20107-020-000-00
000000008595,20110-170-100-25
000000008601,20110-190-000-20
000000008603,20110-190-000-81
000000008632,20110-340-000-10
000000008638,20111-060-000-00
000000008656,20111-163-000-50
000000008704,20114-010-020-00
000000008705,20114-010-020-10
000000008753,20121-040-000-60
000000008797,20126-040-000-50
000000008805,20126-110-000-00
000000008807,20126-130-000-00
000000008809,20126-150-000-00
000000008847,20132-010-000-00
000000008859,20132-040-000-10
000000008905,20137-050-000-00
000000008915,20140-010-000-00
000000008924,20143-010-000-10
000000008972,20153-030-000-00
000000008982,20156-020-000-11
000000008995,20160-050-000-00
000000009010,20160-160-000-00
000000009011,20160-170-000-00
000000009056,20162-020-000-10
000000009059,20162-040-000-00
000000009060,20162-040-000-10
000000009062,20162-060-000-00
000000009076,20165-090-000-00
000000009094,20167-010-000-00
000000009161,20174-020-000-20
000000009168,20175-010-000-00
000000009172,20177-010-000-00
000000009219,20182-030-000-30
000000009220,20182-030-000-31
000000009222,20182-050-000-00
000000009267,20183-030-000-00
000000009275,20183-050-000-00
000000009283,20183-080-000-10
000000009291,20183-140-000-00
000000009299,20183-160-000-10
000000009317,20183-220-000-00
000000009357,20185-060-000-00
000000009403,20185-310-000-00
000000009415,20187-030-000-10
000000009460,20193-060-000-00
000000009464,20193-100-000-20
000000009502,20200-060-000-10
000000009504,20200-060-000-20
000000009517,20202-010-000-10
000000009543,20212-010-000-20
000000009551,20212-011-003-10
000000009552,20212-011-003-11
000000009554,20212-012-000-00
000000009567,20212-040-000-10
000000009579,20212-060-000-00
000000009590,20212-100-000-10
000000009607,20215-061-000-00
000000009623,20221-010-000-00
000000009639,20228-010-000-00
000000009647,20228-040-000-20
000000009648,20228-040-000-21
000000009673,20229-070-000-00
000000009674,20230-010-000-00
000000009678,20230-030-000-10
000000009690,20230-050-000-21
000000009705,20231-040-005-00
000000009722,20234-010-000-00
000000009737,20236-030-000-00
000000009787,20251-010-000-00
000000009794,20252-030-000-10
000000009798,20252-030-000-60
000000009813,20255-010-000-00
000000009828,20260-020-000-10
000000009835,20261-040-000-00
000000009849,20264-050-000-10
000000009850,20264-050-000-11
000000009934,20282-020-000-00
000000009939,20285-010-000-00
000000010045,20295-080-000-00
000000010046,20295-090-000-00
000000010047,20295-090-000-10
000000010070,20296-080-000-00
000000010092,20298-080-000-10
000000010124,20299-020-000-10
000000010162,20303-020-000-00
000000010165,20305-010-000-00
000000010178,20310-030-000-30
000000010186,20310-050-000-00
000000010228,20318-040-000-00
000000010232,20319-020-000-00
000000010233,20319-020-000-10
000000010336,20323-300-000-00
000000010369,20330-040-000-00
000000010370,20330-050-000-00
000000010380,20331-030-000-00
000000010399,20336-050-000-00
000000010492,20352-010-000-00
000000010495,20353-010-000-00
000000010496,20353-020-000-00
000000010537,20364-010-000-05
000000010543,20364-040-000-00
000000010549,20364-080-000-00
000000010550,20364-080-000-10
000000010555,20364-130-000-00
000000010574,20364-270-000-50
000000010577,20364-290-000-00
000000010585,20366-020-000-10
000000010589,20377-010-000-05
000000010608,20381-020-000-00
000000010609,20381-020-000-10
000000010628,20385-010-000-42
000000010635,20385-010-001-00
000000010639,20385-010-120-00
000000010667,20389-030-000-00
000000010671,20391-010-000-00
000000010681,20393-010-000-00
000000010688,20398-010-000-00
000000010689,20398-010-000-10
000000010700,20406-010-000-00
000000010706,20408-030-000-10
000000010715,20409-040-000-10
000000010717,20409-050-000-11
000000010722,20409-050-000-50
000000010727,20409-060-000-00
000000010749,20412-090-000-00
000000010751,20412-110-000-00
000000010752,20412-120-000-00
000000010764,20412-220-000-00
000000010768,20412-260-000-00
000000010769,20412-270-000-00
000000010770,20412-280-000-00
000000010801,20415-010-000-00
000000010822,10004-000-003-00
000000010865,20419-053-000-00
000000010883,20419-068-000-00
000000010891,20419-075-000-00
000000010915,20419-094-000-00
000000010940,20419-114-000-00
000000010941,20419-115-000-00
000000010944,20419-120-000-00
000000010950,20419-125-000-00
000000010956,20419-132-000-00
000000010961,20419-135-000-00
000000010964,20419-137-000-10
000000010987,10181-000-002-00
000000010988,20419-145-000-20
000000010989,20419-146-000-00
000000010991,20419-148-000-00
000000010993,20419-150-000-00
000000011000,20419-155-000-00
000000011054,20419-206-000-00
000000011062,20419-212-000-30
000000011063,20419-212-000-31
000000011065,20419-212-000-50
000000011072,20419-222-000-10
000000011081,20419-233-000-00
000000011087,20419-247-000-00
000000011088,20419-247-000-10
000000011108,20419-500-000-00
000000011109,20419-500-000-10
000000011142,20429-070-000-00
000000011143,20429-070-000-10
000000011150,20429-200-020-00
000000011164,20430-090-000-00
000000011165,20430-090-000-10
000000011190,20439-020-000-20
000000011191,20439-020-000-50
000000011192,20439-020-000-60
000000011234,20441-060-000-20
000000011272,20441-101-000-10
000000011281,20441-140-000-00
000000011282,20441-140-000-10
000000011284,20441-140-000-30
000000011291,20443-020-000-00
000000011292,20443-020-000-10
000000011365,20456-160-000-00
000000011367,20456-180-000-00
000000011373,20456-230-000-10
000000011374,20456-230-000-20
000000011376,20456-240-000-00
000000011377,20456-250-000-00
000000011379,20456-270-000-00
000000011424,20474-030-000-10
000000011438,20474-065-000-20
000000011451,20474-120-000-00
000000011465,20474-210-000-00
000000011466,20474-210-000-10
000000011467,20474-210-000-20
000000011468,20474-210-000-21
000000011505,20476-100-000-00
000000011512,20476-150-000-00
000000011513,20476-160-000-00
000000011533,20477-060-000-00
000000011537,20477-060-000-40
000000011561,20482-030-000-60
000000011570,20483-050-000-00
000000011571,20483-050-000-10
000000011597,20485-040-000-50
000000011629,20486-080-000-00
000000011645,20489-010-000-10
000000011646,20489-020-000-00
000000011651,20491-010-000-10
000000011657,20491-030-000-00
000000011717,20519-030-000-10
000000011718,20519-030-000-20
000000011719,20519-030-000-30
000000011731,20521-020-000-00
000000011740,20521-080-000-00
000000011741,20521-080-000-10
000000011769,20521-150-000-30
000000011779,20521-180-000-00
000000011787,20521-200-000-10
000000011799,20522-030-000-20
000000011846,20523-170-000-00
000000011907,20528-020-000-00
000000011920,20529-030-000-20
000000011938,20529-180-000-00
000000011996,20534-120-000-00
000000012006,20534-150-000-40
000000012009,20534-170-000-10
000000012010,20534-170-000-20
000000012042,20534-240-000-20
000000012052,20534-280-000-00
000000012058,20534-300-000-10
000000012065,20534-320-000-40
000000012077,20534-350-000-10
000000012113,20539-010-000-00
000000012128,20545-060-000-00
000000012129,20545-070-000-00
000000012145,20548-030-000-20
000000012146,20548-040-000-00
000000012163,20558-010-000-00
000000012166,20559-030-000-00
000000012172,20561-020-000-00
000000012179,20561-060-000-00
000000012214,20570-040-000-00
000000012220,20570-090-000-00
000000012246,20572-020-000-40
000000012247,20572-020-000-50
000000012286,20575-030-000-40
000000012298,20575-030-003-00
000000012302,20575-030-007-00
000000012324,20575-030-034-00
000000012343,20575-030-053-00
000000012353,20575-030-063-00
000000012357,20575-030-067-00
000000012364,20575-030-074-00
000000012382,20579-030-000-00
000000012447,20582-080-000-00
000000012457,20582-111-000-00
000000012465,20582-200-000-00
000000012488,20584-010-000-20
000000012502,20584-070-000-00
000000012505,20584-100-000-00
000000012511,20584-160-000-00
000000012512,20584-160-000-10
000000012517,20584-181-000-00
000000012518,20584-190-000-00
000000012531,20584-280-000-00
000000012532,20584-290-000-00
000000012536,20584-320-000-00
000000012559,20584-500-000-00
000000012560,20584-510-000-00
000000012568,20584-590-000-00
000000012592,20584-790-000-00
000000012595,20584-820-000-00
000000012618,20594-020-000-00
000000012635,20597-080-000-00
000000012673,20600-070-000-00
000000012674,20600-070-000-10
000000012675,20600-070-000-20
000000012744,20602-020-260-00
000000012756,20602-020-300-40
000000012757,20602-020-300-50
000000012765,20602-020-306-00
000000012813,20602-020-355-00
000000012837,20602-020-381-00
000000012841,20602-020-383-00
000000012857,20605-090-000-00
000000012911,20608-030-000-00
000000012920,20608-090-000-00
000000012938,20610-020-000-10
000000013021,20629-070-000-52
000000013022,20629-070-000-53
000000013024,20629-070-000-60
000000013053,20630-030-000-31
000000013066,20631-050-000-00
000000013078,20631-115-000-00
000000013085,20631-135-000-00
000000013126,20631-235-000-00
000000013170,20633-190-000-10
000000013171,20633-200-000-00
000000013173,20633-220-000-00
000000013189,20639-040-000-00
000000013223,20657-010-000-10
000000013238,20662-010-000-00
000000013280,20676-040-000-00
000000013282,20676-060-000-00
000000013328,20681-010-000-00
000000013334,20681-060-000-00
000000013338,20682-030-000-00
000000013379,20686-080-000-00
000000013407,20707-010-000-00
000000013413,20707-040-000-10
000000013418,20712-010-000-10
000000013430,20714-100-000-00
000000013431,20714-100-000-10
000000013457,20715-100-000-00
000000013466,20716-010-000-00
000000013467,20716-010-000-10
000000013468,20716-010-000-11
000000013471,20716-030-000-00
000000013473,20716-050-000-00
000000013474,20716-050-000-10
000000013487,20717-010-000-10
000000013489,20717-020-000-10
000000013517,20718-050-000-50
000000013541,20720-010-000-00
000000013575,20728-010-000-35
000000013619,20732-010-000-00
000000013622,20733-010-000-00
000000013623,20733-020-000-00
000000013633,20734-080-000-00
000000013638,20735-030-000-00
000000013644,20737-030-000-00
000000013645,20737-040-000-00
000000013664,20740-025-000-00
000000013666,20740-050-000-00
000000013683,20748-020-000-00
000000013745,20757-030-000-00
000000013746,20757-030-000-10
000000013791,20764-010-000-10
000000013795,20767-020-000-00
000000013796,20767-021-000-00
000000013798,20769-010-000-00
000000013888,20800-010-000-40
000000013928,20809-020-000-11
000000013930,20809-030-000-00
000000013931,20809-030-300-00
000000013962,20825-020-000-00
000000014010,20861-010-000-10
000000014024,20863-010-000-00
000000014025,20863-020-000-00
000000014034,20869-020-000-00
000000014039,20876-010-000-00
000000014060,20887-040-000-00
000000014061,20524-110-000-00
000000014073,20891-010-000-00
000000014129,20917-230-000-00
000000014167,20938-010-000-20
000000014185,20950-040-000-00
000000014219,20974-010-000-30
000000014241,20975-020-000-00
000000014251,20977-050-000-00
000000014260,20981-030-000-00
000000014265,20983-010-000-31
000000014281,20985-010-000-20
000000014282,20985-010-000-30
000000014288,20985-040-000-20
000000014317,20990-020-000-00
000000014318,20990-020-000-10
000000014346,21005-020-000-10
000000014370,21006-030-000-00
000000014372,21006-030-000-20
000000014396,21011-070-000-00
000000014427,21016-030-000-00
000000014428,21016-030-000-10
000000014453,21024-020-000-00
000000014464,21028-010-000-21
000000014494,21043-070-000-00
000000014505,21044-050-000-30
000000014506,21044-050-000-31
000000014508,21045-010-000-00
000000014509,21045-010-000-10
000000014545,21062-010-000-10
000000014565,21070-030-000-00
000000014610,21088-010-000-20
000000014616,21088-060-000-00
000000014617,21088-070-000-00
000000014642,21088-150-000-00
000000014648,21088-170-000-00
000000014664,21094-020-000-00
000000014674,21096-030-000-10
000000014721,21109-040-000-00
000000014724,21111-020-000-10
000000014732,21114-010-000-10
000000014737,21114-010-000-70
000000014740,21114-010-000-91
000000014762,21114-011-000-00
000000014800,21122-060-000-00
000000014801,21122-070-000-00
000000014809,21124-010-000-10
000000014811,21124-020-000-00
000000014812,21124-020-000-10
000000014815,21124-030-000-00
000000014841,21131-020-000-00
000000014867,21143-010-000-00
000000014869,21144-020-000-00
000000014904,21164-010-000-00
000000014926,21169-010-000-10
000000014931,21174-010-000-00
000000014949,21182-010-000-10
000000014975,21190-010-000-00
000000014977,21192-010-000-00
000000014979,21195-020-000-00
000000014997,21203-020-000-00
000000015013,21210-020-000-20
000000015015,21211-010-000-00
000000015016,21211-020-000-00
000000015092,21273-010-000-00
000000015093,21273-010-000-10
000000015120,21291-010-000-17
000000015123,21292-020-000-00
000000015134,21305-010-000-00
000000015189,21336-010-000-00
000000015190,21336-011-000-00
000000015191,21336-020-000-00
000000015192,21341-010-000-00
000000015216,21366-010-000-00
000000015249,21381-012-000-00
000000015261,21384-020-000-10
000000015295,21425-011-000-00
000000015304,21432-010-000-00
000000015318,21442-020-000-00
000000015324,21456-010-000-00
000000015364,21479-010-000-00
000000015373,21486-010-000-10
000000015392,21490-020-000-10
000000015437,21513-030-000-00
000000015468,21523-010-000-00
000000015504,21534-021-000-10
000000015515,21538-020-000-10
000000015516,21538-020-000-11
000000015518,21538-020-000-30
000000015529,21541-010-000-00
000000015532,21541-040-000-00
000000015533,21541-050-000-00
000000015559,21547-030-000-00
000000015568,21550-020-000-00
000000015569,21550-020-000-10
000000015578,21555-010-000-00
000000015593,21559-030-000-10
000000015630,21568-020-000-00
000000015643,21575-010-000-00
000000015646,21576-020-000-00
000000015650,21577-010-000-00
000000015684,21584-090-000-00
000000015698,21589-010-000-20
000000015705,21592-010-000-00
000000015726,21599-010-000-00
000000015729,21601-010-000-10
000000015790,21620-020-000-00
000000015801,21624-060-000-00
000000015855,21649-020-000-00
000000015862,21652-010-000-00
000000015874,21656-010-000-00
000000015894,21660-040-000-00
000000015895,21660-040-000-10
000000015896,21660-040-000-11
000000015906,21665-010-000-10
000000015920,21674-020-000-00
000000015928,21681-030-000-00
000000015953,21695-010-000-20
000000016381,30649-046-000-00
000000016575,30768-060-000-31
000000017115,41058-110-000-10
000000017116,41058-120-000-00
000000017410,99000-728-000-00
000000017416,99000-826-000-00
000000017424,99000-858-000-00
000000017429,21016-030-000-30
000000017452,21059-010-000-60
000000017468,20719-010-000-20
000000017478,11160-000-102-50
000000017522,20364-270-000-60
000000017523,21531-020-000-00
000000017566,20488-030-000-30
000000017575,20809-030-300-10
000000017594,10100-033-011-I0
000000017605,11032-008-012-I0
000000017615,11060-000-015-10
000000017637,21686-030-000-00
000000017713,20181-010-000-10
000000017716,20008-010-000-10
000000017735,11141-001-001-10
000000017767,20042-737-000-10
000000017792,10290-000-002-20
000000017859,11032-008-006-20
000000017861,20990-010-000-35
000000017885,11052-001-006-00
000000017928,11127-000-009-00
000000017955,10053-001-005-00
000000017973,10053-002-009-00
000000018015,11139-000-005-00
000000018058,20584-900-000-10
000000018189,20584-370-000-25
000000018190,20534-410-000-10
000000018213,20521-020-000-10
000000018214,20716-010-000-12
000000018219,14000-028-001-00
000000018239,20519-030-000-25
000000018311,20343-010-000-45
000000018348,11122-001-009-00
000000018440,20519-030-000-26
000000018446,20183-020-000-27
000000018456,20509-020-000-05
000000018460,20303-010-000-01
000000018461,20303-010-000-02
000000018463,20302-040-000-05
000000018474,11100-000-010-10
000000018475,20633-190-000-11
000000018493,11160-000-065-30
000000018507,10240-016-007-42
000000018543,20936-015-000-00
000000018588,20485-080-000-10
000000018647,20450-020-000-35
000000018676,20575-020-054-00
000000018696,20602-020-177-00
000000018717,21275-011-000-00
000000018728,20419-064-000-10
000000018740,20174-050-000-00
000000018768,20716-010-000-09
000000018795,11060-000-003-20
000000018797,11059-000-028-10
000000018810,20165-030-000-29
000000018836,11031-005-010-10
000000018842,21062-010-000-20
000000018843,21062-010-000-15
000000018844,21462-000-000-00
000000018904,21016-030-000-01
000000018906,10100-026-012-10
000000018907,11140-000-005-05
000000018958,20580-020-000-00
000000018981,20716-024-000-10
000000019017,10180-089-001-01
000000019099,20534-300-010-00
000000019101,21695-006-010-00
000000019102,20346-006-010-00
000000019103,14000-024-007-00
000000019109,20079-020-000-00
000000019155,20042-340-010-00
000000019166,20558-010-000-10
000000019202,20584-900-000-30
000000019264,20716-010-000-07
000000019292,20363-010-009-40
000000019326,21534-022-000-10
000000019349,20006-100-000-11
000000019356,20520-030-000-00
000000019369,20521-190-010-00
000000019386,20443-020-000-15
000000019391,11118-002-000-11
000000019398,11160-000-235-10
000000019433,20059-060-000-15
000000019483,21041-010-000-10
000000019484,20602-015-000-10
000000019602,21190-020-000-10
000000019630,11038-000-010-00
000000019644,20111-160-000-14
000000019646,20013-040-000-00
000000019647,20237-030-000-00
000000019667,21366-010-000-20
000000019680,11127-000-030-10
000000019681,11070-000-099-10
000000019735,20521-190-010-10
000000019747,21291-010-000-19
000000019756,31077-020-000-40
000000019775,20716-050-000-20
000000019784,20716-010-000-30
000000019855,20174-020-000-30
000000019904,11039-000-007-00
000000019912,10352-000-008-00
000000019995,11041-000-042-00
000000020039,11160-000-005-97
000000020071,11070-000-058-10
000000020083,20534-210-000-40
000000020106,20419-247-000-12
000000020113,10180-073-005-10
000000020122,11160-000-003-10
000000020181,20737-100-000-10
000000020208,21122-060-000-10
000000020249,20166-010-000-2I
000000020262,14070-016-012-00
000000020268,20631-125-000-15
000000020344,11173-001-005-00
000000020356,11173-003-004-00
000000020374,20716-010-000-40
000000020415,20318-050-000-05
000000020423,20029-030-000-12
000000020438,99000-999-346-00
000000020469,11160-000-211-02
000000020499,99000-999-351-00
000000020524,99000-999-358-00
000000020551,99000-999-370-00
000000020584,11180-000-028-05
000000020595,FA001-000-000-00
000000020626,UHS01-000-000-00
000000020674,OST01-000-000-00
000000020680,00000-000-000-00-47
000000020682,REI01-000-000-00
000000020687,SMI01-000-000-00
000000020691,ST001-000-000-00-1
000000020698,00000-000-000-00-57
000000020700,00000-000-000-00-58
000000020713,TBT01-000-000-00
000000020727,WT001-000-000-00
000000020732,TPS01-000-000-00
000000020738,NIR01-000-000-00
000000020739,SMLO1-000-000-00
000000020740,SQ001-000-000-00
000000020866,11042-000-057-00
000000020872,11042-000-063-00
000000020937,11126-000-017-00
000000020944,99000-999-381-00
000000020967,11063-000-007-10
000000020983,11154-001-009-00
000000021042,11030-003-003-10
000000021125,99000-999-397-00
000000021131,20716-010-000-50
000000021133,99000-999-398-00
000000021146,20441-150-000-40
000000021162,21369-010-000-05
000000021167,20584-250-000-10
000000021177,99000-999-404-00
000000021189,99000-999-407-00
000000021217,99000-999-415-00
000000021239,11142-000-009-00
000000021257,BCS00-000-000-00
000000021284,CABCO-000-000-00
000000021286,EARTH-000-000-00
000000021317,ALST0-000-000-00
000000021319,99000-999-422-00
000000021322,99000-999-423-00
000000021326,99000-999-425-00
000000021329,99000-999-427-00
000000021353,00000-000-000-05
000000021363,MMA00-000-000-00
000000021387,CAM00-000-000-00
000000021403,DML00-000-000-00
000000021426,HEI00-000-000-00
000000021482,99000-999-434-00
000000021594,20273-060-000-30
000000021665,20630-030-000-40
000000021674,99000-999-445-00
000000021692,99000-999-446-00
000000021698,99000-999-756-00
000000021714,99000-999-451-00
000000021716,20008-000-000-00
000000021717,99000-999-454-00
000000021746,99000-999-458-00
000000021768,20002-030-020-00
000000021844,99000-999-465-00
000000021845,20483-030-000-10
000000021847,99000-999-466-00
000000021849,99000-999-467-00
000000021850,99000-999-468-00
000000021852,99000-999-470-00
000000021853,99000-999-471-00
000000021866,99000-999-474-00
000000021881,NORTH-ERN-LEA-SI
000000021887,CLASS-ICP-ROM-OT
000000021960,10220-010-011-11
000000022050,99000-999-761-00
000000022099,11070-000-026-10
000000022110,99000-999-483-00
000000030000,10010-009-010-00
000000030004,10020-032-001-20
000000030012,10020-046-003-00
000000030013,10020-046-003-00
000000030019,10100-044-003-00
000000030020,10100-044-003-00
000000030036,10180-064-006-00
000000030053,10190-010-010-00
000000030079,10370-005-001-00
000000030080,10370-005-001-00
000000030114,11070-000-027-00
000000030119,11088-002-003-00
000000030123,11090-000-051-00
000000030126,11090-000-051-00
000000030145,11160-000-005-50
000000030146,11160-000-005-50
000000030158,14000-024-004-00
000000030177,20027-020-000-00
000000030194,20083-010-000-00
000000030227,20194-070-000-20
000000030283,20494-020-000-00
000000030285,20495-010-000-00
000000030287,20495-020-000-00
000000030300,20528-030-000-00
000000030302,20528-030-000-10
000000030309,20543-020-000-00
000000030310,20547-010-000-40
000000030319,20576-020-000-00
000000030354,20739-020-000-00
000000030355,20763-020-000-00
000000030392,21195-060-000-00
000000030398,21235-030-000-00
000000030417,20343-010-000-15
000000030463,20534-090-000-20
000000030489,99000-999-830-00
000000030497,20299-020-001-00
000000100009,99000-019-000-00
000000100010,99000-022-000-00
000000100019,99000-054-000-00
000000100030,99000-112-000-00
000000100031,99000-113-000-00
000000100036,99000-137-000-00
000000100037,99000-138-000-00
000000100038,99000-144-000-00
000000100064,99000-266-000-00
000000100072,99000-299-000-00
000000100075,99000-322-000-00
000000100089,99000-376-000-00
000000100091,99000-378-000-00
000000100112,99000-411-000-00
000000100140,99000-455-000-00
000000100149,99000-467-000-00
000000100151,99000-470-000-00
000000100155,99000-474-000-00
000000100157,99000-476-000-00
000000100161,99000-480-000-00
000000100165,99000-487-000-00
000000100169,99000-493-000-00
000000100172,99000-500-000-00
000000100186,99000-528-000-00
000000100208,99000-554-000-00
000000100210,99000-556-000-00
000000100214,99000-560-000-00
000000100215,99000-561-000-00
000000100216,99000-562-000-00
000000100232,99000-583-000-00
000000100243,99000-595-000-00
000000100245,99000-597-000-00
000000100250,99000-602-000-00
000000100259,99000-612-000-00
000000100265,99000-618-000-00
000000100269,99000-622-000-00
000000100279,99000-632-000-00
000000100339,99000-698-000-00
000000100355,99000-714-000-00
000000100356,99000-715-000-00
000000100366,99000-725-000-00
000000100391,99000-752-000-00
000000100396,99000-757-000-00
000000100406,99000-767-000-00
000000100413,99000-774-000-00
000000100419,99000-780-000-00
000000100427,99000-790-000-00
000000100441,99000-805-000-00
000000100454,99000-821-000-00
000000100455,99000-822-000-00
000000100460,99000-829-000-00
000000100471,99000-843-000-00
000000100479,99000-851-000-00
000000100484,99000-859-000-00
000000100500,99000-883-000-00
000000100505,99000-888-000-00
000000100506,99000-889-000-00
000000100512,99000-995-000-00
000000100521,99000-999-005-00
000000100535,99000-999-018-00
000000100543,99000-999-027-00
000000100544,99000-999-028-00
000000100545,99000-999-029-00
000000100576,99000-999-065-00
000000100583,99000-999-073-00
000000100588,99000-999-079-00
000000100592,99000-999-083-00
000000100608,99000-999-098-00
000000100624,99000-999-122-00
000000100631,99000-999-114-00
000000100644,99000-999-132-00
000000100653,99000-999-141-00
000000100657,99000-999-145-00
000000100658,99000-999-146-00
000000100660,99000-999-148-00
000000100664,99000-999-152-00
000000100665,99000-999-153-00
000000100669,99000-999-157-00
000000100690,99000-999-175-00
000000100712,99000-999-189-00
000000100716,99000-999-192-00
000000100717,99000-999-193-00
000000100725,99000-999-201-00
000000100727,99000-999-203-00
000000100728,99000-999-204-00
000000100733,99000-999-693-00
000000100741,99000-999-697-00
000000100744,99000-999-213-00
000000100764,99000-999-235-00
000000100773,99000-999-710-00
000000100806,99000-999-270-00
000000100810,99000-999-274-00
000000100811,99000-999-275-00
000000100813,99000-999-277-00
000000100815,99000-999-278-00
000000100860,99000-999-306-00
000000100864,99000-999-731-00
000000100870,99000-999-311-00
000000100872,99000-999-313-00
000000100876,99000-999-314-00
000000100889,99000-999-327-00
000000100892,99000-999-330-00
000000100893,99000-999-331-00
000000100894,99000-999-332-00
000000100895,99000-999-333-00
000000100899,99000-999-737-00
000000100908,99000-999-340-00
000000110077,BGAC00
000000110106,BPCW00
000000110126,BYUD00
000000110247,DUTR00
000000110250,ECCH00
000000110383,HICH00
000000110395,HNHF00
000000110409,HRBK00
000000110456,JSFT00
000000110457,JSJN00
000000110476,KIOT01
000000110522,LELI00
000000110546,LSCA00
000000110581,MARO00
000000110611,MNMN00
000000110628,MRSS00
000000110711,PRRI00
000000110719,PTKP00
000000110739,RIVC00
000000110774,SDHL00
000000110802,SPSY00
000000110852,THOC00
000000110886,TYJS00
000000110932,WLMT00
000000110959,008425-000010
000000110979,N1
000000110980,00000-7
000000111025,00000-14
000000111052,B-21-
000000111061,016928-000010
000000111092,00000-32
000000111183,00000-76
000000111196,00000-83
000000111205,00000-87
000000111287,00000-138
000000111289,00000-139
000000111293,00000-142
000000111295,00000-143
000000111310,047416-000010
000000111333,00000-168
000000111353,00000-185
000000111428,00000-238
000000111443,00000-247
000000111503,00000-300
000000111512,00000-307
000000111519,00000-313
000000111529,00000-320
000000111531,00000-322
000000111533,00000-324
000000111534,00000-325
000000111545,00000-336
000000111555,00000-345
000000140038,P009814
000000150024,99000-999-792-00
000000150027,99000-999-791-00
000000150028,20608-020-000-20
000000150040,99000-999-786-00
000000150043,JOEJO-NES-USE-D1
000000150047,99000-999-489-00
000000150050,21088-010-000-21
000000150056,LOMET-ALA-UND-01
000000150065,11060-000-035-10
000000150073,10310-002-007-10
000000150074,A1TRA-NSM-ISS-IO
000000150101,10054-007-001-00
000000150141,TIMMI-LEE-R12-34
000000150167,99000-999-496-00
000000150175,BRUTO-N00-000-01
000000150178,RAMP0-000-000-01
000000150188,SANCH-ES0-000-02
000000150189,COVER-ICE-000-01
000000150193,WACOC-AR0-000-01
000000150216,054510-000010
000000150218,REBEC-CAS-KIT-01
000000150229,99000-999-795-00
000000150230,99000-999-796-00
000000150266,99000-999-499-00
000000150289,20734-010-000-20
000000150316,20152-060-000-15
000000150352,99000-999-506-00
000000150354,99000-999-509-00
000000150356,99000-999-600-00
000000150366,GINNE-FER-HAI-R1
000000150368,JACKS-BAR-BER-01
000000150424,99000-999-801-00
000000150470,99000-999-811-00
000000150472,99000-999-813-00
000000150483,14000-032-008-10
000000150486,99000-999-511-00
000000150492,99000-999-513-00
000000150518,99000-999-814-00
000000150520,99000-999-815-00
000000150544,20079-010-000-05
000000150679,99000-999-817-00
000000150683,20726-020-001-10
000000150706,NOTTD-AVI-D12-03
000000150710,ARTSC-HOO-L23-04
000000150711,GUSRD-IAN-HEA-L1
000000150737,CHAND-ELI-ERS-21
000000150741,P1098-007-000-00
000000150746,99000-999-823-00
000000150758,056004-000010
000000150759,AMERI-CAN-000-01
000000150815,20487-030-002-00
000000150919,10340-004-001-10
000000150948,CUTER-246-WES-TE
000000150971,99000-999-834-00
000000150978,20570-050-001-00
000000150980,20570-050-003-00
000000151072,20486-010-001-00
000000151082,MACQU-ARI-E27-56
000000151092,JIMMY-KER-NES-23
000000151100,DOUBL-EBA-R43-54
000000151121,ALAWI-NE3-245-67
000000151122,JSFIN-ERT-H32-35
000000151131,LAVEN-DER-D20-19
000000151132,047416-000020
000000151133,99000-999-841-00
000000151134,99000-999-842-00
000000151135,99000-999-843-00
000000151136,99000-999-844-00
000000151138,99000-999-846-00
000000151139,99000-999-847-00
000000151149,20212-011-003-01
000000151166,21577-020-002-00
000000151167,20156-020-001-00
000000151168,21288-021-001-00
000000151170,21163-010-001-00
000000151203,99000-999-775-00
000000151207,20616-010-001-10
000000151304,ABEPL-000-000-01
000000151307,TOPNO-000-000-01
000000151309,AMAND-000-000-01
000000151319,11146-004-008-00
000000151323,99000-999-864-00
000000151329,20252-060-001-00
000000151331,057214-000010
000000151334,HOLL1-000-000-00
000000151406,TEXAS-STA-R00-01
000000151407,LAMPL-AWN-000-02
000000151410,LAMPS-TAX-I00-01
000000151414,PIECE-000-000-01
000000151442,10353-001-005-00
000000151466,GAS00-000-000-10
000000151467,GAS00-000-000-15
000000151468,GAS00-000-000-20
000000151469,GAS00-000-000-25
000000151470,GAS00-000-000-30
000000151471,GAS00-000-000-35
000000151491,99000-999-560-00
000000151504,20042-750-002-00
000000151527,11037-001-002-00
000000151528,11037-001-003-00
000000151530,11037-001-005-00
000000151531,11037-001-006-00
000000151534,11037-001-009-00
000000151552,TWIZT-EDM-IND-01
000000151553,EVOLV-EFI-TNE-01
000000151557,0BELL-COU-NTY-01
000000151559,BRODI-S B-ARB-Q1
000000151560,BEEBA-PS0-000-01
000000151579,99000-999-888-00
000000151582,BAYTR-EE1-234-56
000000151583,99000-999-889-00
000000151619,EXLPO-PER-ATI-01
000000151757,20486-010-004-00
000000151759,20716-020-000-05
000000151768,20474-185-000-05
000000151801,2XARO-UND-365-40
000000151814,BEAMT-AXI-DER-15
000000151817,FAMIL-YRU-RAL-29
000000151819,FORTN-ERD-EBB-01
000000151821,DOWNU-NDE-R35-42
000000151824,CROSS-FIT-285-69
000000151825,GBARR-EMO-DEL-25
000000151854,20716-020-000-26
000000151869,M6255-632-00C-00
000000151882,11159-001-009-00
000000151944,21690-000-000-22
000000151981,ROOTS-000-000-01
000000151985,21563-020-000-15
000000151994,20231-040-000-15
000000151998,D&DBO-DYS-HOP-01
000000152000,ALL S-TAR-PET-S1
000000152001,0LAMP-DOL-LAR-01
000000152008,99000-999-927-00
000000152038,0PATH-HAR-MON-Y1
000000152103,20377-010-000-IO
000000152108,21137-000-000-00
000000152139,10153-000-001-00
000000152167,10004-000-003-01
000000152171,GREEN-KEE-PER-S1
000000152177,20153-010-000-05
000000152202,10100-017-004-00
000000152240,11026-009-003-00
000000152249,11026-009-012-00
000000152280,46934-457-505-03
000000152297,20002-030-000-65
000000152299,20002-030-000-75
000000152311,21125-050-000-20
000000152318,20036-010-000-16
000000152325,21125-050-000-60
000000152336,21125-050-000-75
000000152346,21432-010-000-01
000000152358,20038-090-000-11
000000152362,20183-020-000-31
000000152365,21323-010-000-01
000000152368,21125-050-000-80
000000152400,20036-010-000-24
000000152403,20631-140-000-01
000000152410,99000-999-946-00
000000152416,10100-016-002-00
000000152425,10100-016-001-01
000000152432,20036-010-000-01
000000152457,99000-999-952-00
000000152462,BDAYB-OUN-CE2-22
000000152467,VINTA-GER-OY1-23
000000152469,WILDF-LOW-ER2-22
000000152471,CRICK-ETW-IRE-L1
000000152472,BAR17-ONT-HES-QU
000000152478,RUDYS-RES-TOR-42
000000152484,TACOS-HOP-123-04
000000152488,99000-999-955-00
000000152490,99000-999-957-00
000000152499,99000-999-961-00
000000152509,20002-760-000-04
000000152516,99000-999-970-00
000000152518,20002-760-000-06
000000152521,20002-760-000-09
000000152528,20002-760-000-15
000000152548,GASOL-INE-GUM-31
000000152558,99000-999-975-00
000000152580,NORTH-ERN-135-79
000000152583,AUROR-A39-210-0W
000000152610,20002-750-000-02
000000152631,20038-110-000-05
000000152662,I6255-300-001-00
000000152735,99000-999-987-00
000000152740,21477-010-000-24
000000152741,21601-010-000-11
000000152753,LUCYS-UZP-LAN-12
000000152778,10100-008-006-00
000000152779,20038-110-000-07
000000152819,11104-000-128-01
000000152825,99100-000-000-06
000000152826,99100-000-000-07
000000152857,JESSI-EDD-012-34
000000152877,CAY11-1LO-RCA-MP
000000152886,WLCON-INC-012-03
000000152906,20162-050-000-45
000000152917,20990-010-000-12
000000152929,20299-020-000-01
000000152971,0I625-300-001-01
000000152982,20605-130-000-30
000000152985,20002-590-000-08
000000153002,20600-040-000-32
000000153013,21506-010-000-40
000000153028,21506-010-000-47
000000154550,99100-000-000-11
000000154552,99100-000-000-13
000000154558,21506-010-000-50
000000154561,21506-010-000-53
000000154563,21506-010-000-55
000000154576,20002-620-000-13
000000154585,20323-180-000-31
000000154600,21547-030-000-02
000000154609,21506-010-000-60
000000154614,20604-040-000-00
000000154629,99100-000-000-23
000000154642,11044-000-003-00
000000154654,11044-000-015-00
000000154679,11044-000-040-00
000000154716,20255-010-000-01
000000154727,BETSP-N00-000-01
000000154757,281CA-FE&-DAN-CE
000000154766,21109-010-000-06
000000154767,21109-010-000-07
000000154779,21214-010-000-01
000000154812,PAULY-SER-VIC-E1
000000154817,11110-000-051-01
000000154838,20377-010-000-02
000000154839,21690-000-000-08
000000154843,LEASI-NG4-456-70
000000154844,12345-987-450-00
000000154862,21690-000-000-11
000000154863,21577-020-001-01
000000154890,21214-010-000-04
000000154904,PINNA-PRO-PAN-E1
000000154905,PINNA-EXP-RES-S2
000000154906,PINNA-EXP-RES-S3
000000154917,21547-030-000-13
000000154920,20750-010-000-01
000000154933,11138-000-005-00
000000154980,11138-000-052-00
000000154996,11138-000-068-00
000000155010,20534-370-000-45
000000155011,20255-010-000-02
000000155022,20255-010-000-05
000000155025,20255-010-000-08
000000155082,20255-010-000-35
000000155088,20255-010-000-65
000000155092,20255-010-000-71
000000155113,11240-000-002-00
000000155118,20345-010-000-15
000000155132,12010-000-003-00
000000155134,12010-000-005-00
000000155154,20937-010-000-11
000000155168,11164-000-005-00
000000155176,21124-030-000-20
000000155178,12153-000-009-01
000000155184,21124-030-000-22
000000155189,PURER-OMA-NCE-20
000000155213,21547-030-000-17
000000155239,21309-000-000-01
000000155240,21309-000-006-00
000000155242,20345-010-000-11
000000155254,20181-010-000-01
000000155262,20605-090-000-01
000000155277,11166-046-003-00
000000155282,12002-000-000-00
000000155283,12002-000-003-00
000000155290,20581-140-000-01
000000155296,11124-001-003-00
000000155304,11124-001-011-00
000000155334,11124-003-007-00
000000155395,NULL
000000155402,NULL
000000155404,NULL
000000155405,NULL
000000155428,20322-020-000-13
000000155435,20087-020-000-01
000000155495,11129-000-011-00
000000155501,11129-000-017-00
000000155513,11174-000-004-00
000000155514,11174-000-005-00
000000155522,11174-000-013-00
000000155532,11174-000-023-00
000000155535,11174-000-026-00
000000155549,11181-001-007-00
000000155550,11181-001-008-00
000000155553,21127-030-000-01
000000155565,20605-010-000-04
000000155573,20344-000-000-01
000000155580,21513-010-006-10
000000155585,20104-040-000-31
000000155600,21513-010-005-10
000000155623,11160-000-076-41
000000155639,ALAMO-COF-FEE-00
000000155641,20322-020-000-26
000000155647,DOLPH-IND-EBI-0T
000000155651,20534-040-001-01
000000155654,21513-010-000-11
000000155656,20366-020-000-20
000000155667,512VA-PE1-000-00
000000155678,LAMPN-UTR-ITI-ON
000000155690,SUNPR-INT-MAN-01
000000155696,21562-011-000-01
000000155701,21491-010-000-42
000000155712,21491-010-000-43
000000155713,21491-010-000-44
000000155714,20002-070-000-01
000000155723,20255-010-000-14
000000155727,20707-030-000-50
000000155734,20183-021-000-20
000000155743,QUICK-TRA-CK5-03
000000155745,21107-010-000-06
000000155785,11111-000-203-00
000000155787,11111-000-205-00
000000155946,11112-000-176-00
000000155948,11112-000-187-00
000000155953,11112-000-183-00
000000155954,11112-000-184-00
000000155955,11112-000-185-00
000000155957,11031-006-011-02
000000155962,11031-006-011-07
000000155966,11031-006-011-14
000000155967,11031-006-011-15
000000156000,NULL
000000156007,NULL
000000156029,99000-998-029-00
000000156047,99000-998-031-00
000000156050,20110-190-000-21
000000156058,11091-000-004-20
000000156059,20521-020-000-20
000000156066,20230-010-000-01
000000156073,12036-000-002-00
000000156075,12036-000-004-00
000000156077,20230-010-000-02
000000156080,21491-010-000-01
000000156083,20002-030-000-81
000000156084,20002-590-000-71
000000156090,20047-040-000-01
000000156101,99000-998-036-00
000000156103,99000-998-037-00
000000156164,20255-010-000-15
000000156168,20764-010-000-01
000000156178,11110-000-009-01
000000156192,11090-000-039-01
000000156194,99000-998-046-00
000000156196,20686-040-000-02
000000156211,NUCO2-000-000-01
000000156215,99000-998-050-00
000000156218,99000-998-051-00
000000156228,MERKA-NDT-ILL-EY
000000156249,11120-001-002-00
000000156276,10150-005-002-01
000000156283,21543-010-000-01
000000156300,21513-010-000-14
000000156317,21281-010-000-01
000000156319,ENTER-PRI-SE0-01
000000156321,20230-010-000-04
000000156322,20230-010-000-05
000000156323,11118-001-000-01
000000156450,11505-005-021-00
000000156451,11505-005-022-00
000000156452,11505-005-023-00
000000156453,11505-005-024-00
000000156454,11505-005-025-00
000000156455,11505-005-026-00
000000156456,11505-005-027-00
000000156457,11505-005-028-00
000000156458,11505-005-029-00
000000156459,11505-005-030-00
000000156460,11505-005-031-00
000000156461,11505-005-032-00
000000156462,11505-005-033-00
000000156463,11505-005-034-00
000000156464,11505-005-035-00
000000156475,11505-005-046-00
000000156648,11505-011-001-00
000000156650,11505-012-002-00
000000156651,11505-012-003-00
000000156652,11505-012-004-00
000000156653,11505-012-005-00
000000156654,11505-012-006-00
000000156655,11505-012-007-00
000000156656,11505-012-008-00
000000156657,11505-012-009-00
000000156675,20901-010-000-01
000000156676,21369-030-000-01
000000156682,11059-100-059-01
000000156689,NULL
000000156697,NULL
000000700032,052682-000010
000010000068,NULL
000010000256,NULL
000010000376,NULL
000010000447,NULL
000010002027,001650000030
000010031040,06165-0000-00002-000
000010033215,06686-0000-00003-000
000010033225,06686-0000-00011-000
000010036541,07283-0200-00021-B00
000010044179,08325-0000-00036-000
000010044181,08325-0000-00037-A00
000010044183,08325-0000-00038-A00
000010044184,08325-0000-00039-000
000010044185,08325-0000-00039-A00
000010044192,08325-0000-00041-C00
000010044194,08325-0000-00042-A00
000010044197,08325-0000-00043-000
000010044198,08325-0000-00043-A00
000010044205,08325-0000-00045-000
000010044206,08325-0000-00045-A00
000010047300,B0006-0000-00101-000
000010047639,B0049-0000-00901-000
000010048141,B0071-0000-00001-002
000010049657,B0218-0000-00102-004
000010049663,B0218-0000-00201-000
000010050023,B0277-0000-00701-000
000010050030,B0277-0000-01301-000
000010051136,B0387-0000-01501-001
000010052207,B0410-0000-00201-000
000010052208,B0410-0000-00201-001
000010052210,B0410-0000-00201-003
000010052211,B0410-0000-00201-A03
000010052613,B0442-0000-00101-000
000010052618,B0443-0000-00101-000
000010052620,B0443-0000-00301-000
000010053155,B0508-0000-00101-000
000010053283,B0525-0000-00701-000
000010053284,B0525-0000-00702-000
000010053285,B0525-0000-00802-000
000010053305,B0526-0000-00701-A00
000010053310,B0526-0000-01001-000
000010053316,B0526-0000-01301-000
000010053819,B0566-0000-00201-000
000010053821,B0566-0000-00302-000
000010053822,B0566-0000-00302-001
000010053832,B0568-0000-00201-000
000010054401,B0631-0000-00001-000
000010054669,B0649-0000-01101-000
000010054674,B0649-0000-01601-000
000010054676,B0649-0000-01701-000
000010054680,B0649-0000-02002-000
000010054685,B0649-0000-02401-000
000010054772,03065-0000-00012-000
000010055184,B0710-0000-00301-000
000010055185,B0710-0000-00301-A00
000010055197,B0710-0000-01002-000
000010055198,B0710-0000-01101-000
000010055482,B0718-0000-00501-000
000010055491,B0718-0000-01301-000
000010055740,B0750-0000-00001-000
000010055767,B0751-0000-01201-000
000010055872,B0768-0000-02003-A00
000010055919,B0768-0000-02036-000
000010055936,B0768-0000-02050-000
000010055941,B0768-0000-02053-000
000010055942,B0768-0000-02053-001
000010055943,B0768-0000-02054-000
000010055944,B0768-0000-02055-000
000010057074,B0899-0000-00001-000
000010057343,B0930-0000-00003-000
000010057934,B1009-0000-00001-003
000010058184,B1081-0000-00301-000
000010058254,B1110-0000-00002-000
000010058309,B1127-0000-00301-000
000010058442,B1162-0000-00102-000
000010058459,B1172-0000-00301-000
000010058633,B1237-0000-00101-000
000010059032,B1334-0000-00002-000
000010059233,B1375-0000-00002-000
000010059677,B1503-0000-00001-000
000010059951,B1584-0000-00101-000
000010059952,B1585-0000-00001-000
000010060156,B1710-0000-00201-000
000010060293,B1739-0000-01401-000
000010060470,B1807-0000-00501-000
000010060472,B1807-0000-00501-002
000010060513,B1830-0000-00001-000
000010060516,B1830-0000-00002-000
000010060605,B1887-0000-00201-000
000010060606,B1887-0000-00301-000
000010060614,B1894-0000-00003-000
000010062357,06686-0000-00004-003
000010062366,B0710-0000-00502-001
000010063984,08325-0000-00045-A01
000010064880,07283-0100-00003-A01
000010066503,B1127-0000-00302-100
000010067256,B1237-0000-00201-100
000010067524,06686-0000-00004-004
000010067756,B1237-0000-00201-200
000010068270,B0643-0000-00701-101
000010069421,B0122-0000-00403-000
000010070355,B1626-0000-00101-102
000010071321,09000-2004-00474-000
000010071589,B1178-0000-00201-100
000010071838,B0478-0000-00002-100
000010072905,07283-0300-00001-000
000010072909,07283-0300-00004-A00
000010073699,B1880-0000-00001-000
000010073967,B0643-0000-00701-1I1
000010074038,B0649-0000-00101-I01
000010074045,08325-0000-00042-A02
000010082221,B1008-0000-00001-200
000010102225,08325-0000-00049-C01
000010103347,03065-0000-00002-D01
000010104996,B0049-0000-00001-I07
000010105025,06686-0000-00004-I03
000010106028,B0527-0000-00201-300
000010106081,B0718-0000-00201-010
000010106083,B0718-0000-00201-012
000010107119,03065-0000-00012-00I
000010107478,B0507-0000-00101-002
000010108113,B1504-0000-00101-100
000010108275,06686-0000-00004-005
000010108432,B1341-0000-00202-00I
000010109504,03425-0000-00002-000
000010109505,03425-0000-00003-000
000010109509,03425-0000-00007-000
000010109758,06005-0000-00002-A00
000010112562,03661-0000-00008-000
000010113458,09000-2018-00249-000
000010113943,B0526-0000-00101-100
000010114651,B0495-0000-00101-001
000010114652,B0387-0000-00602-009
000010115452,06691-000A-00003-000
000010115453,06691-000A-00004-000
000010115456,06691-000A-0000R-000
000010115640,B1739-0000-01402-100
000010116433,03071-0100-00003-000
000010116438,03071-0100-00008-000
000010116439,03071-0100-00009-000
000010116441,03071-0100-00011-000
000010116454,03071-0100-00032-000
000010116459,03071-0100-00037-000
000010116461,03071-0100-00039-000
000010116463,03071-0100-00041-000
000010116481,06171-0100-00004-000
000010116486,06171-0100-00009-000
000010116488,06171-0100-00010-000
000010116498,07299-0100-00005-000
000010116501,07299-0100-00008-000
000010116507,07299-0100-00013-000
000010116511,07299-0100-00017-000
000010116512,07299-0100-00018-000
000010116513,07299-0100-00019-000
000010116514,07299-0100-00020-000
000010116517,07299-0100-00023-000
000010116522,07299-0100-00028-000
000010116526,07299-0100-00032-000
000010116528,07299-0100-00034-000
000010116529,07299-0100-00035-000
000010116530,07299-0100-00036-000
000010116531,07299-0100-00037-000
000010116532,07299-0100-00038-000
000010116534,07299-0100-00040-000
000010116535,07299-0100-00041-000
000010116536,07299-0100-00042-000
000010116537,07299-0100-00043-000
000010116541,07299-0100-00047-000
000010116548,07299-0100-00054-000
000010116552,07299-0100-00058-000
000010116556,07299-0100-00062-000
000010116557,07299-0100-00063-000
000010116558,07299-0100-00064-000
000010116561,07299-0100-00067-000
000010116562,07299-0100-00068-000
000010116566,07299-0100-00072-000
000010116568,07299-0100-00074-000
000010116576,07299-0100-00082-000
000010116580,07299-0100-00086-000
000010116583,07299-0100-00089-000
000010116591,07299-0100-00097-000
000010116593,07299-0100-00099-000
000010116604,07299-2A00-00107-000
000010116607,07299-2A00-00110-000
000010116613,07299-2A00-00116-000
000010116625,07299-2A00-00128-000
000010116626,07299-2A00-00129-000
000010116627,07299-2A00-00130-000
000010116629,07299-2A00-00132-000
000010116631,07299-2A00-00134-000
000010116632,07299-2A00-00135-000
000010116633,07299-2A00-00136-000
000010116635,07299-2A00-00138-000
000010116637,07299-2A00-00140-000
000010116638,07299-2A00-00141-000
000010116644,07299-2A00-00147-000
000010116651,07299-2A00-00154-000
000010116657,07299-2A00-00160-000
000010116661,07299-2A00-00164-000
000010116666,07299-2A00-00169-000
000010116667,07299-2A00-00170-000
000010116679,07299-2A00-00198-000
000010116684,07425-0100-00004-000
000010116691,07425-0100-00010-000
000010116697,07425-0100-00016-000
000010116702,07425-0100-00021-000
000010116730,07425-0100-00049-000
000010116736,07425-0100-00055-000
000010116739,07425-0100-00058-000
000010116745,07425-0100-00064-000
000010116758,07425-0100-00077-000
000010116759,07425-0100-00078-000
000010116760,07425-0100-00079-000
000010116761,07425-0100-00080-000
000010116762,07425-0200-0000R-000
000010116766,07425-0200-00084-000
000010116776,07425-0200-00094-000
000010116781,07425-0200-00099-000
000010116782,07425-0200-00100-000
000010116787,07425-0200-00105-000
000010116789,07425-0200-00107-000
000010116797,B0544-0000-00401-200
000010116798,B0544-0000-00401-300
000010116803,B0905-0000-00302-004
000010116806,B1777-0000-00101-UD3
000010116808,B1777-0000-00101-UDC
000010116812,05231-0000-00002-000
000010116813,05231-0000-00003-000
000010116818,05231-0000-00008-000
000010116821,05231-0000-00010-000
000010116823,05231-0000-00012-000
000010116824,05231-0000-00013-000
000010116835,05231-0000-00024-000
000010116842,05231-0000-00031-000
000010116843,05231-0000-00032-000
000010116846,05231-0000-00035-000
000010116849,05231-0000-00038-000
000010116855,05231-0000-00044-000
000010116857,05231-0000-00046-000
000010116859,05231-0000-00048-000
000010116861,05231-0000-00050-000
000010116863,05231-0000-00052-000
000010116867,05231-0000-00056-000
000010116871,05231-0000-00060-000
000010116873,05231-0000-00062-000
000010116875,05231-0000-00064-000
000010116882,05231-0000-00071-000
000010116887,06171-0100-00010-004
000010116889,06171-0300-00004-000
000010116891,06171-0300-00006-000
000010116892,06171-0300-00007-000
000010116893,06171-0300-00008-000
000010116895,06171-0300-0000R-000
000010116899,06171-0400-0000P-000
000010116900,06171-0400-0000R-000
000010116902,06171-0400-00014-000
000010116903,06171-0400-00015-000
000010116906,06171-0400-00043-000
000010116910,06171-0400-00062-000
000010116911,06171-0400-00063-000
000010116914,06171-0400-00067-000
000010116916,06171-0500-0000R-000
000010116927,06171-0500-00027-000
000010116934,06171-0500-00034-000
000010116939,06171-0500-00039-000
000010116942,06171-0600-0000R-000
000010116946,06171-0600-00050-000
000010116948,06171-0600-00052-000
000010116949,06171-0600-00053-000
000010116953,06171-0600-00057-000
000010116954,06171-0600-00058-A00
000010116955,06171-0600-00058-B00
000010116958,06171-0600-00059-B00
000010116959,06171-0600-00059-C00
000010116960,06171-0600-00060-000
000010116974,07299-2B00-00176-000
000010116976,07299-2B00-00183-000
000010116979,07299-2B00-00187-000
000010116983,08555-0000-00029-000
000010116984,08555-0000-00030-000
000010116985,08555-0000-00031-000
000010116987,08555-0000-00033-000
000010116989,09000-2020-00181-000
000010116997,B0526-0000-00401-105
000010117003,B0768-0000-02050-002
000010117004,B0768-0000-02050-003
000010117013,B1887-0000-00201-001
000010117020,03955-000A-00006-000
000010117030,03955-000A-00028-000
000010117040,03955-000B-00165-000
000010117044,03955-000B-00169-000
000010117045,03955-000C-00061-000
000010117055,03955-000C-00071-000
000010117057,03955-000C-00073-000
000010117058,03955-000C-00074-000
000010117061,03955-000C-00077-000
000010117062,03955-000C-00078-000
000010117063,03955-000C-00079-000
000010117071,03955-000C-00176-000
000010117079,03955-000C-00184-000
000010117084,03955-000D-00222-000
000010117085,03955-000D-00223-000
000010117086,03955-000D-00224-000
000010117098,03955-000D-00236-000
000010117108,03955-000E-00191-000
000010117109,03955-000E-00192-000
000010117113,03955-000E-00196-000
000010117114,03955-000E-00197-000
000010117117,03955-000E-00200-000
000010117118,03955-000E-00201-000
000010117122,03955-000E-00205-000
000010117126,03955-000E-00209-000
000010117137,03955-000F-00083-000
000010117143,03955-000F-00089-000
000010117144,03955-000F-00094-000
000010117145,03955-000F-00095-000
000010117146,03955-000F-00096-000
000010117147,03955-000F-00097-000
000010117156,03955-000F-00106-000
000010117158,03955-000F-00108-000
000010117168,03955-000F-00118-000
000010117172,03955-000F-00126-000
000010117174,03955-000F-00128-000
000010117176,03955-000F-00130-000
000010117178,03955-000F-00132-000
000010117179,03955-000F-00133-000
000010117186,03955-000G-00043-000
000010117188,03955-000G-00045-000
000010117193,03955-000G-00140-000
000010117195,03955-000G-00142-000
000010117198,03955-000G-00145-000
000010117199,03955-000G-00146-000
000010117200,03955-000G-00147-000
000010117201,03955-000G-00148-000
000010117203,03955-000G-00150-000
000010117205,03955-000G-00152-000
000010117211,03955-000G-00158-000
000010117212,03955-000G-00159-000
000010117215,03955-000G-00162-000
000010117218,03955-000H-00047-000
000010117224,07299-2A00-00170-00I
000010117229,B0177-0000-00201-00I
000010117235,B0905-0000-00302-005
000010117236,B0905-0000-00302-006
000010117237,B0905-0000-00302-007
000010117240,B1289-0000-00401-004
000010117243,B1880-0000-00001-003
000100447018,M625500900
000100448156,I625560600
000100448167,M625563201
000100448168,M625563200
000110000014,0377413330
000110000022,0598370002
000110010323,0598370001
000110017562,0625561300
000110034093,0625560000
000110034199,0625560900
000110045417,0598320100
000110045475,0625530000
000110045781,0625561700
000110090939,0598300100
000110093351,0598320000
000110093352,0598430000
000110097189,0578250000
000110115777,0598410000
000110115783,0625550000
000110136153,0625562400
000110136154,0625562300
000110193419,I598340000
000110333671,0625563300
000110382536,0578250100
000110389194,0625563500
000110391086,I625540000
000110410573,F625563200
000110418838,I625561900
000110418839,R625561900
000110420404,Z625500900
000110420475,I625563100
000110441757,0625500900
000110461047,I625563400
000110473524,I598320000
000110479041,0881016804
000110485152,NULL
000110485160,0956681744
000110485168,0956681768
000110485169,0956681771
000110485170,0956681774
000110485175,473525
000110485176,473526
000110485191,448167
000120000012,1035000000300
000120000021,1036000000200
000120000035,1037000000300
000120000047,1039000000200
000120000056,1039000000900
000120000057,1039000001000
000120000058,1039000001010
000120000083,2004100001000
000120000097,2008200000200
000120000114,2020900000400
000120000146,2039300000510
000120000178,2086300000110
000120000184,2086300000600
000120000196,2092000000200
000120000197,2092000000210
000120000198,2092400000100
000120000231,2127200000200
000120000252,2043300000201
000120000253,2039200000201
000120000295,2021100000601
000120000296,2002700000701
000120000304,2116400000110
000120000338,2100600000301
000120000340,2087100000301
000120000349,2100600000001
000120000359,20080000021
000120000360,2008200000202
000120000370,2141900000201
000120000378,2018100000315
000120000379,2018100000316
000120000384,20393000000501
000120000385,2039300000501
000120000390,2066200000102
000120000401,2066200000116
000120000403,2066200000118
000120000404,2066200000119
000120000405,2066200000121
000120000406,2066200000122
000120000408,2066200000124
000120000414,2123000000103
000140100085,000641050
000140101499,010200000
000140102637,017950500
000140110257,070330500
000140111063,075460000
000140111064,075460500";
	}
}