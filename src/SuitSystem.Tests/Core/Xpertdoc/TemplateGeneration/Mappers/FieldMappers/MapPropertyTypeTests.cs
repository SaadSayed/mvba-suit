using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapPropertyTypeTests
	{
        private class TestTemplate : IHavePropertyType
		{
			public bool IsOtherProperty { get; set; }
			public bool IsRealProperty { get; set; }
		}

		[TestFixture]
		public class When_asked_to_map_PropertyType
		{
			[Test][Retry(2)]
			public void Given_one_Tract_with_account_type_Real_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_to_true_and_IsOtherProperty_to_false()
			{
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>()
                };

                AddTractAndClaimant(PropertyAccountType.Real, selectedData);
                selectedData.Claimant = selectedData.Claimants.First();

                var mapper = new MapPropertyType();
                var testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
				testTemplate.IsRealProperty.ShouldBeTrue();
				testTemplate.IsOtherProperty.ShouldBeFalse();
			}

            private static int _numCalls;
            private static void AddTractAndClaimant(PropertyAccountType propertyAccountType, SelectedData selectedData)
            {
                var jurisdiction = new Jurisdiction
                {
                    JurisdictionCode = "L" + (_numCalls++).ToString().PadLeft(3, '0')
                };
                var bankruptcyPropertyAccount = new BankruptcyPropertyAccount
                {
                    AccountNumber = Guid.NewGuid().ToString(),
                    AccountType = PropertyAccountType.Real, // allow property account to have diff account type than the tract
                    Jurisdiction = jurisdiction
                };
                var tract = new BankruptcyTract
                {
                    AccountType = propertyAccountType
                };

                tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
                var bankruptcyClaim = new BankruptcyClaim
                {
                    BankruptcyPropertyAccount = bankruptcyPropertyAccount,
                    BankruptcyCaseEvent = new BankruptcyCaseEvent
                    {
                        CreateDate = new DateTime(2018, 7, 20)
                    }
                };
                bankruptcyPropertyAccount.AddBankruptcyClaim(bankruptcyClaim);
                var bankruptcyClaimTaxRecord = new BankruptcyClaimTaxRecord
                {
                    Id = 1,
                    BaseTax = 20,
                    ClaimType = BankruptcyClaimType.ProofOfClaim,
                    Subjurisdiction = new Subjurisdiction
                    {
                        Id = 2,
                        DisplayOrderNumber = 1
                    },
                    TaxYear = 2016,
                    BankruptcyPropertyAccount = bankruptcyPropertyAccount
                };
                bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Add(bankruptcyClaimTaxRecord);
                bankruptcyClaim.BankruptcyPropertyAccount = bankruptcyPropertyAccount;

                var claimant = new Claimant
                {
                    Jurisdiction = jurisdiction
                };
                claimant.AddBankruptcyClaim(bankruptcyClaim);

                selectedData.Claimants = selectedData.Claimants.Concat(new[] { claimant }).ToList();
                selectedData.ClaimantTracts = selectedData.ClaimantTracts.Concat(new[] { tract }).ToList();
            }

            [Test][Retry(2)]
			public void Given_one_Tract_with_account_type_Personal_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_to_false_and_IsOtherProperty_to_true()
			{
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>()
                };

                AddTractAndClaimant(PropertyAccountType.Personal, selectedData);
                selectedData.Claimant = selectedData.Claimants.First();

                var mapper = new MapPropertyType();
                var testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeFalse();
                testTemplate.IsOtherProperty.ShouldBeTrue();
            }

            [Test][Retry(2)]
            public void Given_one_Tract_with_account_type_Oil_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_to_false_and_IsOtherProperty_to_true()
            {
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>()
                };

                AddTractAndClaimant(PropertyAccountType.Oil, selectedData);
                selectedData.Claimant = selectedData.Claimants.First();

                var mapper = new MapPropertyType();
                var testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeFalse();
                testTemplate.IsOtherProperty.ShouldBeTrue();
            }

            [Test][Retry(2)]
            public void Given_one_Tract_with_account_type_Other_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_to_false_and_IsOtherProperty_to_true()
            {
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>()
                };

                AddTractAndClaimant(PropertyAccountType.Other, selectedData);
                selectedData.Claimant = selectedData.Claimants.First();

                var mapper = new MapPropertyType();
                var testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeFalse();
                testTemplate.IsOtherProperty.ShouldBeTrue();
            }

            [Test][Retry(2)]
            public void Given_one_Tract_with_account_type_MobileHome_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_to_false_and_IsOtherProperty_to_true()
            {
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>()
                };

                AddTractAndClaimant(PropertyAccountType.MobileHome, selectedData);
                selectedData.Claimant = selectedData.Claimants.First();

                var mapper = new MapPropertyType();
                var testTemplate = new TestTemplate();

                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeFalse();
                testTemplate.IsOtherProperty.ShouldBeTrue();
            }

            [Test][Retry(2)]
            public void Given_one_Tract_with_account_type_Unknown_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_to_false_and_IsOtherProperty_to_true()
            {
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>()
                };

                AddTractAndClaimant(PropertyAccountType.Unknown, selectedData);
                selectedData.Claimant = selectedData.Claimants.First();

                var mapper = new MapPropertyType();
                var testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeFalse();
                testTemplate.IsOtherProperty.ShouldBeTrue();
            }

            [Test][Retry(2)]
			public void Given_two_tracts_with_account_types_Real_and_Personal_having_accounts_linked_to_selected_claimants__should_set_IsRealProperty_and_IsOtherProperty_per_claimant()
            {
                var selectedData = new SelectedData
                {
                    Claimants = new List<Claimant>(),
                    DocumentType = DocumentType.ProofOfClaim,
                    ClaimantTracts = new List<BankruptcyTract>(),
                };

                AddTractAndClaimant(PropertyAccountType.Real, selectedData);
                AddTractAndClaimant(PropertyAccountType.Personal, selectedData);

                var mapper = new MapPropertyType();

                // first claimant
                selectedData.Claimant = selectedData.Claimants.First();

                var testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeTrue();
                testTemplate.IsOtherProperty.ShouldBeFalse();

                // second claimant
                selectedData.Claimant = selectedData.Claimants.Last();

                testTemplate = new TestTemplate();
                mapper.MapTo(testTemplate, new TemplateData(), selectedData);
                testTemplate.IsRealProperty.ShouldBeFalse();
                testTemplate.IsOtherProperty.ShouldBeTrue();
            }
		}
	}
}