using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0057_Real_County_Account_Conversion : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;
		private readonly IRepository _repository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMediator _mediator;
		private readonly IDomainEntityValidator _domainEntityValidator;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0057_Real_County_Account_Conversion(
			IRavenDbRepository ravenDbRepository,
			IRepository repository,
			IUnitOfWork unitOfWork,
			IMediator mediator,
			IDomainEntityValidator domainEntityValidator)
		{
			_ravenDbRepository = ravenDbRepository;
			_repository = repository;
			_unitOfWork = unitOfWork;
			_mediator = mediator;
			_domainEntityValidator = domainEntityValidator;
		}

		public bool CanBeReRun => false;

		public void Update()
		{

			const string jurisdictionKey = "L193";
			const bool setDefaultGeoNumberToNull = true;

			Console.WriteLine(GetType().Name + " starts...");

			var newAccountNumbers = LoadNewAccountNumbers();
			var accountsMappedManually = LoadAccountsMappedManually();

			var accounts = ExistingEnterprisePropertyAccounts(jurisdictionKey);

			var existingAccountNumbers = accounts
				.Select(x => new AccountInfo { AccountNumber = x.AccountNumber, GeoNumber = x.GeoNumber })
				.ToDictionary(x => x.AccountNumber);

			if (!AnyAccountNumberCollisions(jurisdictionKey, existingAccountNumbers, accountsMappedManually))
			{
				UpdateSuitAccounts(jurisdictionKey, newAccountNumbers, accountsMappedManually, setDefaultGeoNumberToNull);
				UpdateBankruptcyAccounts(jurisdictionKey, newAccountNumbers, accountsMappedManually, setDefaultGeoNumberToNull);
				UpdateBatchAccounts(jurisdictionKey, newAccountNumbers, accountsMappedManually);
				UpdateRavenDbAccounts(jurisdictionKey, newAccountNumbers, accounts, existingAccountNumbers, accountsMappedManually);
			}

			Console.WriteLine(GetType().Name + " ends...");
		}

		private static bool AnyAccountNumberCollisions(string jurisdictionKey, Dictionary<string,AccountInfo> existingAccountNumbers,
			IDictionary<string, ManualAccountNumberMap> accountsMappedManually)
		{
			var updatedExistingAccountNumbers = existingAccountNumbers
				.Select(x => GetUpdatedAccountNumber(x.Value.AccountNumber, accountsMappedManually).NewAccountNumber)
				.ToList();

			var duplicateUpdatedAccountNumbers = updatedExistingAccountNumbers
				.GroupBy(x => x)
				.Where(g => g.Count() > 1)
				.Select(g => g.Key)
				.ToList();

			var accountNumberCollisionCount = duplicateUpdatedAccountNumbers.Count;
			if (accountNumberCollisionCount == 0)
			{
				return false;
			}

			Console.WriteLine($"There would be account number collisions if we updated the accounts for {jurisdictionKey}.");
			Console.Error.WriteLine($"There would be {updatedExistingAccountNumbers.Count} updated accounts");
			Console.Error.WriteLine($"There were {accountNumberCollisionCount} account number collisions");
			Console.Error.WriteLine("The following updated accounts would cause collisions:");
			foreach (var duplicateAccountNumber in duplicateUpdatedAccountNumbers)
			{
				Console.Error.WriteLine(duplicateAccountNumber);
			}
			Console.Error.WriteLine();
			return true;
		}

		private void UpdateBatchAccounts(string jurisdictionKey, IDictionary<string, AccountInfo> newAccountNumbers,
			IDictionary<string, ManualAccountNumberMap> accountsMappedManually)
		{
			var numAccountsNotFound = 0;
			var numAccountNumbersChanged = 0;
			var numAccountNumbersNotChanged = 0;
			var numMatchedAccountNumbersNotChanged = 0;
			var numMatchedAccountNumbersChanged = 0;
			var numUnmatchedAccountNumbersChanged = 0;
			var numUnmatchedAccountNumbersNotChanged = 0;

			List<RavenBatch> batches;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session
					.Query<ThisBatchRow, BatchPropertyAccountIdsIndex>()
					.Where(x => x.EnterprisePropertyAccountId.StartsWith(jurisdictionKey))
					.Select(x => x.BatchId);

				var batchIds = session.GetAllFrom(query).ToList().Distinct();

				batches = session.Load<RavenBatch>(batchIds).Values.ToList();
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
				foreach (var batch in batches)
				{

					foreach (var batchPropertyAccount in batch.PropertyAccounts)
					{
						var enterprisePropertyAccountId = new EnterprisePropertyAccountId(batchPropertyAccount.EnterprisePropertyAccountId);

						if (enterprisePropertyAccountId.JurisdictionKey != jurisdictionKey)
						{
							continue;
						}

						var updatedAccountNumber = GetUpdatedAccountNumber(enterprisePropertyAccountId.AccountNumber, accountsMappedManually);

						if (!(updatedAccountNumber.NewAccountNumber is null) &&
						    !newAccountNumbers.ContainsKey(updatedAccountNumber.NewAccountNumber))
						{
							numAccountsNotFound++;

							// when an account is not in the dataload we're using for migration
							// Aeridy wants us to update the account number
							// according to the pattern in the dataload anyway.

							// account number changed, which changes the ravendb key,
							// so we have to remove the old one and then save the new one

							if (enterprisePropertyAccountId.AccountNumber == updatedAccountNumber.NewAccountNumber)
							{
								numUnmatchedAccountNumbersNotChanged++;
								numAccountNumbersNotChanged++;
								continue;
							}

							batchPropertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, updatedAccountNumber.NewAccountNumber);
							numUnmatchedAccountNumbersChanged++;
							numAccountNumbersChanged++;
							continue;
						}

						if (enterprisePropertyAccountId.AccountNumber == updatedAccountNumber.NewAccountNumber)
						{
							numMatchedAccountNumbersNotChanged++;
							numAccountNumbersNotChanged++;
							continue;
						}

						batchPropertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, updatedAccountNumber.NewAccountNumber);
						numMatchedAccountNumbersChanged++;
						numAccountNumbersChanged++;
					}

					session.Store(batch);
				}
				session.SaveChanges("perform Milam County account number conversion");
			}

			Console.WriteLine($"Num batch accounts not found in new dataload: {numAccountsNotFound}");
			Console.WriteLine($"Num batch accounts where account number changed: {numAccountNumbersChanged}");
			Console.WriteLine($"Num matched batch accounts where account number changed: {numMatchedAccountNumbersChanged}");
			Console.WriteLine($"Num unmatched batch accounts where account number changed: {numUnmatchedAccountNumbersChanged}");
			Console.WriteLine($"Num batch accounts not changed: {numAccountNumbersNotChanged}");
			Console.WriteLine($"Num matched batch accounts where account number not changed: {numMatchedAccountNumbersNotChanged}");
			Console.WriteLine($"Num unmatched batch accounts where the account number not changed: {numUnmatchedAccountNumbersNotChanged}");
			Console.WriteLine();

		}

		private void UpdateRavenDbAccounts(string jurisdictionKey, IDictionary<string, AccountInfo> newAccountNumbers, 
			List<EnterprisePropertyAccount> accounts, Dictionary<string,AccountInfo> existingAccountNumbers,
			IDictionary<string, ManualAccountNumberMap> accountsMappedManually)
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

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));
				foreach (var account in accounts)
				{
					var updatedAccountNumber = GetUpdatedAccountNumber(account.AccountNumber, accountsMappedManually);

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
						account.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(jurisdictionKey, account.AccountNumber);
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

					// account number changed, which changes the ravendb key,
					// so we have to remove the old one and then save the new one

					session.Delete<EnterprisePropertyAccount>(account.Id);

					account.AccountNumber = newAccount.AccountNumber;
					account.EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(jurisdictionKey, account.AccountNumber);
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

		private List<EnterprisePropertyAccount> ExistingEnterprisePropertyAccounts(string jurisdictionKey)
		{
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

			return accounts;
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

		private void UpdateBankruptcyAccounts(string jurisdictionKey, IDictionary<string, AccountInfo> newAccountNumbers,
			IDictionary<string, ManualAccountNumberMap> accountsMappedManually, bool setDefaultGeoNumberToNull)
		{
			var numAccountsNotFound = 0;
			var numAccountsUnchanged = 0;
			var numAccountsOnlyGeoChanged = 0;
			var numAccountNumbersChanged = 0;
			var numMatchedAccountNumbersChanged = 0;
			var numUnmatchedAccountNumbersChanged = 0;
			var numTractAccountNumbersChanged = 0;
			var numTractAccountNumbersThatCouldNotBeChanged = 0;
			var accountsUpdated = 0;

			var accounts = _repository
				.ExecuteRawSqlQuery(new BankruptcyAccountsInJurisdictionRawSqlQuery(jurisdictionKey))
				.Select(x => new AccountInfo
				{
					Id = int.Parse(x[nameof(AccountInfo.Id)]),
					AccountNumber = x[nameof(AccountInfo.AccountNumber)],
					GeoNumber = x[nameof(AccountInfo.GeoNumber)]
				})
				.ToList();

			foreach (var accountInfo in accounts)
			{
				var propertyAccount = _mediator.GetBankruptcyPropertyAccount(accountInfo.Id);
				var oldPropertyAccountNumber = propertyAccount.AccountNumber;
				var updatedAccountNumber = GetUpdatedAccountNumber(accountInfo.AccountNumber, accountsMappedManually);
				var accountNumberChanged = (propertyAccount.AccountNumber != updatedAccountNumber.NewAccountNumber);
				var accountNumberInNewAccounts = newAccountNumbers.TryGetValue(updatedAccountNumber.NewAccountNumber, out var newAccount);
				bool geoNumberChanged;

				if (accountNumberInNewAccounts)
				{
					var geoNumbersBothNullOrEmpty = string.IsNullOrEmpty(propertyAccount.GeoNumber) && string.IsNullOrEmpty(newAccount.GeoNumber);
					geoNumberChanged = (!geoNumbersBothNullOrEmpty) && (propertyAccount.GeoNumber != newAccount.GeoNumber);

					if (accountNumberChanged)
					{
						propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
						propertyAccount.AccountNumber = newAccount.AccountNumber;
					}

					if (geoNumberChanged)
					{
						propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;
						propertyAccount.GeoNumber = string.IsNullOrEmpty(newAccount.GeoNumber) ? null : newAccount.GeoNumber;
					}

				}
				else
				{
					// when a suit/bankruptcy account is not in the dataload we're using for migration
					// Aeridy wants us to update the suit/bankruptcy account number, tract account number,
					// and ravendb link according to the pattern in the dataload anyway.

					// If setting a default geoNumber, set it to null if it is not already null or empty
					geoNumberChanged = setDefaultGeoNumberToNull && !string.IsNullOrEmpty(propertyAccount.GeoNumber);

					if (accountNumberChanged)
					{
						propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
						propertyAccount.AccountNumber = updatedAccountNumber.NewAccountNumber;
					}

					if (geoNumberChanged)
					{
						propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;
						propertyAccount.GeoNumber = null;
					}
				}

				if (!accountNumberInNewAccounts)
				{
					numAccountsNotFound++;
				}

				if (!accountNumberChanged)
				{
					if (!geoNumberChanged)
					{
						numAccountsUnchanged++;
					}
					else
					{
						numAccountsOnlyGeoChanged++;
					}
				}

				if (accountNumberChanged)
				{
					numAccountNumbersChanged++;
				}

				if (accountNumberChanged)
				{
					if (accountNumberInNewAccounts)
					{
						numMatchedAccountNumbersChanged++;
					}
					else
					{
						numUnmatchedAccountNumbersChanged++;
					}
				}

				propertyAccount.MigrationStatus = SetMigrationStatus(accountNumberInNewAccounts, accountNumberChanged,
					geoNumberChanged, updatedAccountNumber.ConversionMethod);

				if (accountNumberChanged)
				{
					var notification = UpdateBankruptcyTract(propertyAccount, accountsMappedManually);
					if (notification.IsValid)
					{
						numTractAccountNumbersChanged++;
						propertyAccount.MigrationStatus += " - updated Tract AccountNumber";
					}
					else
					{
						numTractAccountNumbersThatCouldNotBeChanged++;
						propertyAccount.MigrationStatus += " - could not update Tract AccountNumber";
						if (numTractAccountNumbersThatCouldNotBeChanged <= 40)
						{
							Console.Error.WriteLine(notification.ErrorsAndWarnings);
						}
					}
				}

				// Only update the link to the EnterprisePropertyAccount if one already exists.
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					propertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, propertyAccount.AccountNumber);
				}

				if (!ValidateAndSaveBankruptcyTractPropertyAccount(propertyAccount, oldPropertyAccountNumber))
				{
					continue;
				}
				accountsUpdated++;
				if (accountsUpdated % 1000 == 0)
				{
					_unitOfWork.Commit();
				}
			}

			_unitOfWork.Commit();

			Console.WriteLine($"Num client accounts not found in bankruptcies: {numAccountsNotFound}");
			Console.WriteLine($"Num bankruptcy accounts unchanged: {numAccountsUnchanged}");
			Console.WriteLine($"Num bankruptcy accounts where only geo number changed: {numAccountsOnlyGeoChanged}");
			Console.WriteLine($"Num bankruptcy accounts where account number changed: {numAccountNumbersChanged}");
			Console.WriteLine($"Num matched bankruptcy accounts where account number changed: {numMatchedAccountNumbersChanged}");
			Console.WriteLine($"Num unmatched bankruptcy accounts where the account number changed: {numUnmatchedAccountNumbersChanged}");
			Console.WriteLine($"Num bankruptcy Tract account numbers updated: {numTractAccountNumbersChanged}");
			Console.Error.WriteLine($"Num bankruptcy Tract account numbers that could not be updated: {numTractAccountNumbersThatCouldNotBeChanged}");
			Console.WriteLine($"Total accounts updated: {accountsUpdated}");
			Console.WriteLine();
		}

		private static UpdatedAccountNumber GetUpdatedAccountNumber(string accountNumber, IDictionary<string, ManualAccountNumberMap> accountsMappedManually)
		{
			var updatedAccountNumber = new UpdatedAccountNumber();
			var accountsToIgnore = LoadAccountsToIgnore();
			if (accountsToIgnore.Contains(accountNumber))
			{
				updatedAccountNumber.NewAccountNumber = accountNumber;
				updatedAccountNumber.ConversionMethod = "account in ignore list, not changed";
				return updatedAccountNumber;
			}

			if (accountsMappedManually.TryGetValue(accountNumber, out var manualAccountMap))
			{
				updatedAccountNumber.NewAccountNumber = manualAccountMap.NewAccountNumber;
				updatedAccountNumber.ConversionMethod = "account manually mapped";
				return updatedAccountNumber;
			}

			if (!accountNumber.All(char.IsDigit))
			{
				updatedAccountNumber.NewAccountNumber = accountNumber;
				updatedAccountNumber.ConversionMethod = "account contains letters, not changed";
				return updatedAccountNumber;
			}

			updatedAccountNumber.NewAccountNumber = accountNumber.RemoveLeadingZeroes();
			updatedAccountNumber.ConversionMethod = "removed leading zeroes";

			// updatedAccountNumber.NewAccountNumber = accountNumber;
			// updatedAccountNumber.ConversionMethod = "no update";
			
			return updatedAccountNumber;
		}

		private void UpdateSuitAccounts(string jurisdictionKey,
			IDictionary<string, AccountInfo> newAccountNumbers,
			IDictionary<string, ManualAccountNumberMap> accountsMappedManually,
			bool setDefaultGeoNumberToNull)
		{
			var numAccountsNotFound = 0;
			var numAccountsUnchanged = 0;
			var numAccountsOnlyGeoChanged = 0;
			var numAccountNumbersChanged = 0;
			var numMatchedAccountNumbersChanged = 0;
			var numUnmatchedAccountNumbersChanged = 0;
			var numTractAccountNumbersChanged = 0;
			var numTractAccountNumbersThatCouldNotBeChanged = 0;
			var accountsUpdated = 0;

			var accounts = _repository
				.ExecuteRawSqlQuery(new SuitAccountsInJurisdictionRawSqlQuery(jurisdictionKey))
				.Select(x => new AccountInfo
				{
					Id = int.Parse(x[nameof(AccountInfo.Id)]),
					AccountNumber = x[nameof(AccountInfo.AccountNumber)],
					GeoNumber = x[nameof(AccountInfo.GeoNumber)]
				})
				.ToList();

			foreach (var accountInfo in accounts)
			{
				var propertyAccount = _mediator.GetTractPropertyAccount(accountInfo.Id);
				var oldPropertyAccountNumber = propertyAccount.AccountNumber;
				var updatedAccountNumber = GetUpdatedAccountNumber(accountInfo.AccountNumber, accountsMappedManually);
				var accountNumberChanged = (propertyAccount.AccountNumber != updatedAccountNumber.NewAccountNumber);
				var accountNumberInNewAccounts = newAccountNumbers.TryGetValue(updatedAccountNumber.NewAccountNumber, out var newAccount);
				bool geoNumberChanged;

				if (accountNumberInNewAccounts)
				{
					var geoNumbersBothNullOrEmpty = string.IsNullOrEmpty(propertyAccount.GeoNumber) && string.IsNullOrEmpty(newAccount.GeoNumber);
					geoNumberChanged = (!geoNumbersBothNullOrEmpty) && (propertyAccount.GeoNumber != newAccount.GeoNumber);

					if (accountNumberChanged)
					{
						propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
						propertyAccount.AccountNumber = newAccount.AccountNumber;
					}

					if (geoNumberChanged)
					{
						propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;
						propertyAccount.GeoNumber = string.IsNullOrEmpty(newAccount.GeoNumber) ? null : newAccount.GeoNumber;
					}
				}
				else
				{
					// when a suit/bankruptcy account is not in the dataload we're using for migration
					// Aeridy wants us to update the suit/bankruptcy account number, tract account number,
					// and ravendb link according to the pattern in the dataload anyway.

					// If setting a default geoNumber, set it to null if it is not already null or empty
					geoNumberChanged = setDefaultGeoNumberToNull && !string.IsNullOrEmpty(propertyAccount.GeoNumber);

					if (accountNumberChanged)
					{
						propertyAccount.OldAccountNumber = propertyAccount.AccountNumber;
						propertyAccount.AccountNumber = updatedAccountNumber.NewAccountNumber;
					}

					if (geoNumberChanged)
					{
						propertyAccount.OldGeoNumber = propertyAccount.GeoNumber;
						propertyAccount.GeoNumber = null;  // We no longer get the GeoNumber for Real County accounts.
					}
				}

				if (!accountNumberInNewAccounts)
				{
					numAccountsNotFound++;
				}

				if (!accountNumberChanged)
				{
					if (!geoNumberChanged)
					{
						numAccountsUnchanged++;
					}
					else
					{
						numAccountsOnlyGeoChanged++;
					}
				}

				if (accountNumberChanged)
				{
					numAccountNumbersChanged++;
				}

				if (accountNumberChanged)
				{
					if (accountNumberInNewAccounts)
					{
						numMatchedAccountNumbersChanged++;
					}
					else
					{
						numUnmatchedAccountNumbersChanged++;
					}
				}

				propertyAccount.MigrationStatus = SetMigrationStatus(accountNumberInNewAccounts, accountNumberChanged,
					geoNumberChanged, updatedAccountNumber.ConversionMethod);

				if (accountNumberChanged)
				{
					var notification = UpdateSuitTract(propertyAccount, accountsMappedManually);
					if (notification.IsValid)
					{
						numTractAccountNumbersChanged++;
						propertyAccount.MigrationStatus += " - updated Tract AccountNumber";
					}
					else
					{
						numTractAccountNumbersThatCouldNotBeChanged++;
						propertyAccount.MigrationStatus += " - could not update Tract AccountNumber";
						if (numTractAccountNumbersThatCouldNotBeChanged <= 40)
						{
							Console.Error.WriteLine(notification.ErrorsAndWarnings);
						}
					}
				}

				// Only update the link to the EnterprisePropertyAccount if one already exists.
				if (!(propertyAccount.EnterprisePropertyAccountId is null))
				{
					propertyAccount.EnterprisePropertyAccountId = PropertyAccount.TryCreateEnterprisePropertyAccountId(jurisdictionKey, propertyAccount.AccountNumber);
				}

				if (!ValidateAndSaveTractPropertyAccount(propertyAccount, oldPropertyAccountNumber))
				{
					continue;
				}
				accountsUpdated++;
				if (accountsUpdated % 1000 == 0)
				{
					_unitOfWork.Commit();
				}
			}

			_unitOfWork.Commit();

			Console.WriteLine($"Num client accounts not found in suits: {numAccountsNotFound}");
			Console.WriteLine($"Num suit accounts unchanged: {numAccountsUnchanged}");
			Console.WriteLine($"Num suit accounts where only geo number changed: {numAccountsOnlyGeoChanged}");
			Console.WriteLine($"Num suit accounts where account number changed: {numAccountNumbersChanged}");
			Console.WriteLine($"Num matched suit accounts where account number changed: {numMatchedAccountNumbersChanged}");
			Console.WriteLine($"Num unmatched suits where the account number changed: {numUnmatchedAccountNumbersChanged}");
			Console.WriteLine($"Num suit Tract account numbers updated: {numTractAccountNumbersChanged}");
			Console.Error.WriteLine($"Num suit Tract account numbers that could not be updated: {numTractAccountNumbersThatCouldNotBeChanged}");
			Console.WriteLine($"Total accounts updated: {accountsUpdated}");
			Console.WriteLine();
		}

		private static string SetMigrationStatus(bool accountInNewAccounts, bool accountNumberChanged, bool geoNumberChanged, string conversionMethod)
		{
			var migrationStatus = accountInNewAccounts ? "Account Number found in new accounts" : "Account Number not found in new accounts";
			migrationStatus += accountNumberChanged ? " - account changed" : geoNumberChanged ? "- only geo number changed" : " - account unchanged";
			if (accountNumberChanged && !string.IsNullOrEmpty(conversionMethod))
			{
				migrationStatus += $" - {conversionMethod}";
			}

			return migrationStatus;
		}

		private bool ValidateAndSaveBankruptcyTractPropertyAccount(BankruptcyPropertyAccount propertyAccount, string oldPropertyAccountNumber)
		{
			if (propertyAccount is null)
			{
				Console.Error.WriteLine($"Error saving BankruptcyTractPropertyAccount after changing account number for old account number {oldPropertyAccountNumber}. Error: TractPropertyAccount is null");
				return false;
			}

			var notification = _domainEntityValidator.Validate(propertyAccount);

			if (!notification.IsValid)
			{
				Console.Error.WriteLine($"Error validating BankruptcyTractPropertyAccount after changing account number from {oldPropertyAccountNumber} to {propertyAccount.AccountNumber}. Error: {notification.ErrorsAndWarnings}");
				return false;
			}

			notification = _mediator.SaveToSqlServer(propertyAccount).ToNotification();
			if (!notification.IsValid)
			{
				_unitOfWork.Reinitialize();
				Console.Error.WriteLine($"Error saving BankruptcyTractPropertyAccount after changing account number from {oldPropertyAccountNumber} to {propertyAccount.AccountNumber}. Error: {notification.ErrorsAndWarnings}");
				return false;
			}
			return true;
		}

		private bool ValidateAndSaveTractPropertyAccount(TractPropertyAccount propertyAccount, string oldPropertyAccountNumber)
		{
			if (propertyAccount is null)
			{
				Console.Error.WriteLine($"Error saving TractPropertyAccount after changing account number for old account number {oldPropertyAccountNumber}. Error: TractPropertyAccount is null");
				return false;
			}

			var notification = _domainEntityValidator.Validate(propertyAccount);

			if (!notification.IsValid)
			{
				Console.Error.WriteLine($"Error validating TractPropertyAccount after changing account number from {oldPropertyAccountNumber} to {propertyAccount.AccountNumber}. Error: {notification.ErrorsAndWarnings}");
				return false;
			}

			notification = _mediator.SaveToSqlServer(propertyAccount).ToNotification();
			if (!notification.IsValid)
			{
				_unitOfWork.Reinitialize();
				Console.Error.WriteLine($"Error saving TractPropertyAccount after changing account number from {oldPropertyAccountNumber} to {propertyAccount.AccountNumber}. Error: {notification.ErrorsAndWarnings}");
				return false;
			}
			return true;
		}

		private Notification UpdateBankruptcyTract(BankruptcyPropertyAccount propertyAccount, IDictionary<string, ManualAccountNumberMap> accountsMappedManually)
		{
			var notification = new Notification();
			var tract = propertyAccount.BankruptcyTract;
			var oldTractAccountNumber = tract.AccountNumber;
			var parts = tract.AccountNumber.Split('/');
			var updatedOldAccountNumber = GetUpdatedAccountNumber(propertyAccount.OldAccountNumber, accountsMappedManually);
			var key = parts.FirstOrDefault(x => GetUpdatedAccountNumber(x, accountsMappedManually).NewAccountNumber == updatedOldAccountNumber.NewAccountNumber);
			if (key is null)
			{
				// old number is not in the tract account number
				notification.Add(
						Notification.ErrorFor(
							$"Bankruptcy tract not updated. The property account number is not in the tract account number:  { propertyAccount.AccountNumber }"
						));
				return notification;
			}

			var idx = parts.IndexOf(key);
			if (idx == -1)
			{
				// old number is not in the tract account number
				notification.Add(
                    Notification.ErrorFor(
                            $"Bankruptcy tract not updated. The property account number is not in the tract account number:  { propertyAccount.AccountNumber }"
						));
				return notification;
			}

			parts[idx] = GetUpdatedAccountNumber(propertyAccount.AccountNumber, accountsMappedManually).NewAccountNumber;
			tract.AccountNumber = parts.Join("/");

			notification.Add(ValidateAndSaveBankruptcyTract(tract, oldTractAccountNumber));

			return notification;
		}

		private Notification UpdateSuitTract(TractPropertyAccount propertyAccount, IDictionary<string, ManualAccountNumberMap> accountsMappedManually)
		{
			var notification = new Notification();
			var tract = propertyAccount.Tract;
			var oldTractAccountNumber = tract.AccountNumber;
			var parts = tract.AccountNumber.Split('/');
			var updatedOldAccountNumber = GetUpdatedAccountNumber(propertyAccount.OldAccountNumber, accountsMappedManually);
			var key = parts.FirstOrDefault(x => GetUpdatedAccountNumber(x, accountsMappedManually).NewAccountNumber == updatedOldAccountNumber.NewAccountNumber);
			if (key is null)
			{
				// old number is not in the tract account number
				notification.Add(
                    Notification.ErrorFor(
                            $"Suit tract not updated. The property account number is not in the tract account number:  { propertyAccount.AccountNumber }"
						));
				return notification;
			}

			var idx = parts.IndexOf(key);
			if (idx == -1)
			{
				// old number is not in the tract account number
				notification.Add(
                    Notification.ErrorFor(
                            $"Suit tract not updated. The property account number is not in the tract account number:  { propertyAccount.AccountNumber }"
						));
				return notification;
			}

			parts[idx] = GetUpdatedAccountNumber(propertyAccount.AccountNumber, accountsMappedManually).NewAccountNumber;
			tract.AccountNumber = parts.Join("/");

			notification.Add(ValidateAndSaveTract(tract, oldTractAccountNumber));

			return notification;
		}

		private Notification ValidateAndSaveBankruptcyTract(BankruptcyTract tract, string oldTractAccountNumber)
		{
			var notification = new Notification();
			var innerNotification = _domainEntityValidator.Validate(tract);

			if (!innerNotification.IsValid)
			{
				return new Notification(new NotificationMessage(
					NotificationSeverity.Error,
					$"Error validating BankruptcyTract after changing Tract Account Number from {oldTractAccountNumber} to {tract.AccountNumber} in Case {tract.BankruptcyCase.CaseNumber}. Error: {innerNotification.ErrorsAndWarnings}")
				);
			}

			innerNotification = _mediator.SaveToSqlServer(tract).ToNotification();

			if (!innerNotification.IsValid)
			{
				_unitOfWork.Reinitialize();

				return new Notification(new NotificationMessage(
					NotificationSeverity.Error,
					$"Error saving Bankruptcy Tract with Tract Account Number {tract.AccountNumber} in Case {tract.BankruptcyCase.CaseNumber}. Error: {innerNotification.ErrorsAndWarnings}")
				);
			}

			return notification;
		}

		private Notification ValidateAndSaveTract(Tract tract, string oldTractAccountNumber)
		{
			var notification = new Notification();
			var innerNotification = _domainEntityValidator.Validate(tract);

			if (!innerNotification.IsValid)
			{
				return new Notification(new NotificationMessage(
						NotificationSeverity.Error,
						$"Error validating Tract after changing Tract Account Number from {oldTractAccountNumber} to {tract.AccountNumber} in Case {tract.Case.ControlNumber}. Error: {innerNotification.ErrorsAndWarnings}")
					);
			}

			var alert = _mediator.SaveToSqlServer(tract);

			if (!alert.IsSuccess())
			{
				_unitOfWork.Reinitialize();

				return new Notification(new NotificationMessage(
						NotificationSeverity.Error,
						$"Error saving Tract with Tract Account Number {tract.AccountNumber} in Case {tract.Case.ControlNumber}. Error: {innerNotification.ErrorsAndWarnings}")
					);
			}

			return notification;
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

		private const string AccountsToIgnore = "";

		private const string AccountsManuallyMapped = "";

		private const string NewAccountNumbers = @"10031,
10032,
10044,
10049,
10075,
10078,
10083,
10098,
10132,
10155,
10161,
10167,
1018,
10182,
10184,
1019,
1020,
10218,
10236,
10274,
10294,
10295,
10301,
10322,
10324,
10325,
10326,
10335,
1035,
10391,
10396,
10400,
10403,
10407,
10414,
10433,
10449,
1046,
10475,
10476,
10504,
10518,
1066,
1067,
1076,
1078,
1079,
1080,
1086,
1092,
1095,
1127,
1139,
1180,
1189,
1190,
1215,
1233,
1247,
1252,
1253,
1283,
1299,
1313,
1319,
1330,
1355,
1366,
1370,
1372,
1378,
1426,
1434,
1448,
1503,
1506,
15183,
15216,
15247,
15252,
15264,
15289,
1541,
1542,
15421,
1545,
15478,
15479,
1549,
15515,
15516,
15524,
1555,
1557,
15634,
15637,
15641,
15646,
15649,
15666,
15674,
15680,
15681,
15734,
15744,
15759,
15766,
15784,
15795,
1580,
15816,
15827,
15912,
15914,
15915,
15918,
15926,
15929,
15946,
15947,
15952,
15956,
1596,
15964,
15970,
15971,
15982,
15984,
1610,
1611,
1616,
1617,
1618,
1691,
1692,
1709,
17202,
17204,
17249,
17250,
17251,
17266,
17286,
17294,
17330,
17336,
17343,
1735,
17351,
17359,
1736,
17399,
17403,
17413,
17422,
17437,
17452,
17456,
17457,
17458,
17510,
17511,
17514,
17518,
17546,
1756,
17571,
17594,
17599,
17601,
17603,
1776,
1873,
1876,
1891,
1892,
1905,
19340,
19341,
19342,
19343,
19351,
19352,
19358,
19359,
19364,
19373,
19378,
19381,
19385,
19397,
19399,
19400,
19402,
19479,
19509,
19511,
19550,
19606,
19618,
19621,
19635,
19680,
1977,
1979,
1980,
19835,
19841,
19864,
19886,
19896,
19910,
1992,
19925,
19949,
19951,
1996,
19961,
19974,
19981,
19999,
20001,
20004,
20117,
20118,
20119,
20126,
20129,
20134,
20161,
20192,
20208,
20227,
20228,
2023,
20234,
20249,
2025,
20282,
20286,
20297,
2031,
20315,
20332,
20344,
20346,
20347,
20349,
20365,
20367,
20377,
20378,
20379,
20381,
20382,
2039,
20452,
2046,
2047,
20472,
20477,
20478,
20487,
20496,
20515,
20538,
20540,
20544,
20545,
20556,
20557,
20590,
20607,
20608,
20626,
20627,
20628,
2065,
2066,
20660,
20665,
20666,
20667,
20668,
20684,
20685,
20686,
20687,
20697,
2070,
20707,
2071,
2074,
20741,
20749,
2075,
20758,
2077,
20792,
20804,
20809,
20815,
20816,
20818,
20826,
20839,
20887,
20892,
20912,
20931,
20945,
20977,
20984,
20986,
20987,
20988,
20989,
20995,
20996,
20997,
20998,
21016,
21024,
21053,
2108,
2110,
2121,
2122,
2123,
2124,
2143,
2144,
2145,
2146,
2150,
2151,
2167,
2172,
2173,
2174,
2175,
2179,
2182,
2216,
2223,
2310,
2341,
2346,
2347,
2349,
2357,
2361,
2362,
2377,
2379,
2381,
2395,
2418,
2423,
2444,
2445,
2468,
2593,
2608,
2615,
2617,
2637,
2638,
2650,
2694,
2721,
2736,
2742,
2743,
2744,
2745,
2746,
2770,
2778,
2793,
2891,
2892,
2893,
2902,
2909,
2910,
2913,
2914,
2918,
2920,
2928,
2929,
2931,
2951,
2956,
2968,
2993,
3004,
3009,
3014,
3027,
3033,
3036,
3040,
3047,
3086,
3144,
3161,
3162,
3197,
3208,
3213,
3236,
3286,
3287,
3291,
3299,
3308,
3335,
3350,
3358,
3360,
3368,
3369,
3380,
3381,
3391,
3398,
3405,
3407,
3417,
3470,
3471,
3473,
3474,
3477,
3485,
3486,
3502,
3516,
3548,
3553,
3571,
3579,
3584,
3586,
3608,
3623,
3628,
3633,
3637,
3669,
3675,
3679,
3692,
3709,
3737,
3743,
3764,
3793,
3797,
3802,
3825,
3827,
3840,
3850,
3853,
3855,
3859,
3860,
3861,
3869,
3870,
3871,
3876,
3877,
3880,
3882,
3885,
3888,
3909,
3910,
3922,
3933,
3944,
3945,
3962,
3965,
3967,
3969,
3970,
3984,
3992,
4006,
4007,
4008,
4068,
4069,
4088,
4143,
4156,
4195,
4203,
4213,
4221,
4238,
4259,
4306,
4309,
4310,
4355,
4356,
4357,
4392,
4394,
4397,
4398,
4422,
4428,
4436,
4461,
4462,
4471,
4473,
4478,
4480,
4491,
4500,
4502,
4509,
4510,
4511,
4519,
4529,
4532,
4533,
4535,
4536,
4562,
4578,
4579,
4580,
4583,
4584,
4585,
4586,
4590,
4602,
4621,
4652,
4653,
4676,
4677,
4678,
4687,
4695,
4729,
4753,
4757,
4773,
4774,
4775,
4776,
4778,
4782,
4783,
4786,
4797,
4798,
4799,
4802,
4806,
4841,
4881,
4884,
4917,
4947,
4948,
4958,
4959,
4976,
4979,
5009,
5028,
5045,
5128,
5132,
5140,
5181,
5240,
5284,
5308,
5311,
5312,
5323,
5324,
5328,
5345,
5376,
5398,
5399,
5448,
5469,
5480,
5491,
5499,
5514,
5517,
5522,
5530,
5533,
5538,
5539,
5540,
5541,
5605,
5606,
5607,
5608,
5620,
5628,
5633,
5636,
5637,
5641,
5644,
5663,
5668,
5707,
5718,
5719,
5720,
5764,
5823,
5929,
5933,
5934,
5939,
5949,
5974,
5983,
5987,
5988,
5989,
5994,
6014,
6015,
6025,
6037,
6038,
6066,
6067,
6068,
6078,
6080,
6108,
6109,
6111,
6112,
6113,
6114,
6115,
6116,
6117,
6118,
6171,
6177,
6190,
6260,
6261,
6262,
6263,
6264,
6265,
6267,
6268,
6325,
6326,
6420,
6426,
6427,
6455,
6456,
6457,
6506,
6511,
6512,
6514,
6516,
6521,
6522,
6529,
6534,
6537,
6541,
6578,
6607,
6617,
6631,
6635,
6638,
6649,
6668,
6669,
6693,
6698,
6702,
6703,
6707,
6718,
6748,
6775,
6776,
6781,
6810,
6811,
6816,
6821,
6822,
6831,
6839,
6840,
6841,
6842,
6851,
6859,
6868,
6869,
6870,
6895,
6896,
6897,
6898,
6899,
6933,
6938,
6939,
6951,
6952,
7029,
7036,
7052,
7055,
7090,
7140,
7166,
7182,
7201,
7202,
7209,
7244,
7245,
7281,
7282,
7329,
7330,
7359,
7367,
7370,
7371,
7378,
7382,
7403,
7409,
7415,
7418,
7420,
7423,
7433,
7441,
7446,
7456,
7473,
7474,
7526,
7528,
7529,
7530,
7531,
7532,
7533,
7535,
7537,
7558,
7563,
7566,
7603,
7629,
7663,
7669,
7680,
7696,
7713,
7714,
7715,
7736,
7737,
7755,
7761,
7787,
7797,
7807,
7810,
7811,
7813,
7814,
7846,
7849,
7862,
7877,
7889,
7892,
7900,
7937,
7940,
7945,
7947,
7948,
7949,
7951,
7954,
7965,
7966,
7967,
7973,
7974,
7981,
7987,
7988,
7989,
7993,
7996,
7997,
7999,
8000,
8001,
8030,
8032,
8096,
8145,
8146,
8149,
8150,
8151,
8152,
8163,
8174,
8175,
8182,
8183,
8199,
8207,
8272,
8274,
8287,
8306,
8315,
8319,
8325,
8375,
8376,
8377,
8380,
8381,
8382,
8385,
8386,
8388,
8389,
8392,
8395,
8396,
8402,
8403,
8413,
8416,
8417,
8419,
8433,
8449,
8452,
8453,
8482,
8488,
8491,
8518,
8526,
8533,
8572,
8579,
8582,
8596,
8608,
8659,
8661,
8662,
8665,
8671,
8675,
8678,
8715,
8718,
8719,
8722,
8731,
8732,
8751,
8786,
9145,
9146,
9148,
9156,
9162,
9163,
9176,
9179,
9188,
9210,
9212,
9213,
9216,
9227,
9233,
9272,
9276,
9282,
9286,
9287,
9292,
9297,
9298,
9306,
9309,
9316,
9318,
9319,
9325,
9332,
9333,
9334,
9336,
9339,
9340,
9341,
9342,
9353,
9360,
9361,
9365,
9375,
9376,
9377,
9380,
9382,
9383,
9388,
9412,
9417,
9418,
9419,
9420,
9424,
9425,
9428,
9429,
9430,
9432,
9435,
9436,
9437,
9439,
9442,
9443,
9455,
9456,
9458,
9463,
9469,
9476,
9479,
9498,
9506,
9507,
9508,
9512,
9514,
9521,
9523,
9525,
9534,
9536,
9539,
9541,
9544,
9545,
9547,
9549,
9550,
9551,
9552,
9555,
9557,
9564,
9578,
9580,
9581,
9582,
9588,
9589,
9590,
9599,
9603,
9604,
9607,
9608,
9609,
9612,
9613,
9615,
9616,
9618,
9619,
9620,
9623,
9624,
9627,
9628,
9631,
9635,
9636,
9637,
9638,
9639,
9644,
9646,
9648,
9651,
9652,
9666,
9674,
9675,
9683,
9704,
9708,
9709,
9710,
9712,
9713,
9716,
9717,
9722,
9735,
9737,
9743,
9745,
9761,
9762,
9764,
9783,
9795,
9806,
9808,
9837,
9838,
9874,
9878,
9893,
9917,
9925,
9926,
9929,
9935,
9942,
9943,
9944,
9945,
9950,
9951,
9952,
9953,
9954,
9955,
9960,
9961,
9962,
9963,
9964,
9965,
9967,
9973,
9974,
9995,";
	}
}