using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.SubstantialList;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.SubstantialAccountService
{
	[UsedImplicitly]
	public class SubstantialListAccountServiceOrderTests
	{
		[TestFixture]
		public class When_asked_to_OrderInsideRaven : SubcutaneousIntegrationTestBase
		{
			private EnterprisePropertyAccount[] _unsortedData;
			private SubstantialListAccountData _substantialListAccountData;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_substantialListAccountData = new SubstantialListAccountData();
				_unsortedData = _substantialListAccountData.CreateRandomData();
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByAccountNumber__Should_sort_the_data_by_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.AccountNumber;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByName__Should_sort_the_data_by_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.Name;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_True___Should_sort_the_data_by_CurrentWorkableDelinquentTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				queryModel.NonDelinquent = Option_IncludeExclude.Exclude;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.CurrentWorkableDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_False___Should_sort_the_data_by_CurrentWorkableTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.CurrentWorkableTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_True___Should_sort_the_data_by_CurrentDelinquentTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				queryModel.NonDelinquent = Option_IncludeExclude.Exclude;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.CurrentDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_True_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_False___Should_sort_the_data_by_CurrentTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.CurrentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_True___Should_sort_the_data_by_NextWorkableDelinquentTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				queryModel.NonDelinquent = Option_IncludeExclude.Exclude;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.NextWorkableDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_True_and_OnlyDelinquent_is_False___Should_sort_the_data_by_NextWorkableTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.NextWorkableTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_True___Should_sort_the_data_by_NextDelinquentTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				queryModel.NonDelinquent = Option_IncludeExclude.Exclude;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.NextDelinquentTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDueDesc_and_CurrentCalculationMonth_is_False_and_ExcludeAccountsWithNoAttorneyFees_is_False_and_OnlyDelinquent_is_False___Should_sort_the_data_by_NextTotalDue_then_OwnerName_then_AccountNumber()
			{
				var queryModel = _substantialListAccountData.CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				queryModel.NonDelinquent = Option_IncludeExclude.Include;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.NextTotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			private static IEnumerable<PropertyAccountRowWithFilterLog> GetResult(SubstantialListQueryModel queryModel)
			{
				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				using (var session = ravenDbRepository.OpenSessionForQuery)
				{
					var propertyAccountRows = session.Query<PropertyAccountRow, PropertyAccountIndex>()
						.Where(x => x.JurisdictionKey == SubstantialListAccountData.JurisdictionKey);
					var query = propertyAccountRows.OrderInRaven(queryModel)
						.OfType<EnterprisePropertyAccount>();

					var result = session.GetAllFrom(query, uint.MaxValue).ToList();
					return result.ToPropertyAccountRows().ToList();
				}
			}

			private static void CheckResult(IEnumerable<PropertyAccountRow> result, IEnumerable<EnterprisePropertyAccount> original)
			{
				var actual = result.Select(x => x.EnterprisePropertyAccountId).ToArray();
				var expected = original.Select(x => x.EnterprisePropertyAccountId).ToArray();
				actual.ShouldContainAllInOrder(expected);
			}
		}

		[TestFixture]
		public class When_asked_to_OrderOutsideRaven : SubcutaneousIntegrationTestBase
		{
			private EnterprisePropertyAccount[] _unsortedData;
			private Random _rand;
			private int _enterpriseId = 1;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_rand = new Random();
				_unsortedData = CreateRandomData();
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByAccountNumber__Should_sort_the_data_by_AccountNumber()
			{
				var queryModel = CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.AccountNumber;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByName__Should_sort_the_data_by_OwnerName_then_AccountNumber()
			{
				var queryModel = CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.Name;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			[Test][Retry(2)]
			public void Given_asked_to_SortByTotalDue__Should_sort_the_data_by_OwnerName_then_AccountNumber()
			{
				var queryModel = CreateRandomQueryModel();
				queryModel.SortBy = Option_SortBy.TotalDueDescending;
				var result = GetResult(queryModel);
				var expected = _unsortedData.OrderByDescending(x => x.TotalDue).ThenBy(x => x.OwnerName).ThenBy(x => x.AccountNumber).ToArray();
				CheckResult(result, expected);
			}

			// ReSharper disable once ReturnTypeCanBeEnumerable.Local
			private List<EnterprisePropertyAccount> GetResult(SubstantialListQueryModel queryModel)
			{
				var result = FilterIEnumerableOfEnterprisePropertyAccounts.OrderOutsideRaven(_unsortedData, queryModel).ToList();
				return result;
			}

			private EnterprisePropertyAccount[] CreateRandomData()
			{
				var unsortedData = Enumerable.Range(0, 100).Select(x => CreateRandomPropertyAccountRow());
				return unsortedData.ToArray();
			}

			private EnterprisePropertyAccount CreateRandomPropertyAccountRow()
			{
				var names = new[] { "bob", "mary", "john" };
				// ReSharper disable once StringLiteralTypo
				const string accountNumbers = "abcdef";
				var enterprisePropertyAccount = new EnterprisePropertyAccount
				                         {
					                         JurisdictionKey = "L"+_enterpriseId++,
											 MvbaOwner = new Owner{ Name = names[_rand.Next(0, names.Length)]},
					                         AccountNumber = accountNumbers.Substring(_rand.Next(0, accountNumbers.Length), 1) + _enterpriseId
				                         };

				var decimalProperties = typeof(EnterprisePropertyAccount).GetProperties()
					.Where(x => x.CanWrite)
					.Where(x => x.PropertyType == typeof(decimal))
					.ToArray();
				foreach (var property in decimalProperties)
				{
					decimal value = _rand.Next(100, 1000);
					property.SetValue(enterprisePropertyAccount, value);
				}
				return enterprisePropertyAccount;
			}

			private static void CheckResult(IEnumerable<EnterprisePropertyAccount> result, IEnumerable<EnterprisePropertyAccount> original)
			{
				var actual = result.Select(x => x.EnterprisePropertyAccountId).ToArray();
				var expected = original.Select(x => x.EnterprisePropertyAccountId).ToArray();
				actual.ShouldContainAllInOrder(expected);
			}

			private SubstantialListQueryModel CreateRandomQueryModel()
			{
                var boolProperties = typeof(SubstantialListQueryModel).GetProperties()
					.Where(x => x.PropertyType == typeof(bool))
					.Where(x=>x.CanWrite)
					.ToArray();
				var queryModel = new SubstantialListQueryModel();
				foreach (var property in boolProperties.Where(x => GetRandomBool()))
				{
					property.SetValue(queryModel, true);
				}
				return queryModel;
                bool GetRandomBool() => (_rand.Next() & 1) == 1;
            }
		}
	}
}