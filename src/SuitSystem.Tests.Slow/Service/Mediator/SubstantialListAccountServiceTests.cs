using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Web.Tests.Service.SubstantialAccountService;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Hold = SuitSystem.Core.Domain.Hold;


namespace SuitSystem.Tests.Slow.Service.Mediator
{
	[UsedImplicitly]
	public class SubstantialListAccountServiceTests
	{
		private static void VerifyResult_Exclude(SubstantialListQueryModel queryModel, IEnumerable<string> accountsThatShouldNotBePresent)
		{
			var substantialListAccountService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
			var response = substantialListAccountService.Get(queryModel, null);
			var returnedAccounts = response.List.Select(x => x.AccountNumber).ToHashSet();
			var present = accountsThatShouldNotBePresent.Where(x => returnedAccounts.Contains(x)).ToList();
			present.Count.ShouldBeEqualTo(0, "Result should not contain account(s): " + string.Join(", ", present));
			response.List.Count.ShouldBeGreaterThan(0, "Should have returned other accounts.");
		}

		private static void VerifyResult_Include(SubstantialListQueryModel queryModel, ICollection<string> accountsThatShouldBePresent)
		{
			var substantialListAccountService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
			var response = substantialListAccountService.Get(queryModel, null);
			var returnedAccounts = response.List.Select(x => x.AccountNumber).ToHashSet();
//			Console.WriteLine(String.Join(", ", accountsThatShouldBePresent));
			var present = accountsThatShouldBePresent.Where(x => returnedAccounts.Contains(x)).ToList();
			present.Count.ShouldBeEqualTo(accountsThatShouldBePresent.Count, "Result should contain account(s): " + string.Join(", ", present));
			response.List.Count.ShouldBeGreaterThan(accountsThatShouldBePresent.Count, "Should have returned other accounts too.");
		}

		private static void VerifyResult_Only(SubstantialListQueryModel queryModel, IList<string> accountsThatShouldBePresent)
		{
			var substantialListAccountService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
			var response = substantialListAccountService.Get(queryModel, null);
			var returnedAccounts = response.List.Select(x => x.AccountNumber).ToHashSet();
			var missing = accountsThatShouldBePresent.Where(x => !returnedAccounts.Contains(x)).ToList();
			missing.Count.ShouldBeEqualTo(0, "Result should contain account(s): " + string.Join(", ", missing));
			var unexpected = response.List.Select(x => x.AccountNumber).Except(accountsThatShouldBePresent).ToList();
			unexpected.Count.ShouldBeEqualTo(0, "Should not have returned other accounts: " + unexpected.Join(", "));
		}

		private static SubstantialListQueryModel GetSubstantialListQueryModel(IEnumerable<EnterprisePropertyAccount> accounts)
		{
			var mediator = IoCUtility.GetInstance<IMediator>();
			var jurisdictionKey = accounts.First().JurisdictionKey;

			var queryModel = new SubstantialListQueryModel
			{
				TaxCalculationMonth = 4,
				TaxCalculationYear = 2016,
				Jurisdiction = mediator.GetJurisdiction(jurisdictionKey),
				PageNumber = 0,
				PageSize = 3000,
				ReportByAccountNumber = true,
				SubjurisdictionKeys = new List<string>()
			};
			return queryModel;
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__active_suits : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				if (accounts.All(x => string.IsNullOrEmpty(x.GetSuitCauseNumber())))
				{
					var account = accounts.First();
					account.SetSuitCauseNumber("abc123", InformationSource.MVBA);
				}

				_expected = accounts
					.Where(x => !string.IsNullOrEmpty(x.GetSuitCauseNumber()))
					.Select(x=>x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Suits_is_set_to_Exclude__should_not_return_accounts_with_suits()
			{
				_queryModel.Suits = Option_IncludeExcludeOnly.Exclude;

				
				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Suits_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.Suits = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Suits_is_set_to_Only__should_only_return_accounts_with_suit()
			{
				_queryModel.Suits = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__bankruptcies : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				if (accounts.All(x => string.IsNullOrEmpty(x.GetBankruptcyCaseNumber())))
				{
					var account = accounts.First();
					account.SetBankruptcyCaseNumber("abc123", InformationSource.MVBA);
				}

				_expected = accounts
					.Where(x => !string.IsNullOrEmpty(x.GetBankruptcyCaseNumber()))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_set_to_Exclude__should_not_return_bankruptcy_accounts()
			{
				_queryModel.Bankruptcies = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.Bankruptcies = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__specific_subjurisdiction : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private List<string> _allSubjurisdictions;
			private string _selectedSubjurisdiction;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_allSubjurisdictions = accounts
					.SelectMany(x => x.SubjurisdictionKeys)
					.Distinct()
					.ToList();
				_selectedSubjurisdiction = _allSubjurisdictions.First();

				_expected = accounts
					.Where(x => x.SubjurisdictionKeys.Count == 1 && x.SubjurisdictionKeys.Contains(_selectedSubjurisdiction))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_all_but_one_subjurisdiction_is_selected__should_not_return_accounts_with_that_subjurisdiction()
			{
				_queryModel.SelectSubjurisdictions = true;
				_queryModel.SubjurisdictionKeys = _allSubjurisdictions.Where(x=>x != _selectedSubjurisdiction).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_all_subjurisdictions_are_selected__should_include_all_accounts()
			{
				_queryModel.SelectSubjurisdictions = true;
				_queryModel.SubjurisdictionKeys = _allSubjurisdictions;

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__filter_on_a_subjurisdiction : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private List<string> _allSubjurisdictions;
			private string _selectedSubjurisdiction;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_allSubjurisdictions = accounts
					.SelectMany(x => x.SubjurisdictionKeys)
					.GroupBy(x=>x)
					.OrderBy(x=>x.Count())
					.Select(x=>x.Key)
					.ToList();
				_selectedSubjurisdiction = _allSubjurisdictions.Last();

				_expected = accounts
					.Where(x => x.SubjurisdictionKeys.Contains(_selectedSubjurisdiction))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_a_subjurisdiction_is_selected_for_filtering__should_only_return_accounts_with_that_subjurisdiction()
			{
				_queryModel.FilterBySubjurisdictionKey = _selectedSubjurisdiction;

				VerifyResult_Only(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_no_subjurisdictions_are_selected__should_include_all_accounts()
			{
				_queryModel.FilterBySubjurisdictionKey = null;
				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__filter_on_a_hold : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private List<string> _allHolds;
			private string _selectedHold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_allHolds = accounts
					.SelectMany(x => x.HoldKeys)
					.GroupBy(x=>x)
					.OrderBy(x=>x.Count())
					.Select(x=>x.Key)
					.ToList();
				_selectedHold = _allHolds.Last();

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_selectedHold))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_a_hold_is_selected_for_filtering__should_only_return_accounts_with_that_hold()
			{
				_queryModel.FilterByHold = _selectedHold;

				VerifyResult_Only(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_no_holds_are_selected__should_include_all_accounts()
			{
				_queryModel.FilterByHold = null;
				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__filter_on_a_property_type : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private List<string> _allPropertyTypes;
			private string _selectedPropertyType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_allPropertyTypes = accounts
					.Select(x => x.PropertyType)
					.GroupBy(x=>x)
					.OrderBy(x=>x.Count())
					.Select(x=>x.Key)
					.ToList();
				_selectedPropertyType = _allPropertyTypes.Last();

				_expected = accounts
					.Where(x => x.PropertyType == _selectedPropertyType)
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_a_property_type_is_selected_for_filtering__should_only_return_accounts_with_that_property_type()
			{
				_queryModel.FilterByPropertyType = _selectedPropertyType;

				VerifyResult_Only(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_no_property_types_are_selected__should_include_all_accounts()
			{
				_queryModel.FilterByPropertyType = null;
				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__property_type__real : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				_propertyAccountType = PropertyAccountType.Real;
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = _propertyAccountType.Key;
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = PropertyAccountType.Real.Key;
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
					account.PropertyType = PropertyAccountType.Other.Key;
				}

				_expected = accounts
					.Where(x => x.PropertyType == _propertyAccountType.Key)
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_property_type__Real__is_set_to_Exclude__should_not_return_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_property_type__Real__is_set_to_Include__should_include_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__property_type__personal : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				_propertyAccountType = PropertyAccountType.Personal;
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = _propertyAccountType.Key;
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = PropertyAccountType.Real.Key;
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
					account.PropertyType = PropertyAccountType.Other.Key;
				}

				_expected = accounts
					.Where(x => x.PropertyType == _propertyAccountType.Key)
					.Select(x => x.AccountNumber)
					.ToList();
                DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_property_type__Personal__is_set_to_Exclude__should_not_return_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_property_type__Personal__is_set_to_Include__should_include_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__property_type__oil : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				_propertyAccountType = PropertyAccountType.Oil;
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = _propertyAccountType.Key;
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = PropertyAccountType.Real.Key;
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
					account.PropertyType = PropertyAccountType.Other.Key;
				}

				_expected = accounts
					.Where(x => x.PropertyType == _propertyAccountType.Key)
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_property_type__Oil__is_set_to_Exclude__should_not_return_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_property_type__Oil__is_set_to_Include__should_include_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__property_type__mobile_home : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				_propertyAccountType = PropertyAccountType.MobileHome;
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = _propertyAccountType.Key;
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = PropertyAccountType.Real.Key;
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
					account.PropertyType = PropertyAccountType.Other.Key;
				}

				_expected = accounts
					.Where(x => x.PropertyType == _propertyAccountType.Key)
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_property_type__Mobile_Home__is_set_to_Exclude__should_not_return_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_property_type__Mobile_Home__is_set_to_Include__should_include_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__property_type__other : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				_propertyAccountType = PropertyAccountType.Other;
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = _propertyAccountType.Key;
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = PropertyAccountType.Real.Key;
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
					account.PropertyType = PropertyAccountType.Other.Key;
				}

				_expected = accounts
					.Where(x => x.PropertyType == _propertyAccountType.Key)
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_property_type__Other__is_set_to_Exclude__should_not_return_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_property_type__Other__is_set_to_Include__should_include_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__property_type__unknown : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				_propertyAccountType = PropertyAccountType.Unknown;
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = _propertyAccountType.Key;
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
					account.PropertyType = PropertyAccountType.Real.Key;
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
					account.PropertyType = PropertyAccountType.Other.Key;
				}

				_expected = accounts
					.Where(x => x.PropertyType == _propertyAccountType.Key)
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_property_type__Unknown__is_set_to_Exclude__should_not_return_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_property_type__Unknown__is_set_to_Include__should_include_accounts_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__ad_litigation : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("AD Litigation");
				if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
					account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_AD_Litigation_is_set_to_Exclude__should_not_return_accounts_with_AD_Litigation_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string>{_hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_AD_Litigation_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__contested_case : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("Contested Case");

                if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
					account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Contested_Case_is_set_to_Exclude__should_not_return_accounts_with_Contested_Case_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Contested_Case_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__exempt : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("Exempt");
                if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
					account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Exempt_is_set_to_Exclude__should_not_return_accounts_with_Exempt_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Exempt_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}
		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__hardship : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("Hardship");

                if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Hardship_is_set_to_Exclude__should_not_return_accounts_with_Hardship_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Hardship_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}
		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__homestead_payout : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("Homestead Payout");

                if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Homestead_Payout_is_set_to_Exclude__should_not_return_accounts_with_Homestead_Payout_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Homestead_Payout_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}
		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__other : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("Other");

                if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Other_is_set_to_Exclude__should_not_return_accounts_with_Other_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Other_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}
		[TestFixture]
		public class When_asked_to_fetch_accounts__hold__over_65_deferral : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private Hold _hold;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

                _hold = TestObjects.GetOrCreateHold("Over 65 Deferral");

                if (accounts.All(x => !x.HoldKeys.Contains(_hold.Key)))
				{
					var account = accounts.First();
                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				_expected = accounts
					.Where(x => x.HoldKeys.Contains(_hold.Key))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Over_65_Deferral_is_set_to_Exclude__should_not_return_accounts_with_Over_65_Deferral_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key};

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Over_65_Deferral_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__canceled : SubcutaneousIntegrationTestBase
		{
			private IList<string> _all;
			private SubstantialListQueryModel _queryModel;
			private IList<string> _any;
			private List<string> _anyNotInAll;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();
				// ReSharper disable once AssignNullToNotNullAttribute
				var anyButNotAllCanceled = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.IsCanceled())).ToList();
				for(var i = anyButNotAllCanceled.Count; i < 2; i++)
				{
					var account = haveTaxRecords.Where(x => !anyButNotAllCanceled.Contains(x))
						// ReSharper disable once PossibleNullReferenceException
						.OrderByDescending(x=>x.TaxRecords.Count)
						.First();
					// ReSharper disable once AssignNullToNotNullAttribute
					account.TaxRecords.First().CancelIndicator = CancelIndicatorType.Yes.Key;
					// ReSharper disable once AssignNullToNotNullAttribute
					anyButNotAllCanceled = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.IsCanceled())).ToList();
				}
				anyButNotAllCanceled.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var allCanceled = haveTaxRecords.Where(x => !anyButNotAllCanceled.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsCanceled())).ToList();
				if (!allCanceled.Any())
				{
					var account = haveTaxRecords.Where(x => !anyButNotAllCanceled.Contains(x))
						// ReSharper disable once PossibleNullReferenceException
						.OrderBy(x => x.TaxRecords.Count)
						.First();
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = account.TaxRecords[0];
					taxRecord.CancelIndicator = CancelIndicatorType.Yes.Key;
					account.TaxRecords = new List<TaxRecord> { taxRecord };
					// ReSharper disable once AssignNullToNotNullAttribute
					allCanceled = haveTaxRecords.Where(x => !anyButNotAllCanceled.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsCanceled())).ToList();
				}
				allCanceled.Count.ShouldBeGreaterThanOrEqualTo(1);

				_any = accounts.Where(x => x.TaxRecords.Any(y=>y.IsCanceled()))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts.Where(x => x.TaxRecords.All(y=>y.IsCanceled()))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Canceled_is_set_to_Exclude__should_not_return_accounts_that_only_have_canceled_tax_records()
			{
				_queryModel.CanceledTaxRecords = Option_IncludeExclude.Exclude;

				VerifyResult_Exclude(_queryModel, _all);
			}

			[Test][Retry(2)]
			public void Given_Canceled_is_set_to_Exclude__should_return_accounts_that_only_have_some_canceled_tax_records()
			{
				_queryModel.CanceledTaxRecords = Option_IncludeExclude.Exclude;

				VerifyResult_Include(_queryModel, _anyNotInAll);
			}

			[Test][Retry(2)]
			public void Given_Canceled_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.CanceledTaxRecords = Option_IncludeExclude.Include;

				VerifyResult_Include(_queryModel, _any);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__year_filters : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private IList<EnterprisePropertyAccount> _accounts;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				_accounts = DataSetUp.GetAccounts();
				DataSetUp.LoadAccountsIntoRavenDb(_accounts, x => true);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_CannotOweIn_is_set_to_2015__should_not_return_accounts_that_owe_in_2015()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y == 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.CannotOweIn = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_CannotOweIn_is_set_to_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y == 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.CannotOweIn = null;

				VerifyResult_Include(_queryModel, _expected);
			}
		
			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.CannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.CannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.MostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.MostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_RealPropertyTypeCannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts.Where(x => x.PropertyType == PropertyAccountType.Real.Key && x.RealPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.RealPropertyTypeCannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_RealPropertyTypeCannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts.Where(x => x.PropertyType == PropertyAccountType.Real.Key && x.RealPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.RealPropertyTypeCannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_RealPropertyTypeMostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Real.Key && x.RealPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_RealPropertyTypeMostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Real.Key && x.RealPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_PersonalPropertyTypeCannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Personal.Key && x.PersonalPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_PersonalPropertyTypeCannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Personal.Key && x.PersonalPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_PersonalPropertyTypeMostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Personal.Key && x.PersonalPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_PersonalPropertyTypeMostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Personal.Key && x.PersonalPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OilPropertyTypeCannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Oil.Key && x.OilPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OilPropertyTypeCannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OilPropertyTypeCannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Oil.Key && x.OilPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OilPropertyTypeCannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OilPropertyTypeMostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Oil.Key && x.OilPropertyTypeYearsDue.Max() <= 2014).Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OilPropertyTypeMostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Oil.Key && x.OilPropertyTypeYearsDue.Max() <= 2014).Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OtherPropertyTypeCannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Other.Key && x.OtherPropertyTypeYearsDue.Any(y => y < 2015)).Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OtherPropertyTypeCannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Other.Key && x.OtherPropertyTypeYearsDue.Any(y => y < 2015)).Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OtherPropertyTypeMostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Other.Key && x.OtherPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_OtherPropertyTypeMostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Other.Key && x.OtherPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_UnknownPropertyTypeCannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Unknown.Key && x.UnknownPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_UnknownPropertyTypeCannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Unknown.Key && x.UnknownPropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_UnknownPropertyTypeMostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Unknown.Key && x.UnknownPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_UnknownPropertyTypeMostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.Unknown.Key && x.UnknownPropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MobileHomePropertyTypeCannotOweAnyTaxesBefore_2015__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.MobileHome && x.MobileHomePropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore = 2015;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MobileHomePropertyTypeCannotOweAnyTaxesBefore_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => PropertyAccountType.GetFor(x.PropertyType) == PropertyAccountType.MobileHome && x.MobileHomePropertyTypeYearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MobileHomePropertyTypeMostRecentTaxesMustBeAfter_2014__should_only_return_accounts_that_do_not_owe_before_2015()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.MobileHome.Key && x.MobileHomePropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MobileHomePropertyTypeMostRecentTaxesMustBeAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.PropertyType == PropertyAccountType.MobileHome.Key && x.MobileHomePropertyTypeYearsDue.Max() <= 2014)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesAfter_2014__should_only_return_accounts_that_do_not_owe_after_2014()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y > 2014))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.CannotOweAnyTaxesAfter = 2014;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_CannotOweAnyTaxesAfter_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y > 2014))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.CannotOweAnyTaxesAfter = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_InvalidNames_is_set_to_Exclude__should_not_return_accounts_with_invalid_names()
			{
				_expected = _accounts
					.Where(x => !x.HasValidOwnerName)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.InvalidNames = Option_IncludeExclude.Exclude;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_InvalidNames_is_set_to_Include__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => !x.HasValidOwnerName)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);
				_queryModel.InvalidNames = Option_IncludeExclude.Include;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MustOweIn_is_set_to_2015__should_only_return_accounts_with_taxes_due_for_2015()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y == 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.MustOweIn = 2015;

				VerifyResult_Only(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MustOweIn_is_set_to_NULL__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.YearsDue.Any(y => y == 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.MustOweIn = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_set_to_2015__should_only_return_accounts_that_owe_taxes_before_2015()
			{
				_expected = _accounts.Where(x => x.YearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.MustOweTaxesBefore = 2015;

				VerifyResult_Only(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_MustOweTaxesBefore_is_set_to_NULL__should_return_all_accounts()
			{
				_expected = _accounts.Where(x => x.YearsDue.Any(y => y < 2015))
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.MustOweTaxesBefore = null;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Returns_is_set_to_Exclude__should_not_include_accounts_that_have_a_return_date()
			{
				_expected = _accounts
					.Where(x => x.ReturnDate.HasValue)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.Returns = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Returns_is_set_to_Include__should_return_all_accounts()
			{
				_expected = _accounts
					.Where(x => x.ReturnDate.HasValue)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.Returns = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Returns_is_set_to_Only__should_only_return_accounts_that_have_a_return_date()
			{
				_expected = _accounts
					.Where(x => x.ReturnDate.HasValue)
					.Select(x => x.AccountNumber)
					.ToList();
				_queryModel = GetSubstantialListQueryModel(_accounts);

				_queryModel.Returns = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__insolvent : SubcutaneousIntegrationTestBase
		{
			private IList<string> _all;
			private SubstantialListQueryModel _queryModel;
			private IList<string> _any;
			private List<string> _anyNotInAll;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();

				// ReSharper disable once AssignNullToNotNullAttribute
				var anyButNotAllInsolvent = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.IsInsolvent())).ToList();
				for (var i = anyButNotAllInsolvent.Count; i < 2; i++)
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = accounts.Where(x => !anyButNotAllInsolvent.Contains(x)).OrderByDescending(x => x.TaxRecords.Count).First();
					// ReSharper disable once AssignNullToNotNullAttribute
					account.TaxRecords.First().CancelIndicator = CancelIndicatorType.Insolvent.Key;
					// ReSharper disable once AssignNullToNotNullAttribute
					anyButNotAllInsolvent = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.IsInsolvent())).ToList();
				}
				anyButNotAllInsolvent.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var allInsolvent = haveTaxRecords.Where(x=>!anyButNotAllInsolvent.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsInsolvent())).ToList();
				if (!allInsolvent.Any())
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = haveTaxRecords.Where(x => !anyButNotAllInsolvent.Contains(x)).OrderBy(x => x.TaxRecords.Count).First();
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = account.TaxRecords[0];
					taxRecord.CancelIndicator = CancelIndicatorType.Insolvent.Key;
					account.TaxRecords = new List<TaxRecord>{taxRecord};
					// ReSharper disable once AssignNullToNotNullAttribute
					allInsolvent = haveTaxRecords.Where(x => !anyButNotAllInsolvent.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsInsolvent())).ToList();
				}
				allInsolvent.Count.ShouldBeGreaterThanOrEqualTo(1);

				_any = accounts
					.Where(x => x.TaxRecords.Any(y => y.IsInsolvent()))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts
					.Where(x => x.TaxRecords.All(y => y.IsInsolvent()))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Insolvent_is_set_to_Exclude__should_not_return_accounts_that_have_only_insolvent_tax_records()
			{
				_queryModel.InsolventTaxRecords = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _all);
			}

			[Test][Retry(2)]
			public void Given_Insolvent_is_set_to_Exclude__should_return_accounts_that_only_have_some_insolvent_tax_records()
			{
				_queryModel.InsolventTaxRecords = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Include(_queryModel, _anyNotInAll);
			}

			[Test][Retry(2)]
			public void Given_Insolvent_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.InsolventTaxRecords = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_Insolvent_is_set_to_Only__should_only_return_accounts_that_have_insolvent_tax_records()
			{
				_queryModel.InsolventTaxRecords = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _any);
			}
		}


		[TestFixture]
		public class When_asked_to_fetch_accounts__judgments : SubcutaneousIntegrationTestBase
		{
			private IList<string> _expected;
			private SubstantialListQueryModel _queryModel;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				if (accounts.All(x => x.GetJudgmentDate() is null))
				{
					var account = accounts.First();
					account.SetJudgmentDate(new DateTime(2018, 2, 5), InformationSource.MVBA);
				}
				_expected = accounts
					.Where(x => !(x.GetJudgmentDate() is null))
					.Select(x => x.AccountNumber)
					.ToList();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Judgments_is_set_to_Exclude__should_not_return_accounts_with_judgments()
			{
				_queryModel.Judgments = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Judgments_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.Judgments = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Judgments_is_set_to_Only__should_only_return_accounts_with_judgments()
			{
				_queryModel.Judgments = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__paid : SubcutaneousIntegrationTestBase
		{
			private SubstantialListQueryModel _queryModel;
			private IList<string> _all;
			private IList<string> _any;
			private List<string> _anyNotInAll;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();

				// ReSharper disable once AssignNullToNotNullAttribute
				var anyButNotAllPaid = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.IsPaid())).ToList();
				for (var i = anyButNotAllPaid.Count; i < 2; i++)
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = accounts.Where(x => !anyButNotAllPaid.Contains(x)).OrderByDescending(x => x.TaxRecords.Count).First();
					// ReSharper disable once AssignNullToNotNullAttribute
					account.TaxRecords.First().PaidIndicator = PaidIndicatorType.Yes.Key;
					// ReSharper disable once AssignNullToNotNullAttribute
					anyButNotAllPaid = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.IsPaid())).ToList();
				}
				anyButNotAllPaid.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var allPaid = haveTaxRecords.Where(x => !anyButNotAllPaid.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsPaid())).ToList();
				if (!allPaid.Any())
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = haveTaxRecords.Where(x => !anyButNotAllPaid.Contains(x)).OrderBy(x => x.TaxRecords.Count).First();
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = account.TaxRecords[0];
					taxRecord.PaidIndicator = PaidIndicatorType.Yes.Key;
					account.TaxRecords = new List<TaxRecord> { taxRecord };
					// ReSharper disable once AssignNullToNotNullAttribute
					allPaid = haveTaxRecords.Where(x => !anyButNotAllPaid.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsPaid())).ToList();
				}
				allPaid.Count.ShouldBeGreaterThanOrEqualTo(1);

				_any = accounts
					.Where(x => x.TaxRecords.Any(y=> y.IsPaid()))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts
					.Where(x => x.TaxRecords.All(y=> y.IsPaid()))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Paid_is_set_to_Exclude__should_not_return_accounts_that_have_only_paid_tax_records()
			{
				_queryModel.PaidTaxRecords = Option_IncludeExclude.Exclude;

				VerifyResult_Exclude(_queryModel, _all);
			}
			[Test][Retry(2)]
			public void Given_Paid_is_set_to_Exclude__should_return_accounts_that_only_have_some_paid_tax_records()
			{
				_queryModel.PaidTaxRecords = Option_IncludeExclude.Exclude;

				VerifyResult_Include(_queryModel, _anyNotInAll);
			}

			[Test][Retry(2)]
			public void Given_Paid_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.PaidTaxRecords = Option_IncludeExclude.Include;

				VerifyResult_Include(_queryModel, _any);
			}
		}


		[TestFixture]
		public class When_asked_to_fetch_accounts__half_pay_after_Feb_1st : SubcutaneousIntegrationTestBase
		{
			private SubstantialListQueryModel _queryModel;
			private IList<string> _all;
			private IList<string> _any;
			private List<string> _anyNotInAll;
			private DateTime _currentDateTime;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_currentDateTime = new DateTime(2016, 5, 1);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				var currentTaxYear = _currentDateTime.GetCurrentTaxYear();

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();
				// ReSharper disable once AssignNullToNotNullAttribute
				var currentYear = haveTaxRecords.Where(x=>x.TaxRecords.Any(y=>y.TaxYear == currentTaxYear)).ToList();
				for(var i = currentYear.Count; i < 2; i++)
				{
					var account = haveTaxRecords.First(x => !currentYear.Contains(x));
					// ReSharper disable once AssignNullToNotNullAttribute
					var taxRecord = account.TaxRecords.First();
					taxRecord.TaxYear = currentTaxYear;
					// ReSharper disable once AssignNullToNotNullAttribute
					currentYear = haveTaxRecords.Where(x=>x.TaxRecords.Any(y=>y.TaxYear == currentTaxYear)).ToList();
				}
				currentYear.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var anyButNotAllHalfPay = currentYear.Where(x => x.TaxRecords.Any(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				for (var i = anyButNotAllHalfPay.Count; i < 2; i++)
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).OrderByDescending(x => x.TaxRecords.Count).First();
					// ReSharper disable once AssignNullToNotNullAttribute
					account.TaxRecords.First(x => x.TaxYear == currentTaxYear).PaidIndicator = PaidIndicatorType.Half.Key;
					// ReSharper disable once AssignNullToNotNullAttribute
					anyButNotAllHalfPay = currentYear.Where(x => x.TaxRecords.Any(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				}
				anyButNotAllHalfPay.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var allHalfPay = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				if (!allHalfPay.Any())
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).OrderBy(x => x.TaxRecords.Count).First();
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = account.TaxRecords[0];
					taxRecord.TaxYear = currentTaxYear;
					taxRecord.PaidIndicator = PaidIndicatorType.Half.Key;
					account.TaxRecords = new List<TaxRecord> { taxRecord };
					// ReSharper disable once AssignNullToNotNullAttribute
					allHalfPay = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				}
				allHalfPay.Count.ShouldBeGreaterThanOrEqualTo(1);

				_any = accounts
					.Where(x => x.TaxRecords.Any(y=>y.IsHalfPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts
					.Where(x => x.TaxRecords.All(y=>y.IsHalfPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);
			}

			[Test][Retry(2)]
			public void Given_HalfPay_is_set_to_Exclude__should_not_return_accounts_where_all_half_pay_tax_records_owe()
			{
				_queryModel.HalfPays = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _all);
			}

			[Test][Retry(2)]
			public void Given_HalfPay_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.HalfPays = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_HalfPay_is_set_to_Only__should_only_return_accounts_where_some_tax_records_are_half_pay_that_owe()
			{
				_queryModel.HalfPays = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _any);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__quarter_pay_after_Feb_1st : SubcutaneousIntegrationTestBase
		{
			private SubstantialListQueryModel _queryModel;
			private IList<string> _any;
			private IList<string> _all;
			private List<string> _anyNotInAll;
			private DateTime _currentDateTime;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_currentDateTime = new DateTime(2016, 5, 1);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				var currentTaxYear = _currentDateTime.GetCurrentTaxYear();

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();
				haveTaxRecords.Count.ShouldBeGreaterThanOrEqualTo(4);
				// ReSharper disable once PossibleNullReferenceException
				var currentYearAllPaid = haveTaxRecords.OrderBy(x=>x.TaxRecords.Count).First();
				{
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = currentYearAllPaid.TaxRecords[0];
					taxRecord.TaxYear = currentTaxYear;
					taxRecord.PaidIndicator = PaidIndicatorType.Quarter.Key;
					currentYearAllPaid.TaxRecords = new List<TaxRecord>{taxRecord};
				}
				// ReSharper disable once PossibleNullReferenceException
				var currentYearAnyButNotAllPaid = haveTaxRecords.Where(x=>x != currentYearAllPaid).OrderByDescending(x=>x.TaxRecords.Count).First();
				{
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = currentYearAnyButNotAllPaid.TaxRecords[0];
					taxRecord.TaxYear = currentTaxYear;
					taxRecord.PaidIndicator = PaidIndicatorType.Quarter.Key;
					taxRecord = currentYearAnyButNotAllPaid.TaxRecords[1];
					taxRecord.PaidIndicator = PaidIndicatorType.Half.Key;
				}
				var nonCurrentYearAllPaid = haveTaxRecords
					.Where(x => x != currentYearAllPaid)
					.Where(x => x != currentYearAnyButNotAllPaid)
					// ReSharper disable once AssignNullToNotNullAttribute
					.Where(x => x.TaxRecords.Any(y=>y.TaxYear != currentTaxYear))
					// ReSharper disable once PossibleNullReferenceException
					.OrderBy(x => x.TaxRecords.Count)
					.First();
				{
					// ReSharper disable once AssignNullToNotNullAttribute
					var currentYearTaxRecords = nonCurrentYearAllPaid.TaxRecords.Where(x => x.TaxYear == currentTaxYear).ToList();
					// ReSharper disable once PossibleNullReferenceException
					nonCurrentYearAllPaid.TaxRecords.RemoveAll(x => currentYearTaxRecords.Contains(x));
					var taxRecord = nonCurrentYearAllPaid.TaxRecords[0];
					taxRecord.PaidIndicator = PaidIndicatorType.Quarter.Key;
				}

				_any = accounts
					.Where(x => x.TaxRecords.Any(y => y.IsQuarterPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts
					.Where(x => x.TaxRecords.All(y => y.IsQuarterPay()))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_set_to_Exclude__should_not_return_accounts_where_any_quarter_pay_tax_records_owe()
			{
				_queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_set_to_Only__should_only_return_accounts_where_some_tax_records_are_quarter_pay_that_owe()
			{
				_queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _any);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__half_pay_before_Feb_1st : SubcutaneousIntegrationTestBase
		{
			private SubstantialListQueryModel _queryModel;
			private IList<string> _any;
			private IList<string> _all;
			private List<string> _anyNotInAll;
			private DateTime _currentDateTime;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_currentDateTime = new DateTime(2016, 1, 31);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				var currentTaxYear = _currentDateTime.GetCurrentTaxYear();

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();
				// ReSharper disable once AssignNullToNotNullAttribute
				var currentYear = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.TaxYear == currentTaxYear)).ToList();
				for (var i = currentYear.Count; i < 2; i++)
				{
					var account = haveTaxRecords.First(x => !currentYear.Contains(x));
					// ReSharper disable once AssignNullToNotNullAttribute
					var taxRecord = account.TaxRecords.First();
					taxRecord.TaxYear = currentTaxYear;
					// ReSharper disable once AssignNullToNotNullAttribute
					currentYear = haveTaxRecords.Where(x => x.TaxRecords.Any(y => y.TaxYear == currentTaxYear)).ToList();
				}
				currentYear.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var anyButNotAllHalfPay = currentYear.Where(x => x.TaxRecords.Any(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				for (var i = anyButNotAllHalfPay.Count; i < 2; i++)
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).OrderByDescending(x => x.TaxRecords.Count).First();
					// ReSharper disable once AssignNullToNotNullAttribute
					account.TaxRecords.First(x => x.TaxYear == currentTaxYear).PaidIndicator = PaidIndicatorType.Half.Key;
					// ReSharper disable once AssignNullToNotNullAttribute
					anyButNotAllHalfPay = currentYear.Where(x => x.TaxRecords.Any(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				}
				anyButNotAllHalfPay.Count.ShouldBeGreaterThanOrEqualTo(2);

				// ReSharper disable once AssignNullToNotNullAttribute
				var allHalfPay = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				if (!allHalfPay.Any())
				{
					// ReSharper disable once PossibleNullReferenceException
					var account = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).OrderBy(x => x.TaxRecords.Count).First();
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = account.TaxRecords[0];
					taxRecord.TaxYear = currentTaxYear;
					taxRecord.PaidIndicator = PaidIndicatorType.Half.Key;
					account.TaxRecords = new List<TaxRecord> { taxRecord };
					// ReSharper disable once AssignNullToNotNullAttribute
					allHalfPay = currentYear.Where(x => !anyButNotAllHalfPay.Contains(x)).Where(x => x.TaxRecords.All(y => y.IsHalfPayCurrentYear(currentTaxYear))).ToList();
				}
				allHalfPay.Count.ShouldBeGreaterThanOrEqualTo(1);

				_any = accounts
					.Where(x => x.TaxRecords.Any(y => y.IsHalfPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts
					.Where(x => x.TaxRecords.All(y => y.IsHalfPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);
			}

			[Test][Retry(2)]
			public void Given_HalfPay_is_set_to_Exclude__should_not_return_accounts_where_all_half_pay_tax_records_owe()
			{
				_queryModel.HalfPays = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _all);
			}

			[Test][Retry(2)]
			public void Given_HalfPay_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.HalfPays = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_HalfPay_is_set_to_Only__should_only_return_accounts_where_some_tax_records_are_half_pay()
			{
				_queryModel.HalfPays = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _any);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts__quarter_pay_before_Feb_1st : SubcutaneousIntegrationTestBase
		{
			private SubstantialListQueryModel _queryModel;
			private IList<string> _any;
			private IList<string> _all;
			private List<string> _anyNotInAll;
			private DateTime _currentDateTime;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_currentDateTime = new DateTime(2016, 1, 31);
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				var currentTaxYear = _currentDateTime.GetCurrentTaxYear();


				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();
				haveTaxRecords.Count.ShouldBeGreaterThanOrEqualTo(4);
				// ReSharper disable once PossibleNullReferenceException
				var currentYearAllPaid = haveTaxRecords.OrderBy(x => x.TaxRecords.Count).First();
				{
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = currentYearAllPaid.TaxRecords[0];
					taxRecord.TaxYear = currentTaxYear;
					taxRecord.PaidIndicator = PaidIndicatorType.Quarter.Key;
					currentYearAllPaid.TaxRecords = new List<TaxRecord> { taxRecord };
				}
				// ReSharper disable once PossibleNullReferenceException
				var currentYearAnyButNotAllPaid = haveTaxRecords.Where(x => x != currentYearAllPaid).OrderByDescending(x => x.TaxRecords.Count).First();
				{
					// ReSharper disable once PossibleNullReferenceException
					var taxRecord = currentYearAnyButNotAllPaid.TaxRecords[0];
					taxRecord.TaxYear = currentTaxYear;
					taxRecord.PaidIndicator = PaidIndicatorType.Quarter.Key;
					taxRecord = currentYearAnyButNotAllPaid.TaxRecords[1];
					taxRecord.PaidIndicator = PaidIndicatorType.Half.Key;
				}
				var nonCurrentYearAllPaid = haveTaxRecords
					.Where(x => x != currentYearAllPaid)
					.Where(x => x != currentYearAnyButNotAllPaid)
					// ReSharper disable once AssignNullToNotNullAttribute
					.Where(x => x.TaxRecords.Any(y => y.TaxYear != currentTaxYear))
					// ReSharper disable once PossibleNullReferenceException
					.OrderBy(x => x.TaxRecords.Count)
					.First();
				{
					// ReSharper disable once AssignNullToNotNullAttribute
					var currentYearTaxRecords = nonCurrentYearAllPaid.TaxRecords.Where(x => x.TaxYear == currentTaxYear).ToList();
					// ReSharper disable once PossibleNullReferenceException
					nonCurrentYearAllPaid.TaxRecords.RemoveAll(x => currentYearTaxRecords.Contains(x));
					var taxRecord = nonCurrentYearAllPaid.TaxRecords[0];
					taxRecord.PaidIndicator = PaidIndicatorType.Quarter.Key;
				}

				_any = accounts
					.Where(x => x.TaxRecords.Any(y => y.IsQuarterPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_all = accounts
					.Where(x => x.TaxRecords.All(y => y.IsQuarterPayCurrentYear(currentTaxYear)))
					.Select(x => x.AccountNumber)
					.ToList();
				_anyNotInAll = _any.Except(_all).ToList();
				_anyNotInAll.Count.ShouldBeGreaterThan(0);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(_currentDateTime);
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_set_to_Exclude__should_not_return_accounts_where_any_quarter_pay_tax_records_owe()
			{
				_queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_set_to_Include__should_return_all_accounts()
			{
				_queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(_queryModel, _any);
			}

			[Test][Retry(2)]
			public void Given_QuarterPayCurrentYearAccounts_is_set_to_Only__should_only_return_accounts_where_some_tax_records_are_quarter_pay_that_owe()
			{
				_queryModel.QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(_queryModel, _any);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_accounts_with_an_amount_due_range : SubcutaneousIntegrationTestBase
		{
			private SubstantialListQueryModel _queryModel;
			private IList<string> _expected;
			private decimal _minBaseTax;
			private decimal _maxBaseTax;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);

				var haveTaxRecords = accounts.Where(x => !x.TaxRecords.IsNullOrEmpty()).ToList();
				var haveBaseTax = haveTaxRecords.Where(x => x.BaseTax > 0).ToList();
				haveBaseTax.Count.ShouldBeGreaterThanOrEqualTo(1);

				_minBaseTax = haveBaseTax[0].BaseTax - 5;
				_maxBaseTax = haveBaseTax[0].BaseTax + 5;

				_expected = accounts.Where(x => x.BaseTax >= _minBaseTax && x.BaseTax <= _maxBaseTax)
					.Select(x => x.AccountNumber)
					.ToList();
				_expected.Count.ShouldBeGreaterThanOrEqualTo(1);
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Should_get_only_the_accounts_in_the_range__inclusive()
			{
				_queryModel.PageSize = 50;
				_queryModel.AmountType = AmountType.BaseTax;
				_queryModel.AmountDueRangeFrom = _minBaseTax;
				_queryModel.AmountDueRangeTo = _maxBaseTax;

				VerifyResult_Only(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_get_add_more_than_128_accounts_to_batch : SubcutaneousIntegrationTestBase
		{
			private GetPropertyAccountsForSearchAngular _substantialListAccountService;
			private IRavenDbRepository _ravenDbRepository;
			private SubstantialListQueryModel _queryModel;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				LoadRoutesFile();

				_ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_substantialListAccountService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Should_get_all_the_accounts_and_add_them_to_batch()
			{
				_queryModel.PageSize = 20;
				_queryModel.PropertyTypes = new List<string>
				{
					"real",
					"personal",
					"oil",
					"Mobile Home",
					"other",
					"unknown"
				};

				var response = _substantialListAccountService.Get(_queryModel, null);
				response.List.Count.ShouldBeEqualTo(_queryModel.PageSize);
				var result = SubcutaneousBatchesControllerWrapper.Create(new CreateBatchAngular.Request
				{
					Name = "TestBatch",
					IsDefault = true
				});
				var batchId = result.Items.First().Id;
			    var batch = _ravenDbRepository.Get<RavenBatch>(batchId);

				var model = new AddToBatchAngular.Request
                {
                    // ReSharper disable once PossibleNullReferenceException
                    BatchKey = batch.Id,
					EnterprisePropertyAccountIds = response.List.Select(x => x.EnterprisePropertyAccountId).ToList()
				};
				SubcutaneousBatchesControllerWrapper.AddToBatch(model);
			    batch = _ravenDbRepository.Get<RavenBatch>(batchId);
                // ReSharper disable once PossibleNullReferenceException
                batch.PropertyAccounts.Count.ShouldBeEqualTo(_queryModel.PageSize);
				var batchPropertyAccountIds = batch.PropertyAccounts.Select(x => x.EnterprisePropertyAccountId).ToList();
				batchPropertyAccountIds
					.Zip(model.EnterprisePropertyAccountIds, (i, i1) => new
						{
							After = i,
							Before = i1
						})
					.Any(x => x.After != x.Before)
					.ShouldBeFalse();
			}
		}
	}
}