using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.Tests.Core.Domain.Converters.ConvertToTractsTests
{
	[TestFixture]
	public class When_asked_to_merge_enterprise_property_accounts_to_tracts : SubcutaneousIntegrationTestBase
	{
		private List<EnterprisePropertyAccount> _enterprisePropertyAccounts;
		private ConvertToSuitCaseTractList _converter;
		private List<Tract> _tracts;
		private Jurisdiction _jurisdiction1;
		private Jurisdiction _jurisdiction2;

		protected override void Before_Each_Test()
		{
			base.Before_Each_Test();
			_jurisdiction1 = new Jurisdiction
			{
				JurisdictionCode = "LX"
			};
			Repository.Save(_jurisdiction1);

			_jurisdiction2 = new Jurisdiction
			{
				JurisdictionCode = "LY"
			};
			Repository.Save(_jurisdiction2);

			_converter = IoCUtility.GetInstance<ConvertToSuitCaseTractList>();
		}

		[Test][Retry(2)]
		public void Given_one_enterprise_property_account()
		{
			Test.Given(_converter)
				.When(Asked_to_convert_enterprise_property_accounts_to_tracts)
				.With(One_enterprise_property_account)
				.Should(Return_one_tract_with_one_property_account)
				.Verify();
		}

		[Test][Retry(2)]
		public void Given_three_enterprise_property_accounts_with_two_different_account_numbers()
		{
			Test.Given(_converter)
				.When(Asked_to_convert_enterprise_property_accounts_to_tracts)
				.With(Three_enterprise_property_accounts_with_two_different_account_numbers)
				.Should(Return_one_tract_with_two_property_accounts_and_one_tract_with_one_property_account)
				.Verify();
		}

		[Test][Retry(2)]
		public void Given_two_enterprise_property_accounts_with_different_account_numbers()
		{
			Test.Given(_converter)
				.When(Asked_to_convert_enterprise_property_accounts_to_tracts)
				.With(Two_enterprise_property_accounts_with_different_account_numbers)
				.Should(Return_two_tracts_with_one_property_account_each)
				.Verify();
		}

		[Test][Retry(2)]
		public void Given_two_enterprise_property_accounts_with_same_account_number()
		{
			Test.Given(_converter)
				.When(Asked_to_convert_enterprise_property_accounts_to_tracts)
				.With(Two_enterprise_property_accounts_with_same_account_numbers)
				.Should(Return_one_tract_with_two_property_accounts)
				.Verify();
		}

		private void Asked_to_convert_enterprise_property_accounts_to_tracts()
		{
			_tracts = _converter.Convert(_enterprisePropertyAccounts).ToList();
		}

		private static Tract GetTract(string accountNumber)
		{
			var tract = NewTestObject.Tract(x => x.AccountNumber = accountNumber);
			tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount(x => x.AccountNumber = accountNumber));
			return tract;
		}

		private void One_enterprise_property_account()
		{
			_enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				                     {
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A1",
											 JurisdictionKey = _jurisdiction1.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     }
				                     };
		}

		private void Return_one_tract_with_one_property_account()
		{
			_tracts.Count.ShouldBeEqualTo(1);
			_tracts.ForEach(x => x.TractPropertyAccounts.Count.ShouldBeEqualTo(1));
		}

		private void Return_one_tract_with_two_property_accounts()
		{
			_tracts.Count.ShouldBeEqualTo(1);
			_tracts.ForEach(x => x.TractPropertyAccounts.Count.ShouldBeEqualTo(2));
		}

		private void Return_one_tract_with_two_property_accounts_and_one_tract_with_one_property_account()
		{
			_tracts.Count.ShouldBeEqualTo(2);
			_tracts.Any(x => x.TractPropertyAccounts.Count == 2).ShouldBeTrue();
			_tracts.Any(x => x.TractPropertyAccounts.Count == 1).ShouldBeTrue();
		}

		private void Return_two_tracts_with_one_property_account_each()
		{
			_tracts.Count.ShouldBeEqualTo(2);
			_tracts.ForEach(x => x.TractPropertyAccounts.Count.ShouldBeEqualTo(1));
		}

		private void Three_enterprise_property_accounts_with_two_different_account_numbers()
		{
			_enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				                     {
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A1",
											 JurisdictionKey= _jurisdiction1.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     },
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A2",
											 JurisdictionKey = _jurisdiction1.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     },
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A1",
											 JurisdictionKey = _jurisdiction2.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     }
				                     };

			var tract = GetTract(_enterprisePropertyAccounts[0].AccountNumber);
			tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
				(
					x => x.AccountNumber = _enterprisePropertyAccounts[0].AccountNumber,
					x => x.Jurisdiction = NewTestObject.Jurisdiction()
				));
		}

		private void Two_enterprise_property_accounts_with_different_account_numbers()
		{
			_enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				                     {
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A1",
											 JurisdictionKey = _jurisdiction1.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     },
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A2",
											 JurisdictionKey = _jurisdiction2.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     }
				                     };
		}

		private void Two_enterprise_property_accounts_with_same_account_numbers()
		{
			_enterprisePropertyAccounts = new List<EnterprisePropertyAccount>
				                     {
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A1",
											 JurisdictionKey = _jurisdiction1.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     },
					                     new EnterprisePropertyAccount
					                     {
						                     AccountNumber = "A1",
											 JurisdictionKey = _jurisdiction2.Key,
											 MvbaOwner = new Owner
											 {
												 Name = "Owner"
											 }
					                     }
				                     };
			var tract = GetTract(_enterprisePropertyAccounts[0].AccountNumber);
			tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
				(
					x => x.AccountNumber = _enterprisePropertyAccounts[0].AccountNumber,
					x => x.Jurisdiction = NewTestObject.Jurisdiction()
				));
		}
	}
}