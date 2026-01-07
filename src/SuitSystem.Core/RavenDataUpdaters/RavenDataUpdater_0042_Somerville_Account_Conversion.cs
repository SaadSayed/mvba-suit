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
	public class RavenDataUpdater_0042_Somerville_Account_Conversion : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0042_Somerville_Account_Conversion(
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

			const string jurisdictionKey = "L026C2";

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

		private const string AccountsToIgnore = @"63209
21818
62219
22011004
30053568
21545
30053265
21191
21869
21943
900100193
30016134
37013
30055253
37883
21578
22123
21862
21940
43126
62220
22011003
30053567
21473
39680
21450
21451
21821
22282
21124
21351
37908
30053535
30053538
900100204
21458
44410
22011
62218
30053566
22238
40820
21873
21944
22175
22029
22083
30053645";


		private const string AccountsManuallyMapped = @"62221,000000062218
1000000283,000000042842
1026168,000001026168
20187001,000000020187
20518795,000020518795
21124001,000000021124
21151001,000000021151
21159001,000000021159
21351001,000000021351
21451001,000000021451
21458001,000000021458
21473001,000000021473
21545001,000000021545
21578001,000000021578
21942001,000000021942
21991001,000000021991
22083001,000000022083
22123001,000000022123
22195001,000000022195
22216001,000000022216
22238001,000000022238
22276001,000000022276
22282001,000000022282
30015944,000000116056
30016120,000000102867
30016129,000000115455
30020401,000001025029
30020406,000001023888
30020409,000001024061
30020410,000001024922
30020411,000001025650
30052715,000000020116
30052724,000000020139
30052729,000000020152
30052734,000000020168
30053250,000000021136
30053268,000000021200
30053271,000000021207
30053274,000000021075
30053276,000000021084
30053293,000000043453
30053294,000000021072
30053379,000000021367
30053403,000000021442
30053404,000000021435
30053405,000000021445
30053407,000000021454
30053408,000000021455
30053432,000000021589
30053441,000000021618
30053460,000000021727
30053461,000000021703
30053474,000000021754
30053484,000000021795
30053491,000000021818
30053493,000000021821
30053506,000000021862
30053507,000000021869
30053508,000000021873
30053511,000000021880
30053512,000000021882
30053514,000000021886
30053532,000000021928
30053540,000000021940
30053541,000000021943
30053542,000000021944
30053546,000000021961
30053570,000000022023
30053571,000000022029
30053572,000000144346
30053577,000000022079
30053578,000000022081
30053579,000000022082
30053609,000000037883
30053610,000000022170
30053612,000000022175
30053624,000000022237
30053636,000000022260
30053639,000000022275
30055122,000000038841
30055130,000000040798
30055132,000000040820
30055144,000000043134
30055160,000000130666
30055164,000000102738
30055174,000000100766
30055182,000000063209
30055183,000000130667
30055184,000000039710
30055190,000000130415
30055192,000000130399
30055208,000000039680
30055232,000000138281
30055234,000000043864
30055236,000000042743
30055238,000000037908
30055251,000000130704
34094001,000000034094
42440001,000000042440
42442001,000000042442
42732001,000000042732
43126001,000000043126
2000009938,000000138998
2000009940,000000138999
2000009958,000000061973
2000010181,000000021191
2000010184,000000130419
2000010189,000000062175
2000010229,000000144344
2000010235,000000062205
2000010236,000000062203
2000010238,000000062208
2000010240,000000062206
2000010247,000000062220
2000010248,000000062219
2000010249,000000062221
2000010250,000000022054
2000010251,000000143954
2000010252,000000143953
2000010258,000000130406
2000010465,000000139443
2000010474,000000044538
2000010476,000000138778
2000010479,000000139597
2000010514,000000042544
2000010516,000000138934
2000010520,000000037013
2000010521,000000032813
30053406001,000000021450
30053428001,000000044410
42050,000000042050";

		private const string NewAccountNumbers = @"000000020090,2035-000-000-00004
000000020102,2035-000-000-00018
000000020104,2035-000-000-00021
000000020116,2035-000-000-00033
000000020129,2035-000-000-00046
000000020131,2035-000-000-00049
000000020136,2035-000-000-00054
000000020139,2035-000-000-00057
000000020142,2035-000-000-00060
000000020152,2035-000-000-00071
000000020168,2035-000-000-00088
000000020178,2035-000-001-00085
000000020179,2035-000-002-00004
000000020183,2035-000-002-10004
000000020187,2035-000-004-00006
000000020190,2035-000-005-00046
000000020194,2035-000-009-00046
000000020195,2035-000-010-00046
000000021075,2140-000-000-00109
000000021076,2140-001-000-00010
000000021081,2139-000-000-00015
000000021083,2140-000-000-00018
000000021084,2140-000-000-00119
000000021097,2140-000-000-00134
000000021108,2140-000-000-00148
000000021124,2140-000-002-00000
000000021132,2140-000-000-00004
000000021136,2140-000-000-00008
000000021140,2140-000-000-00012
000000021150,2140-000-000-00025
000000021151,2140-000-000-00026
000000021152,2140-000-000-00027
000000021155,2140-000-000-00030
000000021156,2140-000-000-00031
000000021157,2140-000-000-00032
000000021159,2140-000-000-00034
000000021165,2140-000-000-00040
000000021169,2140-000-000-00044
000000021172,2140-000-000-00047
000000021177,2140-000-000-00052
000000021180,2140-000-000-00055
000000021190,2140-000-000-00065
000000021191,2140-000-000-00066
000000021200,2140-000-000-00076
000000021205,2140-000-000-00082
000000021207,2140-000-000-00085
000000021217,2140-000-001-00088
000000021218,2140-012-000-00000
000000021289,2035-000-408-00000
000000021344,2404-000-002-00500
000000021348,2405-000-000-00701
000000021351,2422-002-011-00200
000000021353,2406-001-001-00100
000000021354,2406-001-001-00200
000000021357,2406-001-001-01400
000000021361,2406-001-002-00600
000000021370,2406-001-004-01800
000000021382,2406-001-012-04501
000000021418,2409-000-000-01500
000000021428,2410-001-004-00000
000000021429,2410-001-005-00001
000000021430,2410-001-006-00000
000000021431,2410-004-006-00000
000000021437,2410-002-012-00000
000000021438,2410-003-005-00000
000000021440,2410-004-002-00000
000000021441,2410-004-004-00000
000000021445,2411-000-000-00300
000000021446,2411-000-000-00400
000000021450,2411-000-000-00800
000000021451,2411-000-000-00900
000000021453,2411-000-000-01100
000000021454,2411-000-000-01200
000000021455,2411-000-000-01300
000000021458,2411-000-000-01600
000000021459,2411-000-000-01700
000000021460,2411-000-000-01800
000000021473,2411-000-000-03100
000000021487,2411-000-000-04800
000000021495,2412-000-001-00100
000000021500,2412-000-001-00600
000000021509,2412-000-004-00300
000000021515,2412-000-005-00500
000000021516,2412-000-005-00600
000000021519,2412-000-006-00400
000000021523,2412-000-007-00100
000000021524,2412-000-007-00200
000000021525,2412-000-007-00300
000000021528,2412-000-008-00300
000000021542,2414-000-005-01301
000000021550,2414-000-007-03100
000000021564,2414-000-012-05700
000000021565,2414-000-012-05800
000000021578,2414-000-016-04900
000000021580,2414-000-017-06100
000000021585,2414-000-017-08400
000000021589,2414-000-018-08100
000000021600,2414-000-022-07200
000000021685,2416-000-016-01300
000000021702,2417-000-000-00200
000000021703,2417-000-000-00300
000000021705,2417-000-000-00400
000000021706,2417-000-014-00700
000000021707,2417-000-014-00300
000000021709,2417-000-000-01400
000000021710,2417-000-000-30000
000000021713,2417-002-001-00100
000000021720,2417-000-001-01000
000000021721,2417-002-000-00000
000000021724,2417-003-003-00100
000000021726,2417-000-000-00500
000000021727,2417-000-000-00100
000000021733,2417-000-007-00500
000000021736,2417-000-008-00400
000000021737,2417-000-000-00900
000000021738,2417-000-000-01200
000000021752,2418-004-001-00000
000000021754,2418-005-002-00001
000000021762,2419-001-000-00700
000000021766,2419-001-000-01200
000000021792,2420-000-001-02300
000000021797,2420-000-002-01300
000000021799,2420-000-002-01500
000000021816,2421-000-002-00500
000000021817,2421-000-002-00700
000000021818,2421-000-002-00800
000000021819,2421-000-002-01000
000000021821,2421-000-003-00600
000000021822,2421-000-003-00700
000000021825,2421-000-004-00100
000000021828,2421-000-005-00100
000000021842,2421-000-007-00800
000000021850,2421-000-008-00300
000000021852,2421-000-008-00600
000000021862,2423-000-001-01000
000000021865,2423-000-002-01900
000000021866,2423-000-002-02300
000000021868,2423-000-003-02800
000000021869,2423-000-003-02801
000000021870,2423-000-003-02900
000000021873,2423-000-003-03300
000000021874,2423-000-004-03400
000000021875,2423-000-004-03500
000000021880,2424-000-001-00100
000000021881,2424-000-001-00400
000000021882,2424-000-002-00100
000000021886,2424-000-003-00100
000000021898,2424-000-005-00400
000000021902,2424-000-006-00300
000000021903,2424-000-006-00301
000000021911,2424-000-008-00100
000000021912,2424-000-008-00200
000000021915,2424-000-009-00100
000000021928,2425-000-001-00200
000000021940,2425-000-003-01500
000000021942,2425-000-003-01601
000000021943,2425-000-003-01700
000000021944,2425-000-003-01800
000000021946,2425-000-004-02000
000000021951,2426-000-00A-00400
000000021955,2426-000-00C-00100
000000021961,2426-000-00E-00200
000000021991,2426-000-00K-00301
000000021993,2426-000-00K-00400
000000022007,2426-000-00N-00200
000000022011,2426-000-00N-00603
000000022018,2426-000-00P-00300
000000022023,2427-000-001-00200
000000022028,2427-000-001-00600
000000022029,2427-000-001-00601
000000022047,2427-000-003-01900
000000022054,2428-000-002-01000
000000022055,2428-000-002-01100
000000022061,2428-000-003-00301
000000022070,2428-000-004-00400
000000022081,2429-000-001-00600
000000022082,2429-000-001-00700
000000022083,2429-000-001-00800
000000022091,2429-000-002-01600
000000022105,2431-000-004-00701
000000022116,2431-000-009-01900
000000022123,2431-000-010-02400
000000022124,2431-000-010-02500
000000022130,2431-000-011-02901
000000022146,2431-000-013-03700
000000022149,2431-000-015-04500
000000022160,2433-000-001-00600
000000022164,2433-000-002-00900
000000022169,2433-000-003-01800
000000022175,2433-000-003-03000
000000022184,2434-000-005-00300
000000022195,2435-000-001-00200
000000022209,2436-000-00A-00100
000000022213,2436-000-00B-00400
000000022216,2436-000-00B-00300
000000022220,2437-000-00D-00000
000000022221,2437-000-00A-00000
000000022222,2437-000-00B-00000
000000022224,2438-000-00L-00500
000000022225,2438-000-00L-00600
000000022227,2438-000-00L-00700
000000022229,2407-000-005-01203
000000022235,2439-000-003-00600
000000022237,2439-000-004-01000
000000022238,2439-000-004-00800
000000022250,2648-000-001-00000
000000022260,2443-000-001-00100
000000022265,2443-000-002-00300
000000022266,2443-000-002-00400
000000022267,2443-000-002-00401
000000022274,2444-000-007-00000
000000022275,2444-000-008-00000
000000022276,2445-000-001-00100
000000022279,2445-000-002-00500
000000022282,2448-000-000-00100
000000022283,2448-000-003-00000
000000027899,2M/H-414-009-21587
000000031269,2CPP-035-000-20139
000000031447,2M/H-417-000-21727
000000031590,2431-000-013-03501
000000032031,2140-000-002-00087
000000032566,2M/H-735-000-00600
000000032790,2M/H-412-000-21526
000000032813,2M/H-443-000-22260
000000032929,2M/H-420-003-21796
000000033179,2035-000-008-00006
000000033881,2CPP-007-095-21374
000000034094,2431-000-010-02600
000000034819,2M/H-140-000-21195
000000035060,2M/H-420-002-21796
000000035609,2421-000-002-01100
000000035975,2035-000-000-10036
000000036180,2M/H-422-009-21351
000000036195,2M/H-414-009-21556
000000036502,2M/H-436-008-22210
000000036522,2M/H-762-004-21587
000000036662,2CPP-007-099-32457
000000037013,2M/H-443-000-22260
000000037206,2CPP-426-000-21974
000000037723,2CPP-646-000-43126
000000037883,2433-000-002-00500
000000037908,2M/H-420-001-21795
000000038151,2M/H-000-012-21589
000000038331,2M/H-140-000-21191
000000038734,2CPP-007-003-01070
000000038914,2M/H-140-000-21214
000000039023,2M/H-424-001-21911
000000039091,2M/H-417-000-21715
000000039097,2M/H-416-010-21684
000000039363,2M/H-762-001-21587
000000039647,2M/H-436-003-22210
000000039680,2M/H-035-000-20131
000000039692,2CPP-421-001-21842
000000040352,2CPP-007-006-21969
000000040442,2CPP-007-006-00510
000000040726,2CPP-007-007-00700
000000040820,2CPP-007-007-02300
000000041738,2412-000-003-00300
000000041788,2M/H-416-000-21660
000000041951,2CPP-140-000-32823
000000041976,2CPP-010-000-21384
000000042050,2M/H-416-000-21683
000000042360,2CPP-414-000-21573
000000042440,2M/H-422-014-21351
000000042442,2M/H-422-012-21351
000000042443,2M/H-422-011-21351
000000042444,2M/H-422-010-21351
000000042544,2M/H-414-000-21589
000000042732,2M/H-431-003-22101
000000042743,2M/H-416-012-21662
000000042819,2CPP-431-000-22114
000000042842,2M/H-140-000-21194
000000043126,2646-415-004-00600
000000043224,2CPP-012-000-21343
000000043453,2140-000-001-21200
000000043863,2M/H-414-014-21587
000000043864,2M/H-414-013-21587
000000043984,2M/H-421-001-21818
000000043999,2CPP-007-000-21317
000000044104,2M/H-140-000-21190
000000044232,2CPP-443-001-22265
000000044398,2M/H-035-000-20192
000000044410,2414-000-017-06200
000000044478,2M/H-421-002-21816
000000045008,2CPP-414-000-21570
000000062175,2140-000-000-00150
000000062203,2425-000-002-01100
000000062205,2425-000-002-01100
000000062206,2425-000-002-01200
000000062208,2425-000-002-01200
000000062216,2426-000-00K-00200
000000062218,2426-000-00N-00603
000000062219,2426-000-00N-00603
000000062220,2426-000-00N-00603
000000062221,2426-000-00N-00603
000000063209,2CPP-426-000-21973
000000100766,2CPP-417-000-21724
000000102738,2CPP-401-001-21295
000000115455,2M/H-416-000-21682
000000116056,2449-000-001-22287
000000130399,2CPP-440-000-22248
000000130406,2448-000-000-00700
000000130415,2CPP-436-000-42177
000000130419,2140-000-000-00066
000000130667,2CPP-426-001-21973
000000138934,2M/H-431-000-22148
000000138998,2035-000-000-00004
000000138999,2035-000-000-00004
000000139597,2CPP-426-000-22012
000000143953,2429-000-001-00800
000000143954,2429-000-001-00800
000000144344,2423-000-001-21873
000000144346,2428-000-002-00500
000001023888,0083520-0-9900045
000001024061,0083520-0-9900060
000001024922,0083520-0-9900070
000001025029,0083520-0-9900020
000001025650,0083520-0-9900075
000020518795,0200085-0-9900005
000030016120,
000030016134,
000030055160,
000030055232,
000900000143,
000900100193,
000900100204,
002000010465,
002000010476,";
	}
}