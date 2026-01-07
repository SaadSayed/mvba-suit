using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;
using SuitSystem.Web.Tests.Service.SubstantialAccountService;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;


namespace SuitSystem.Tests.Slow.Service.Mediator
{
	[UsedImplicitly]
	public class SubstantialListOwnerServiceTests
	{
		private static void VerifyResult_Exclude(SubstantialListQueryModel queryModel, IEnumerable<string> ownersThatShouldNotBePresent)
		{
			var substantialListOwnerService = IoCUtility.GetInstance<GetPropertyOwnersForSearch>();
			var response = substantialListOwnerService.Get(queryModel, null, null);
			var returnedOwners = response.List.Select(x => x.OwnerKey).ToHashSet();
			var present = ownersThatShouldNotBePresent.Where(x => returnedOwners.Contains(x)).ToList();
			present.Count.ShouldBeEqualTo(0, "Result should not contain owner(s): " + string.Join(", ", present));
			response.List.Count.ShouldBeGreaterThan(0, "Should have returned other owners.");
		}

		private static void VerifyResult_Include(SubstantialListQueryModel queryModel, ICollection<string> ownersThatShouldBePresent)
		{
			var substantialListOwnerService = IoCUtility.GetInstance<GetPropertyOwnersForSearch>();
			var response = substantialListOwnerService.Get(queryModel, null, null);
			var returnedOwners = response.List.Select(x => x.OwnerKey).ToHashSet();
			var present = ownersThatShouldBePresent.Where(x => returnedOwners.Contains(x)).ToList();
			present.Count.ShouldBeEqualTo(ownersThatShouldBePresent.Count, "Result should contain owner(s): " + string.Join(", ", ownersThatShouldBePresent.Except(present)));
			response.List.Count.ShouldBeGreaterThan(ownersThatShouldBePresent.Count, "Should have returned other owners too.");
		}

		private static void VerifyResult_Only(SubstantialListQueryModel queryModel, IList<string> ownersThatShouldBePresent)
		{
			var substantialListOwnerService = IoCUtility.GetInstance<GetPropertyOwnersForSearch>();
			var response = substantialListOwnerService.Get(queryModel, null, null);
			var returnedOwners = response.List.Select(x => x.OwnerKey).ToHashSet();
			var missing = ownersThatShouldBePresent.Where(x => !returnedOwners.Contains(x)).ToList();
			missing.Count.ShouldBeEqualTo(0, "Result should contain owner(s): " + string.Join(", ", missing));
			var unexpected = response.List.Select(x => x.OwnerKey).Except(ownersThatShouldBePresent).ToList();
			unexpected.Count.ShouldBeEqualTo(0, "Should not have returned other owners: " + unexpected.Join(", "));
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
		public class When_asked_to_fetch_owners__property_type__real : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_propertyAccountType = PropertyAccountType.Real;
				var accountsByOwner = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.ToDictionary(x => x.Key, x => x.ToList());
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = _propertyAccountType.Key;
					}
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Oil.Key;
					}
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Oil.Key))
				{
					var account = accounts.Last();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Other.Key;
					}
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == _propertyAccountType.Key))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_Real_property_type_is_set_to_Exclude__should_not_return_owners_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Real_property_type_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__property_type__personal : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_propertyAccountType = PropertyAccountType.Personal;
				var accountsByOwner = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.ToDictionary(x => x.Key, x => x.ToList());
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = _propertyAccountType.Key;
					}
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Real.Key;
					}
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Other.Key;
					}
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == _propertyAccountType.Key))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_Personal_property_type_is_set_to_Exclude__should_not_return_owners_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Personal_property_type_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__property_type__oil : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_propertyAccountType = PropertyAccountType.Oil;
				var accountsByOwner = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.ToDictionary(x => x.Key, x => x.ToList());
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = _propertyAccountType.Key;
					}
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Real.Key;
					}
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Other.Key;
					}
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == _propertyAccountType.Key))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_Oil_property_type_is_set_to_Exclude__should_not_return_owners_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Oil_property_type_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__property_type__mobile_home : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_propertyAccountType = PropertyAccountType.MobileHome;
				var accountsByOwner = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.ToDictionary(x => x.Key, x => x.ToList());
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = _propertyAccountType.Key;
					}
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Real.Key;
					}
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Other.Key;
					}
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == _propertyAccountType.Key))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_Mobile_Home_property_type_is_set_to_Exclude__should_not_return_owners_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Mobile_Home_property_type_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__property_type__other : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts("AndersonDataload.data");
                _queryModel = GetSubstantialListQueryModel(accounts);
				_propertyAccountType = PropertyAccountType.Other;
				var accountsByOwner = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.ToDictionary(x => x.Key, x => x.ToList());
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = _propertyAccountType.Key;
					}
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Real.Key;
					}
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Personal.Key;
					}
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == _propertyAccountType.Key))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_Other_property_type_is_set_to_Exclude__should_not_return_owners_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Other_property_type_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		} 

		[TestFixture]
		public class When_asked_to_fetch_owners__property_type__unknown : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
			private SubstantialListQueryModel _queryModel;
			private PropertyAccountType _propertyAccountType;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				var accounts = DataSetUp.GetAccounts();
                _queryModel = GetSubstantialListQueryModel(accounts);
				_propertyAccountType = PropertyAccountType.Unknown;
				var accountsByOwner = accounts 
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.ToDictionary(x => x.Key, x => x.ToList());
				if (accounts.All(x => x.PropertyType != _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = _propertyAccountType.Key;
					}
				}
				else if (accounts.All(x => x.PropertyType == _propertyAccountType.Key))
				{
					var account = accounts.First();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Real.Key;
					}
				}

				if (accounts.All(x => x.PropertyType == _propertyAccountType.Key || x.PropertyType == PropertyAccountType.Real.Key))
				{
					var account = accounts.Last();
                    // ReSharper disable once AssignNullToNotNullAttribute
                    foreach (var ownerAccount in accountsByOwner[account.OwnerKey])
					{
						ownerAccount.PropertyType = PropertyAccountType.Personal.Key;
					}
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == _propertyAccountType.Key))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_Other_property_type_is_set_to_Exclude__should_not_return_owners_with_that_property_type()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Where(x => x != _propertyAccountType).Select(x => x.Key).ToList();

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_Other_property_type_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__ad_litigation : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_AD_Litigation_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_AD_Litigation_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__contested_case : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_contested_case_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_contested_case_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__exempt : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_exempt_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_exempt_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__hardship : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_hardship_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_hardship_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__homestead_payout : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_homestead_payout_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_homestead_payout_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__other : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_other_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_other_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}

		[TestFixture]
		public class When_asked_to_fetch_owners__hold__over_65_deferral : SubcutaneousIntegrationTestBase
		{
			private List<string> _expected;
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
					var account = accounts
						.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
						.GroupBy(x => x.OwnerKey)
						.First(x => x.Count() == 1).First();

                    account.Holds.Add(new PropertyAccountHold { HoldKey = _hold.Key });
				}

				DataSetUp.LoadAccountsIntoRavenDb(accounts);
                PreserveRavenDb = true;
                _expected = accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(_hold.Key)))
					.Select(x => x.Key)
					.ToList();
			}

			[Test][Retry(2)]
			public void Given_over_65_deferral_hold_is_set_to_Exclude__should_not_return_owners_with_that_hold()
			{
				_queryModel.ExcludedHoldKeys = new List<string> { _hold.Key };

				VerifyResult_Exclude(_queryModel, _expected);
			}

			[Test][Retry(2)]
			public void Given_over_65_deferral_hold_is_set_to_Include__should_return_all_owners()
			{
				_queryModel.ExcludedHoldKeys = new List<string>();

				VerifyResult_Include(_queryModel, _expected);
			}
		}


		[TestFixture]
		public class When_asked_to_fetch_owners : SubcutaneousIntegrationTestBase
		{
			private IList<EnterprisePropertyAccount> _accounts;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2016, 1, 31));

				_accounts = DataSetUp.GetAccounts();
                DataSetUp.LoadAccountsIntoRavenDb(_accounts);
                PreserveRavenDb = true;
            }

			[Test][Retry(2)]
			public void Given_Calculation_Date_is_set_to_next_month__should_return_owners_who_will_be_delinquent_as_of_next_month()
			{
				var expected = _accounts
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.IsNextDelinquent))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.TaxCalculationMonth = 5;
				queryModel.TaxCalculationYear = 2016;

				VerifyResult_Only(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_Suits_is_set_to_Exclude__should_not_return_owners_with_suits()
			{
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => !string.IsNullOrEmpty(y.GetSuitCauseNumber())))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.Suits = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_Suits_is_set_to_Include__should_return_all_owners()
			{
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => !string.IsNullOrEmpty(y.GetSuitCauseNumber())))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.Suits = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_Suits_is_set_to_Only__should_only_return_owners_with_suits()
			{
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => !string.IsNullOrEmpty(y.GetSuitCauseNumber())))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.Suits = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_set_to_Exclude__should_not_return_owners_with_bankruptcies()
			{
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => !string.IsNullOrEmpty(y.GetBankruptcyCaseNumber())))
					.Select(x => x.Key)
					.ToList();


				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.Bankruptcies = Option_IncludeExcludeOnly.Exclude;

				VerifyResult_Exclude(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_set_to_Include__should_return_all_owners()
			{
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => !string.IsNullOrEmpty(y.GetBankruptcyCaseNumber())))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.Bankruptcies = Option_IncludeExcludeOnly.Include;

				VerifyResult_Include(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_Bankruptcies_is_set_to_Only__should_only_return_owners_with_bankruptcies()
			{
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => !string.IsNullOrEmpty(y.GetBankruptcyCaseNumber())))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.Bankruptcies = Option_IncludeExcludeOnly.Only;

				VerifyResult_Only(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_a_hold_is_selected_for_filtering__should_only_return_owners_with_that_hold()
			{
				var allHolds = _accounts
					.SelectMany(x => x.HoldKeys)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedHold = allHolds.Last();
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(selectedHold)))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.FilterByHold = selectedHold;

				VerifyResult_Only(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_no_holds_are_selected__should_include_all_owners()
			{
				var allHolds = _accounts
					.SelectMany(x => x.HoldKeys)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedHold = allHolds.Last();
				var expected = _accounts
					.Where(x => x.OwnerAddress?.IsValid ?? false) // index prerequisite
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.HoldKeys.Contains(selectedHold)))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.FilterByHold = null;

				VerifyResult_Include(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_a_property_type_is_selected_for_filtering__should_only_return_owners_with_that_property_type()
			{
				
				var allPropertyTypes = _accounts
					.Select(x => x.PropertyType)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedPropertyType = allPropertyTypes.Last();
				var expected = _accounts
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == selectedPropertyType))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.FilterByPropertyType = selectedPropertyType;

				VerifyResult_Only(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_no_property_types_are_selected__should_include_all_owners()
			{
				var allPropertyTypes = _accounts
					.Select(x => x.PropertyType)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedPropertyType = allPropertyTypes.Last();
				var expected = _accounts
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.PropertyType == selectedPropertyType))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.FilterByPropertyType = null;

				VerifyResult_Include(queryModel, expected);
			}
		

			[Test][Retry(2)]
			public void Given_all_subjurisdictions_are_selected__should_include_all_owners()
			{
				var queryModel = GetSubstantialListQueryModel(_accounts);

				var allSubjurisdictions = _accounts
					.SelectMany(x => x.SubjurisdictionKeys)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedSubjurisdiction = allSubjurisdictions.First();

				var expected = _accounts
					.GroupBy(x => x.OwnerKey)
					.Where(x => !x.Any(y => y.SubjurisdictionKeys.Contains(selectedSubjurisdiction)))
					.Select(x => x.Key)
					.ToList();

				queryModel.SelectSubjurisdictions = true;
				queryModel.SubjurisdictionKeys = allSubjurisdictions;

				VerifyResult_Include(queryModel, expected);
			}
			
			[Test][Retry(2)]
			public void Given_a_subjurisdiction_is_selected_for_filtering__should_only_return_owners_with_that_subjurisdiction()
			{

				var allSubjurisdictions = _accounts
					.SelectMany(x => x.SubjurisdictionKeys)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedSubjurisdiction = allSubjurisdictions.Last();

				var expected = _accounts
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.SubjurisdictionKeys.Contains(selectedSubjurisdiction)))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.FilterBySubjurisdictionKey = selectedSubjurisdiction;

				VerifyResult_Only(queryModel, expected);
			}

			[Test][Retry(2)]
			public void Given_no_subjurisdictions_are_selected__should_include_all_owners()
			{
				var allSubjurisdictions = _accounts
					.SelectMany(x => x.SubjurisdictionKeys)
					.GroupBy(x => x)
					.OrderBy(x => x.Count())
					.Select(x => x.Key)
					.ToList();
				var selectedSubjurisdiction = allSubjurisdictions.Last();

				var expected = _accounts
					.GroupBy(x => x.OwnerKey)
					.Where(x => x.Any(y => y.SubjurisdictionKeys.Contains(selectedSubjurisdiction)))
					.Select(x => x.Key)
					.ToList();

				var queryModel = GetSubstantialListQueryModel(_accounts);
				queryModel.FilterBySubjurisdictionKey = null;

				VerifyResult_Include(queryModel, expected);
			}
		}



		[TestFixture]
		public class When_asked_to_get_owner_accounts_above_range : SubcutaneousIntegrationTestBase
		{
			private GetPropertyAccountsForSearchAngular _substantialListAccountService;
			private Jurisdiction _jurisdiction;
			private IList<EnterprisePropertyAccount> _accounts;
			private IMediator _mediator;
			private string _ownerKey;
			private decimal _totalDue;
			private decimal _baseTax;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
				_accounts = DataSetUp.GetAccounts();

                var haveTaxRecords = _accounts.Where(x => x.TaxRecords.Count != 0).ToList();
				haveTaxRecords.Count.ShouldBeGreaterThanOrEqualTo(1);
				var haveBaseTax = haveTaxRecords.Where(x => x.BaseTax > 0).ToList();
				haveBaseTax.Count.ShouldBeGreaterThanOrEqualTo(1);
				var ownerAccounts = haveTaxRecords.GroupBy(x => x.OwnerKey).First();
				_ownerKey = ownerAccounts.First().OwnerKey;
				_totalDue = ownerAccounts.Sum(x => x.CurrentTotalDue);
				_baseTax = ownerAccounts.Sum(x => x.BaseTax);

				DataSetUp.LoadAccountsIntoRavenDb(_accounts);
                PreserveRavenDb = true;
                _jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_accounts[0].JurisdictionKey);
				_substantialListAccountService = IoCUtility.GetInstance<GetPropertyAccountsForSearchAngular>();
			}

			private static OwnerPagingData GetPagingData()
			{
				return new OwnerPagingData
				{
					List = new List<PropertyOwnerPagingData>()
				};
			}

			private SubstantialListRequestModel GetSubstantialListRequestModel()
			{
				var requestModel = new SubstantialListRequestModel
				{
					TaxCalculationMonth = new DropDownListModel
					{
						SelectedValue = GetMonthsDropDownList.GetItem(4)
					},
					TaxCalculationYear = 2016,
					IncludeZeroDueAccounts = false,
//					ExcludeAccountsNotSubjectToAttorneyFees = false,
//					ExcludeNonDelinquentAccounts = false,
					AmountType = new SemanticDropDownListModel
					{
						SelectedValue = GetAmountTypesDropDownList.GetItem(AmountType.BaseTax)
					},
					FilterByHold = null,
					FilterByPropertyType = null,
					FilterBySubjurisdiction = null,
					Holds = new List<KeyValue>
					{
						new KeyValue
						{
							Key = TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.SuitsKey,
							Selected = false
						},
						new KeyValue
						{
							Key = TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.BankruptciesKey,
							Selected = false
						},
						new KeyValue
						{
							Key = TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.JudgmentsKey,
							Selected = false
						}
					},
					Jurisdiction = new DropDownListModel
					{
						SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(_jurisdiction, true)
                    },
					OwnerKey = _ownerKey,
					PageNumber = 0,
					PageSize = 100,
					PropertyTypes = new List<KeyValue>
					{
						new KeyValue
						{
							Key = PropertyAccountType.Real.Key,
							Selected = true
						},
						new KeyValue
						{
							Key = PropertyAccountType.Personal.Key,
							Selected = true
						},
						new KeyValue
						{
							Key = PropertyAccountType.Oil.Key,
							Selected = true
						},
						new KeyValue
						{
							Key = PropertyAccountType.MobileHome.Key,
							Selected = true
						},
						new KeyValue
						{
							Key = PropertyAccountType.Other.Key,
							Selected = true
						},
						new KeyValue
						{
							Key = PropertyAccountType.Unknown.Key,
							Selected = true
						}
					},
					ReportBy = nameof(SubstantialListRequestModel.ReportByOwner),
					SelectSubjurisdictions = false,
					SortBy = nameof(SubstantialListRequestModel.SortByTotalDueDesc),
					Subjurisdiction = new MultiSelectModel()
				};
				return requestModel;
			}

			private SubstantialListQueryModel GetSubstantialListQueryModel()
			{
				var queryModel = new SubstantialListQueryModel
				{
					TaxCalculationMonth = 4,
					TaxCalculationYear = 2016,
					ExcludedHoldKeys = new List<string>(),
					Jurisdiction = _jurisdiction,
					OwnerKey = _ownerKey,
					PageNumber = 0,
					PageSize = 100,
					PropertyTypes = new List<string>
					{
						"real",
						"personal",
						"oil",
						"Mobile Home",
						"other",
						"unknown"
					},
					SortBy = Option_SortBy.TotalDueDescending,
					SubjurisdictionKeys = new List<string>()
				};
				return queryModel;
			}

			[Test][Retry(2)]
			public void Given_range_and_owner_id__Should_clear_the_range_and_amount_type_for_the_first_request_coming_from_owner_results_link()
			{
				var substantialListRequestModel = GetSubstantialListRequestModel();
				substantialListRequestModel.RangeFrom = 5000;
				substantialListRequestModel.RangeTo = 50000;
				_mediator.Send(new AddEntryToSession.Request(SetupSubstantialListOwnerAngular.RequestModel, substantialListRequestModel)).Wait();

				var pagingData = GetPagingData();
				pagingData.List.Add(new PropertyOwnerPagingData
				{
					OwnerKey = substantialListRequestModel.OwnerKey,
					OwnerName = "Bob",
					Address = new Address()
				});
				_mediator.Send(new AddEntryToSession.Request(SetupSubstantialListOwnerAngular.OwnersPagingDataKey, pagingData)).Wait();

				var model = SubcutaneousSubstantialListControllerWrapper.OwnerRequest(substantialListRequestModel.OwnerKey);
				model.AmountType.SelectedValue?.Value.ShouldBeNull();
				model.RangeFrom.ShouldBeNull();
				model.RangeTo.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_selected_an_owner_above_certain_base_tax_range__Should_return_accounts_with_base_tax_above_the_selected_range()
			{
				var queryModel = GetSubstantialListQueryModel();

				queryModel.AmountType = AmountType.BaseTax;
				queryModel.AmountDueRangeFrom = _baseTax - 1000;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				var response = _substantialListAccountService.Get(queryModel, null);
				response.List.Count.ShouldBeGreaterThan(0);
			}

			[Test][Retry(2)]
			public void Given_selected_an_owner_above_certain_total_amount_range__Should_return_accounts_in_the_owner_with_total_due_above_the_selected_range()
			{
				var queryModel = GetSubstantialListQueryModel();
				queryModel.AmountType = AmountType.TotalDue;
				queryModel.AmountDueRangeFrom = _totalDue - 1000;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				var response = _substantialListAccountService.Get(queryModel, null);
				response.List.Count.ShouldBeGreaterThan(0);
			}

			[Test][Retry(2)]
			public void Given_selected_an_owner_above_certain_total_amount_range_and_ExcludeAccountsWithNoAttorneyFees___Should_return_all_the_accounts_in_the_owner_with_total_due_above_the_selected_range()
			{
				var queryModel = GetSubstantialListQueryModel();
				queryModel.AmountType = AmountType.TotalDue;
				queryModel.AmountDueRangeFrom = _totalDue - 1000;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				var response = _substantialListAccountService.Get(queryModel, null);
				response.List.Count.ShouldBeGreaterThan(0);
			}

			[Test][Retry(2)]
			public void Given_selected_an_owner_below_certain_base_tax_range__Should_return_all_the_accounts_in_the_owner_with_base_tax_below_the_selected_range()
			{
				var queryModel = GetSubstantialListQueryModel();
				queryModel.AmountType = AmountType.BaseTax;
				queryModel.AmountDueRangeTo = _baseTax + 1000;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				var response = _substantialListAccountService.Get(queryModel, null);
				response.List.Count.ShouldBeGreaterThan(0);
			}

			[Test][Retry(2)]
			public void Given_selected_an_owner_below_certain_total_amount_range__Should_return_all_the_accounts_in_the_owner_with_total_due_below_the_selected_range()
			{
				var queryModel = GetSubstantialListQueryModel();
				queryModel.AmountType = AmountType.TotalDue;
				queryModel.AmountDueRangeTo = _totalDue + 1000;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
				var response = _substantialListAccountService.Get(queryModel, null);
				response.List.Count.ShouldBeGreaterThan(0);
			}

			[Test][Retry(2)]
			public void Given_selected_an_owner_below_certain_total_amount_range_and_ExcludeAccountsWithNoAttorneyFees__Should_return_all_the_accounts_in_the_owner_with_total_due_below_the_selected_range()
			{
				var queryModel = GetSubstantialListQueryModel();
				queryModel.AmountType = AmountType.TotalDue;
				queryModel.AmountDueRangeTo = _totalDue + 1000;
				queryModel.AccountsWithNoAttorneyFees = Option_IncludeExclude.Exclude;
				var response = _substantialListAccountService.Get(queryModel, null);
				response.List.Count.ShouldBeGreaterThan(0);
			}
		}
	}
}