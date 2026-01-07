using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Core.Service
{
	[UsedImplicitly]
	public class TractServiceTests
	{
		[UsedImplicitly]
		public class When_asked_to_get_non_Mvba_Clients_not_associated_with_the_tract
		{
			[TestFixture]
			public class Given_a_Case_having_both_Mvba_Clients_and_non_Mvba_Clients_and_a_Tract_with_an_associated_non_Mvba_Client
			{
				private Case _case;
				private Party _party1;
				private Party _party2;
				private Party _party3;
				private Party _party4;
				private IEnumerable<Party> _result;
				private Tract _tract;
				private GetNonMvbaClients _tractService;

				[SetUp]
				public void BeforeEachTest()
				{
					var mocker = new RhinoAutoMocker<GetNonMvbaClients>();
					_tractService = mocker.ClassUnderTest;

					var @case = new Case();
					_party1 = new Party
					          {
						          Id = 1,
						          Name = "Party1",
						          ClientType = ClientType.NonMvbaClient
					          };

					_party2 = new Party
					          {
						          Id = 2,
						          Name = "Party2",
						          ClientType = ClientType.NonMvbaClient
					          };

					_party3 = new Party
					          {
						          Id = 3,
						          Name = "Party3",
						          ClientType = ClientType.NonMvbaClient
					          };

					_party4 = new Party
					          {
						          Id = 4,
						          Name = "Party4",
						          ClientType = ClientType.MvbaClient
					          };

					@case.Parties.Add(_party1);
					@case.Parties.Add(_party2);
					@case.Parties.Add(_party3);
					@case.Parties.Add(_party4);

					_case = @case;
				}

				[Test][Retry(2)]
				public void Should_not_return_Mvba_Clients_that_are_associated_with_the_tract()
				{
					Test.Given(_tractService)
						.When(Asked_to_get_non_Mvba_Clients)
						.With(A_tract)
						.With(An_Mvba_Client_associated_with_the_tract)
						.Should(Not_return_Mvba_Clients)
						.Verify();
				}

				[Test][Retry(2)]
				public void Should_not_return_Mvba_Clients_that_are_not_associated_with_the_tract()
				{
					Test.Given(_tractService)
						.When(Asked_to_get_non_Mvba_Clients)
						.With(A_tract)
						.Should(Not_return_Mvba_Clients)
						.Verify();
				}

				[Test][Retry(2)]
				public void Should_not_return_non_Mvba_Clients_that_are_associated_with_the_tract()
				{
					Test.Given(_tractService)
						.When(Asked_to_get_non_Mvba_Clients)
						.With(A_tract)
						.With(A_non_Mvba_Client_associated_with_the_tract)
						.Should(Not_return_non_Mvba_Clients_that_are_associated_with_the_tract)
						.Verify();
				}

				[Test][Retry(2)]
				public void Should_return_non_Mvba_Clients_that_are_not_associated_with_the_tract()
				{
					Test.Given(_tractService)
						.When(Asked_to_get_non_Mvba_Clients)
						.With(A_tract)
						.With(A_non_Mvba_Client_associated_with_the_tract)
						.Should(Return_non_Mvba_Clients_not_associated_with_the_tract)
						.Should(Not_return_Mvba_Clients)
						.Verify();
				}

				private void A_non_Mvba_Client_associated_with_the_tract()
				{
					_tract.NonMvbaClients.Add(new NonMvbaClientTract
					                          {
						                          Tract = _tract,
						                          Party = _party1
					                          });
				}

				private void A_tract()
				{
					_tract = new Tract
					         {
						         Id = 1,
						         Case = _case
					         };
				}

				private void An_Mvba_Client_associated_with_the_tract()
				{
					_tract.NonMvbaClients.Add(new NonMvbaClientTract
					                          {
						                          Tract = _tract,
						                          Party = _party1
					                          });
				}

				private void Asked_to_get_non_Mvba_Clients()
				{
					_result = GetNonMvbaClients.Get(_tract);
				}

				private void Not_return_Mvba_Clients()
				{
					_result.Any(x => x.ClientType == ClientType.MvbaClient).ShouldBeFalse();
				}

				private void Not_return_non_Mvba_Clients_that_are_associated_with_the_tract()
				{
					_result.Any(x => _tract.NonMvbaClients.Any(y => y.Party == x)).ShouldBeFalse();
				}

				private void Return_non_Mvba_Clients_not_associated_with_the_tract()
				{
					_result.Count().ShouldBeEqualTo(2);
					_result.Contains(_party2).ShouldBeTrue();
					_result.Contains(_party3).ShouldBeTrue();
				}
			}
		}

		[TestFixture]
		public class When_asked_to_get_years_due : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_tract_with_1_inactive_property_account_and_1_active_property_account__should_not_include_the_data_from_the_inactive_property_account()
			{
				var tract = new Tract();
				var inactive = new TractPropertyAccount
				               {
					               AccountNumber = "a",
					               Inactive = true
				               };
				inactive.TractTaxRecords.Add(new TractTaxRecord
				                             {
					                             TaxYear = 2012
				                             });
				tract.TractPropertyAccounts.Add(inactive);
				var active = new TractPropertyAccount
				             {
					             AccountNumber = "b",
					             Inactive = false
				             };
				active.TractTaxRecords.Add(new TractTaxRecord
				                           {
					                           TaxYear = 2011
				                           });
				tract.TractPropertyAccounts.Add(active);
				var result = GetTractYearsDue.Get(tract);
				result.ShouldBeEqualTo("2011");
			}
		}


		[TestFixture]
		public class When_asked_if_a_Tract_is_a_resale : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_the_tract_is_a_resale_but_is_bid_in_trust_in_the_sale_being_viewed__should_return_empty_string()
			{
				var tract = new Tract();
				var saleTractsField = typeof(Tract).GetField("_saleTracts", BindingFlags.NonPublic| BindingFlags.Instance);
				var thisSale = new SaleTract
				                {
					                Sale = new Sale{SaleDate = new DateTime(2013, 1, 1)},
					                Status = TractSaleStatus.BidInTrust,
					                Tract = tract
				                };
			
				var futureSale = new SaleTract
				                {
					                Sale = new Sale{SaleDate = new DateTime(2014, 1, 1)},
					                Status = TractSaleStatus.SalePending,
					                Tract = tract
				                };
                                
                Debug.Assert(!(saleTractsField is null));
                saleTractsField.SetValue(tract, new List<SaleTract> { thisSale, futureSale });
				futureSale.IsReSale().ShouldBeTrue();
				tract.IsReSale().ShouldBeTrue();

				var result = DisplayTractIsReSale.Display(tract, thisSale.Status);
				result.ShouldBeEqualTo(DisplayTractIsReSale.ToDisplayWhenTractIsNotResale);
			}		
			
			[Test][Retry(2)]
			public void Given_the_tract_is_a_resale_and_is_not_bid_in_trust_in_the_sale_being_viewed__should_return__Resale()
			{
				var tract = new Tract();
				var saleTractsField = typeof(Tract).GetField("_saleTracts", BindingFlags.NonPublic| BindingFlags.Instance);
				var thisSale = new SaleTract
				                {
					                Sale = new Sale{SaleDate = new DateTime(2013, 1, 1)},
					                Status = TractSaleStatus.BidInTrust,
					                Tract = tract
				                };
			
				var futureSale = new SaleTract
				                {
					                Sale = new Sale{SaleDate = new DateTime(2014, 1, 1)},
					                Status = TractSaleStatus.SalePending,
					                Tract = tract
				                };

                Debug.Assert(!(saleTractsField is null));
                saleTractsField.SetValue(tract, new List<SaleTract> { thisSale, futureSale });
				futureSale.IsReSale().ShouldBeTrue();
				tract.IsReSale().ShouldBeTrue();

				var result = DisplayTractIsReSale.Display(tract, futureSale.Status);
				result.ShouldBeEqualTo(DisplayTractIsReSale.ToDisplayWhenTractIsResale);
			}
			[Test][Retry(2)]
			public void Given_the_tract_is_not_aa_resale__should_return_empty_string()
			{
				var tract = new Tract();
				var saleTractsField = typeof(Tract).GetField("_saleTracts", BindingFlags.NonPublic| BindingFlags.Instance);
				var thisSale = new SaleTract
				                {
					                Sale = new Sale{SaleDate = new DateTime(2013, 1, 1)},
					                Status = TractSaleStatus.BidInTrust,
					                Tract = tract
				                };

                Debug.Assert(!(saleTractsField is null));
                saleTractsField.SetValue(tract, new List<SaleTract> { thisSale });
				thisSale.IsReSale().ShouldBeFalse();
				tract.IsReSale().ShouldBeFalse();

				var result = DisplayTractIsReSale.Display(tract, thisSale.Status);
				result.ShouldBeEqualTo(DisplayTractIsReSale.ToDisplayWhenTractIsNotResale);
			}
		}

		[TestFixture]
		public class When_asked_to_split_tracts : SubcutaneousIntegrationTestBase
		{
			private const string PropertyAccountLegalDescription = "Joe's Tools";
			private Tract _tract;
			private Case _case;
			private Alert _result;
			private SplitTract _tractService;
			private CheckBoxListFormData _model;
			private Jurisdiction _jurisdiction;
			private TractPropertyAccount _propertyAccount1;
			private TractPropertyAccount _propertyAccount2;

			protected override void Before_Each_Test()
			{
				_tractService = IoCUtility.GetInstance<SplitTract>();
				_tract = GetTract();
				_model = new CheckBoxListFormData
				{
					Id = _tract.Id.ToString()
				};
				_jurisdiction = NewTestObject.Jurisdiction();
			}

			[Test][Retry(2)]
			public void Given_an_inactive_tract()
            {
                Inactive_tract();
                SubcutaneousTractControllerWrapper.Split(_model, null, false);
			}

			[Test][Retry(2)]
			public void Given_empty_list_of_tract_property_account_ids()
            {
                Empty_list_of_tractPropertyAccountIds();
                SubcutaneousTractControllerWrapper.Split(_model, "Select a Tract Property Account.", false);
			}

			[Test][Retry(2)]
			public void Given_tract_with_only_one_tract_property_account()
            {
                Tract_with_only_one_property_account();
                SubcutaneousTractControllerWrapper.Split(_model, "There is only one property account. There is no need to split it.", false);
			}

			[Test][Retry(2)]
			public void Given_tract_that_belong_to_sale()
            {
                tract_with_sale();
                SubcutaneousTractControllerWrapper.Split(_model, "Cannot Split as the Tract is on a Sale.", false);
			}
			
			[Test][Retry(2)]
			public void Given_a_tract_with_two_property_accounts_with_same_account_number()
            {
                Duplicate_account_numbers();
                SubcutaneousTractControllerWrapper.Split(_model, "Cannot split Account Number A1234 into separate tracts", false);
			}

			[Test][Retry(2)]
			public void Given_valid_tract_with_two_property_accounts()
			{
				Test.Given(_tractService)
					.When(Asked_to_split_tract)
					.With(Valid_list_of_tractPropertyAccountIds)
					.Should(Split_the_tract_into_two_tracts)
					.Should(Return_success_notification)
					.Verify();
			}

			private void Split_the_tract_into_two_tracts()
			{
				_case.Tracts.Count.ShouldBeEqualTo(2);
				_case.Tracts.Select(x => x.AccountNumber).Any(x => x == _propertyAccount1.AccountNumber).ShouldBeTrue();
				_case.Tracts.Select(x => x.AccountNumber).Any(x => x == _propertyAccount2.AccountNumber).ShouldBeTrue();
				_propertyAccount1.Tract.AccountNumber.ShouldNotBeEqualTo(_propertyAccount2.AccountNumber);
			}
			
			private void Tract_with_only_one_property_account()
			{
				var tractPropertyAccount1 = GetTractPropertyAccount1();
				_tract.TractPropertyAccounts.Add(tractPropertyAccount1);
				Repository.Save(tractPropertyAccount1);
				_model.ItemIds = new List<string>
				{
					tractPropertyAccount1.Id.ToString()
				};
			}

			private void Asked_to_split_tract()
            {
				_result = SubcutaneousTractControllerWrapper.Split(_model).Alert;
            }

			private void Inactive_tract()
			{
				_tract.Inactive = true;
				Repository.Save(_tract);
				_model.ItemIds = new List<string>();
			}

			private void Empty_list_of_tractPropertyAccountIds()
			{
				_model.ItemIds = new List<string>();
			}

			private static Tract GetTract()
			{
				var tract = new Tract
				            {
					            AccountNumber = "A1234/A2345",
					            LegalDescription = PropertyAccountLegalDescription,
								DisplayOrderNumber = 2
				            };

				Repository.Save(tract);
				return tract;
			}

			private TractPropertyAccount GetTractPropertyAccount1()
			{
				var tractPropertyAccount = new TractPropertyAccount
				{
					AccountNumber = "A1234",
					LegalDescription = "LD1",
					Jurisdiction = _jurisdiction
				};
				_tract.TractPropertyAccounts.Add(tractPropertyAccount);
				Repository.Save(tractPropertyAccount);
				return tractPropertyAccount;
			}

			private TractPropertyAccount GetTractPropertyAccount2()
			{
				var tractPropertyAccount = new TractPropertyAccount
				{
					AccountNumber = "A2345",
					LegalDescription = "LD2",
					Jurisdiction = _jurisdiction
				};
				_tract.TractPropertyAccounts.Add(tractPropertyAccount);
				Repository.Save(tractPropertyAccount);
				return tractPropertyAccount;
			}

            private void Return_success_notification()
			{
				_result.IsSuccess().ShouldBeTrue(_result.ToString());
			}

			private void tract_with_sale()
			{
				var county = TestObjects.AnyCounty;
				Repository.Save(county);

				var lawOfficer = NewTestObject.LawOfficer();
				Repository.Save(lawOfficer);

				var sale = new Sale
				{
					SaleDate = new DateTime(2018, 6, 12),
					County = county,
					SaleOfficer = lawOfficer
				};
				var saleTract = new SaleTract
				{
					Sale = sale,
					Tract = _tract
				};
				Repository.Save(saleTract);

				var propertyAccount1 = GetTractPropertyAccount1();
				var propertyAccount2 = GetTractPropertyAccount2();
				_model.ItemIds = new List<string>
				{
					propertyAccount1.Id.ToString(),
					propertyAccount2.Id.ToString()
				};
			}

			private static LegalAssistant GetLegalAssistant()
			{
				var legalAssistant = NewTestObject.LegalAssistant();
				Repository.Save(legalAssistant);
				return legalAssistant;
			}

			private void Valid_list_of_tractPropertyAccountIds()
			{
				_case = new Case
				{
					LegalAssistant = GetLegalAssistant(),
					SuitType = SuitType.Suit
				};

				Repository.Save(_case);
				_case.Tracts.Add(_tract);
				Repository.Save(_case);

				_propertyAccount1 = GetTractPropertyAccount1();
				_propertyAccount2 = GetTractPropertyAccount2();
				_model.ItemIds = new List<string>
				{
					_propertyAccount1.Id.ToString(),
					_propertyAccount2.Id.ToString()
				};
			}

			private void Duplicate_account_numbers()
			{
				_propertyAccount1 = GetTractPropertyAccount1();
				_propertyAccount2 = new TractPropertyAccount
				{
					AccountNumber = "A1234",
					LegalDescription = "LD1",
					Jurisdiction = NewTestObject.Jurisdiction()
				};
				_tract.TractPropertyAccounts.Add(_propertyAccount2);
				Repository.Save(_propertyAccount2);
				_model.ItemIds = new List<string>
				{
					_propertyAccount1.Id.ToString()
				};
			}
		}

		[TestFixture]
		public class When_asked_to_merge_tracts : SubcutaneousIntegrationTestBase
		{
			private const string PropertyAccountLegalDescription = "Joe's Tools";
			private Case _case;
			private List<Defendant> _defendants;
			private Alert _result;
			private MergeSuitTractsModel _model;

			protected override void Before_Each_Test()
			{
				_case = GetCase();
				_model = new MergeSuitTractsModel
				{
					Id = _case.Id.ToString()
				};
			}

			[Test][Retry(2)]
			public void Given_an_inactive_case()
            {
                Inactive_case();
                SubcutaneousTractControllerWrapper.Merge(_model, null, false);
			}

			[Test][Retry(2)]
			public void Given_empty_list_of_tract_property_account_ids()
            {
                Empty_list_of_tractPropertyAccountIds();
                SubcutaneousTractControllerWrapper.Merge(_model, null, false);
			}

			[Test][Retry(2)]
			public void Given_tract_property_account_ids_of_one_tract()
            {
                One_tract_with_multiple_property_accounts();
                SubcutaneousTractControllerWrapper.Merge(_model, "Cannot Merge property accounts within the same tract.", false);
			}

			[Test][Retry(2)]
			public void Given_tract_property_account_ids_with_duplicate_account_numbers_in_existing_tracts()
			{
				Test.Static()
					.When(Asked_to_merge_tracts)
					.With(Duplicate_account_numbers_in_tracts)
					.Should(Return_success_notification)
					.Should(Return_one_tract)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_with_two_property_accounts_with_same_account_number()
            {
                Duplicate_account_numbers_within_tract();
                SubcutaneousTractControllerWrapper.Merge(_model, "Cannot split Account Number A2 into multiple tracts", false);
			}

			[Test][Retry(2)]
			public void Given_two_tracts_one_with_two_property_accounts_and_the_other_with_one_property_account()
			{
				Test.Static()
					.When(Asked_to_merge_tracts)
					.With(Two_tracts_one_two_accounts_and_the_other_with_one)
					.Should(Return_success_notification)
					.Should(Return_two_tracts)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_with_two_property_accounts_with_same_account_number_ignoring_leading_zeroes()
            {
                Duplicate_account_numbers_with_leading_zeroes_within_tract();
                SubcutaneousTractControllerWrapper.Merge(_model, "Cannot split Account Number A2 into multiple tracts", false);
			}

			[Test][Retry(2)]
			public void Given_tract_property_account_ids_that_belong_to_sale()
            {
                tracts_with_sale();
                SubcutaneousTractControllerWrapper.Merge(_model, "Cannot Merge Tracts that belong to a Sale.", false);
			}
			
			[Test][Retry(2)]
			public void Given_valid_tract_property_account_ids_have_selected_legal_description_deed_reference_market_value()
            {
                Test.Static()
					.When(Asked_to_merge_tracts)
					.With(Valid_list_of_tractPropertyAccountIds)
					.With(With_selected_legal_description_deed_reference_market_value)
					.Should(Add_newly_merged_tracts_to_case)
					.Should(Return_success_notification)
					.Should(set_selected_legal_description_deed_reference_market_value)
					.Should(Not_affect_the_disabled_tracts)
					.Should(Renumber_disabled_tracts_to_the_end)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_valid_tract_numbers_and_tract_property_account_ids_with_defendants_on_tracts()
			{
				Test.Static()
					.When(Asked_to_merge_tracts)
					.With(Valid_list_of_tractNumbers_and_tractPropertyAccountIds_with_defendants_on_tracts)
					.Should(Add_newly_merged_tracts_to_case)
					.Should(Transfer_defendants_to_newly_merged_tracts)
					.Should(Return_success_notification)
					.Should(Not_affect_the_disabled_tracts)
					.Verify();
			}

			private void Add_newly_merged_tracts_to_case()
			{
				var resultAccountNumbers = _case.ActiveTracts.Select(x => x.AccountNumber).ToList();
				resultAccountNumbers.Count.ShouldBeEqualTo(1);
				resultAccountNumbers.FirstOrDefault().ShouldBeEqualTo("A1/A2/A3/A4");
			}

			private void Asked_to_merge_tracts()
			{
				_result = SubcutaneousTractControllerWrapper.Merge(_model).Alert;
			}

			private void One_tract_with_multiple_property_accounts()
			{
				var tract1 = GetTract1();
				tract1.AccountNumber = "A1/A2";
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tractPropertyAccounts = new List<TractPropertyAccount>
				                         {
					                         TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
					                         TractPropertyAccount("A2", "L2", "AN2", tract1)
				                         };

				_model.Id = _case.Id.ToString();
				_model.ItemIds = tractPropertyAccounts.Select(x => x.Id).ToList();
			}

			private void Duplicate_account_numbers_in_tracts()
			{
				_case.Tracts.Clear();
				
				var tract1 = new Tract
				{
					AccountNumber = "00A1"
				};
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tract3 = GetTract1();
				tract3.AccountNumber = "A1";
				_case.Tracts.Add(tract3);
				Repository.Save(tract3);

				var tractPropertyAccounts = new List<TractPropertyAccount>
				                         {
					                         TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
					                         TractPropertyAccount("A1", "L2", "AN2", tract3),
				                         };

				_model.Id = _case.Id.ToString();
				_model.ItemIds = tractPropertyAccounts.Select(x => x.Id).ToList();
			}

			private void Duplicate_account_numbers_within_tract()
			{
				var tract2 = GetTract2();
				tract2.AccountNumber = "A1";
				tract2.Inactive = true;
				_case.Tracts.Add(tract2);
				Repository.Save(tract2);

				var tract1 = GetTract1();
				tract1.AccountNumber = "A2/A3";
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tractPropertyAccount1 = TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1);
				var tractPropertyAccount2 = TractPropertyAccount("A2", "L2", "AN2", tract2);
				TractPropertyAccount("A2", "L3", "AN3", tract2);

				_model.Id = _case.Id.ToString();
				_model.ItemIds = new List<int>
				{
					tractPropertyAccount1.Id,
					tractPropertyAccount2.Id
				};
			}

			private void Two_tracts_one_two_accounts_and_the_other_with_one()
			{
				_case.Tracts.Clear();
				Repository.Save(_case);

				var tract1 = GetTract1();
				tract1.AccountNumber = "A1";
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tract2 = GetTract2();
				tract2.AccountNumber = "A2/A3";
				tract2.Inactive = true;
				_case.Tracts.Add(tract2);
				Repository.Save(tract2);


				var tractPropertyAccount1 = TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1);
				var tractPropertyAccount2 = TractPropertyAccount("A2", "L2", "AN2", tract2);
				TractPropertyAccount("A3", "L3", "AN3", tract2);

				_model.Id = _case.Id.ToString();
				_model.ItemIds = new List<int>
				{
					tractPropertyAccount1.Id,
					tractPropertyAccount2.Id
				};
			}

			private void Duplicate_account_numbers_with_leading_zeroes_within_tract()
			{
				var tract2 = GetTract2();
				tract2.AccountNumber = "A1";
				tract2.Inactive = true;
				_case.Tracts.Add(tract2);
				Repository.Save(tract2);

				var tract1 = GetTract1();
				tract1.AccountNumber = "A2/A3";
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tractPropertyAccount1 = TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1);
				var tractPropertyAccount2 = TractPropertyAccount("A2", "L2", "AN2", tract2);
				TractPropertyAccount("000A2", "L3", "AN3", tract2);

				_model.Id = _case.Id.ToString();
				_model.ItemIds = new List<int>
				{
					tractPropertyAccount1.Id,
					tractPropertyAccount2.Id
				};
			}

			private void Inactive_case()
			{
				var @case = new Case
				{
					LegalAssistant = GetLegalAssistant(),
					SuitType = SuitType.Suit,
					Inactive = true
				};
				Repository.Save(@case);

				_model.ItemIds = new List<int>();
				_model.Id = @case.Id.ToString();
			}

			private void Empty_list_of_tractPropertyAccountIds()
			{
				_model.ItemIds = new List<int>();
			}

			private static Case GetCase()
			{
				var @case = new Case
				            {
					            LegalAssistant = GetLegalAssistant(),
								SuitType = SuitType.Suit
				            };
				Repository.Save(@case);
				@case.Tracts.Add(new Tract
				                 {
					                 AccountNumber = "disabled",
					                 Inactive = true,
					                 DisplayOrderNumber = 1
				                 });

				var caseEvent = new CaseEvent
				{
					Case = @case,
					CreateDate = new DateTime(2014, 5,21),
					CreatedBy = new User(),
					Details = "this is a comment",
					Event = SuitCaseEventType.Comment,
					EventDate = new DateTime(2014, 5, 21)
				};
				Repository.Save(caseEvent);
				@case.CaseHistory.Add(caseEvent);

				return @case;
			}

			private static LegalAssistant GetLegalAssistant()
			{
				var legalAssistant = NewTestObject.LegalAssistant();
				Repository.Save(legalAssistant);
				return legalAssistant;
			}

			private static Tract GetTract1()
			{
				return new Tract
				       {
					       AccountNumber = "A1/A2"
				       };
			}

			private static Tract GetTract2()
			{
				return new Tract
				       {
					       AccountNumber = "A3/A4"
				       };
			}

			private void set_selected_legal_description_deed_reference_market_value()
			{
				var tract = _case.ActiveTracts.FirstOrDefault();
				tract?.LegalDescription.ShouldBeEqualTo(_model.LegalDescription.SelectedValue);
				tract?.DeedReference.ShouldBeEqualTo(_model.DeedReference.SelectedValue);
				tract?.MarketValue.ShouldBeEqualTo(_model.MarketValue.SelectedValue);
			}

			private void Not_affect_the_disabled_tracts()
			{
				_case.InactiveTracts.Count.ShouldBeEqualTo(1);
			}

			private void Renumber_disabled_tracts_to_the_end()
			{
				var maxActiveTractDisplayOrderNumber = _case.Tracts.Where(x => !x.Inactive).Max(x => x.DisplayOrderNumber);
				_case.Tracts.Where(x => x.Inactive).All(x => x.DisplayOrderNumber > maxActiveTractDisplayOrderNumber).ShouldBeTrue();
			}

            private void Return_two_tracts()
			{
				_case.Tracts.Count.ShouldBeEqualTo(2);
				_case.Tracts.Select(x => x.AccountNumber).ShouldContainAllInOrder(new[] { "A3", "A1/A2" });
			}

			private void Return_one_tract()
			{
				_case.Tracts.Count.ShouldBeEqualTo(1);
				_case.Tracts.Select(x => x.AccountNumber).ShouldContainAllInOrder(new[] { "A1" });
			}

            private void Return_success_notification()
			{
				_result.IsSuccess().ShouldBeTrue(_result.ToString());
			}

			private static TractPropertyAccount TractPropertyAccount(string accountNumber, string legalDescription, string assessedName, Tract tract)
			{
				var tractPropertyAccount = NewTestObject.TractPropertyAccount(
					x => x.AccountNumber = accountNumber,
					x => x.LegalDescription = legalDescription,
					x => x.AssessedName = assessedName,
					x => x.Tract = tract);
				Repository.Save(tractPropertyAccount);

				return tractPropertyAccount;
			}

			private void tracts_with_sale()
			{
				_case = GetCase();
				var county = TestObjects.AnyCounty;
				Repository.Save(county);

				var lawOfficer = NewTestObject.LawOfficer();
				Repository.Save(lawOfficer);

				var sale = new Sale
				{
					SaleDate = new DateTime(2018, 6, 12),
					County = county,
					SaleOfficer = lawOfficer
				};
				var tract1 = GetTract1();
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);
				var saleTract1 = new SaleTract
				{
					Sale = sale,
					Tract = tract1
				};
				Repository.Save(saleTract1);

				var tract2 = GetTract2();
				_case.Tracts.Add(tract2);
				Repository.Save(tract2);

				var saleTract2 = new SaleTract
				{
					Sale = sale,
					Tract = tract2
				};
				Repository.Save(saleTract2);

				var tractPropertyAccounts = new List<TractPropertyAccount>
				                         {
					                         TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
					                         TractPropertyAccount("A2", "L2", "AN2", tract2),
					                         TractPropertyAccount("A1", "L3", "AN3", tract1),
					                         TractPropertyAccount("A2", "L4", "AN4", tract2)
				                         };

				_model.Id = _case.Id.ToString();
				_model.ItemIds = tractPropertyAccounts.Select(x => x.Id).ToList();
			}

			private void With_selected_legal_description_deed_reference_market_value()
			{
				_model.LegalDescription.SelectedValue = "Legal Description";
				_model.DeedReference.SelectedValue = "Deed Reference";
				_model.MarketValue.SelectedValue = 2.0m;
			}

			private void Transfer_defendants_to_newly_merged_tracts()
			{
				var defendantCount = _case.ActiveTracts.FirstOrDefault()?.Defendants?.Count ?? 0;
				defendantCount.ShouldBeEqualTo(_defendants.Count);
			}

			private void Valid_list_of_tractPropertyAccountIds()
			{
				_case = GetCase();

				var tract1 = GetTract1();
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tract2 = GetTract2();
				_case.Tracts.Add(tract2);
				Repository.Save(tract2);

				var tractPropertyAccounts = new List<TractPropertyAccount>
				                         {
					                         TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
					                         TractPropertyAccount("A2", "L2", "AN2", tract1),
					                         TractPropertyAccount("A3", "L3", "AN3", tract2),
					                         TractPropertyAccount("A4", "L4", "AN4", tract2)
				                         };

				_model.Id = _case.Id.ToString();
				_model.ItemIds = tractPropertyAccounts.Select(x => x.Id).ToList();
			}

			private void Valid_list_of_tractNumbers_and_tractPropertyAccountIds_with_defendants_on_tracts()
			{
				_case = GetCase();

				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Name = "D1",
						              Case = _case
					              },
					              new Defendant
					              {
						              Name = "D2",
						              Case = _case
					              },
					              new Defendant
					              {
						              Name = "D3",
						              Case = _case
					              }
				              };
				foreach (var defendant in _defendants)
				{
					Repository.Save(defendant);
				}

				var tract1 = GetTract1();
				tract1.Defendants.Add(_defendants[0]);
				tract1.Defendants.Add(_defendants[1]);
				_case.Tracts.Add(tract1);
				Repository.Save(tract1);

				var tract2 = GetTract2();
				tract2.Defendants.Add(_defendants[1]);
				tract2.Defendants.Add(_defendants[2]);
				_case.Tracts.Add(tract2);
				Repository.Save(tract2);

				var tractPropertyAccounts = new List<TractPropertyAccount>
				                         {
					                         TractPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
					                         TractPropertyAccount("A2", "L2", "AN2", tract1),
					                         TractPropertyAccount("A3", "L3", "AN3", tract2),
					                         TractPropertyAccount("A4", "L4", "AN4", tract2)
				                         };

				_model.Id = _case.Id.ToString();
				_model.ItemIds = tractPropertyAccounts.Select(x => x.Id).ToList();
			}
		}
	}
}