using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Threading;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class SaleWorkingSetTests
	{
		[TestFixture]
		public class AddCaseToSaleTests : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Attempt_to_Add_Case_twice_should_result_in_only_one_entry_in_the_sale()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .ReturnToCase();

				suit
					.NewSaleWorkingSet()
					.GetWorkingSetListItemModel(x => workingSetModel = x)
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.AddToWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
				sale.Cases.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class OrderSaleCases : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_order_sale_cases()
			{
				WorkingSetListItemModel workingSetModel = null;
				DisplayOrderModel displayOrderModel = null;

				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;
				var saleWrapper = Wrappers.Subcutaneous
					.NewSaleWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
					.Set(x => x.CauseNumber = "C1234")
					.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
					.Set(x => x.JudgmentDate = new DateTime(2011, 12, 8))
					.Save()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoCaseList()
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2012, 12, 8))
					.Set(x => x.CauseNumber = "C3245")
					.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
					.Set(x => x.JudgmentDate = new DateTime(2012, 12, 10))
					.Save()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet();

				saleWrapper
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.NormalizeWorkingSetCaseDisplayOrderNumbers(workingSetModel.Id)
					.GetDisplayOrderModel(x => displayOrderModel = x);

				var saleCases = Wrappers.Subcutaneous.Repository.GetAll<SaleCase>().OrderBy(x => x.DisplayOrderNumber).ToList();
				saleCases.Count.ShouldBeEqualTo(2);
				saleCases.First().Case.Id.ShouldBeEqualTo(displayOrderModel.SortOrder.First());
				saleCases.Last().Case.Id.ShouldBeEqualTo(displayOrderModel.SortOrder.Last());
			}
		}


		[TestFixture]
		public class AddToMyWorkingSets : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Add_new_sale_working_set_to_my_list__Should_create_new_sale_and_add_to_my_lists()
			{
				Wrappers.Subcutaneous
				        .NewSaleWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				workingSets.First().IsCurrent.ShouldBeTrue();
				var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
				sales.Count.ShouldBeEqualTo(1);
				var saleHistory = sales.First().SaleHistory;
				saleHistory.Count.ShouldBeEqualTo(1);
				saleHistory.First().Event.ShouldBeEqualTo(SaleEventType.SaleCreated);
			}

			[Test][Retry(2)]
			public void Add_sale_working_set_to_my_list_that_already_exists_in_my_list__Should_not_create_new_sale_and_not_add_to_my_lists()
			{
				var saleWrapper = Wrappers.Subcutaneous
				                          .NewSaleWorkingSet(new DateTime(2012, 12, 13), TestObjects.AnyCounty, "Bob");

				try
				{
					saleWrapper.NewSaleWorkingSet(new DateTime(2012, 12, 13), TestObjects.AnyCounty, "John");
					Assert.Fail("should not be able to create a new sale");
				}
				catch (Exception e)
				{
					e.Message.ShouldContain("Sale is already in your working sets as 'Bob'");
				}

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				workingSets.First().IsCurrent.ShouldBeTrue();

				var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
				sales.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Add_sale_working_set_to_my_list_that_is_not_in_my_list_but_exists_in_the_system__Should_not_create_new_sale_and_should_add_to_my_lists()
			{
				Wrappers.Subcutaneous.NewSaleWorkingSet();
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("test\\" + TestObjects.NewUser().LoginName), null); // change current user
                Wrappers.Subcutaneous.NewSaleWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(2);
				workingSets.Last().IsCurrent.ShouldBeTrue();

				var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
				sales.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class RemoveCaseFromSaleTests : SubcutaneousIntegrationTestBase
		{
			//Refer to other Sale Working Set Tests in WorkingSetCaseTests

			[Test][Retry(2)]
			public void Attempt_to_remove_Case_from_sale_with_no_working_set_should_remove_the_case_from_sale()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseEditModel caseModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .GetModel(x => caseModel = x)
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
                                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
					.SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.RemoveFromMyWorkingSets()
					.GoToSortCases()
					.SelectCase(caseModel)
					.RemoveCaseFromSale(caseModel);

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);
				var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();
				sale.Cases.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class RemoveSaleFromMyWorkingSet : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_sale_working_set__should_be_able_to_remove_it_from_my_working_set_lists()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				Wrappers.Subcutaneous
				        .NewSaleWorkingSet()
				        .GetModel(x => workingSetModel = x)
				        .NewSuit()
						.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
						.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				        .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				        .Set(x => x.CauseNumber = "C1234")
				        .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				        .Save()
                        .ReturnToCase()
                        .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				        .AddToWorkingSet()
				        .GotoMyWorkingSets()
				        .EditWorkingSet_ExpectSale(workingSetModel)
				        .RemoveFromMyWorkingSets();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);

				var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
				sales.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class SaleTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_a_sale_working_set_with_cases_and_pending_tracts__should_not_be_able_to_delete_it()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				var subcutaneousSaleWorkingSetEditWrapper =
					suit
                        .Edit()
						.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
						.Update()
                        .ReturnToCase()
                        .SetWorkingSetToAddCaseTo(workingSetModel.Id)
						.AddToWorkingSet()
						.GotoMyWorkingSets()
						.EditWorkingSet_ExpectSale(workingSetModel)
						.GoToAddTracts()
						.SelectTract(tractModel.Id)
						.AddTractsToSale();

    			subcutaneousSaleWorkingSetEditWrapper.Delete("Cannot delete a sale that has associated tracts.", false, 422);
				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_a_sale_working_set_with_cases_and_withdrawn_tracts__should_not_be_able_to_delete_it()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
				                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				var subcutaneousSaleWorkingSetEditWrapper =
					suit
                        .Edit()
						.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
						.Update()
                        .ReturnToCase()
                        .SetWorkingSetToAddCaseTo(workingSetModel.Id)
						.AddToWorkingSet()
						.GotoMyWorkingSets()
						.EditWorkingSet_ExpectSale(workingSetModel)
						.GoToAddTracts()
						.SelectTract(tractModel.Id)
						.AddTractsToSale()
						.GoToRemoveTracts()
						.SelectTract(tractModel.Id)
						.RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn);

				subcutaneousSaleWorkingSetEditWrapper.Delete("Cannot delete a sale that has associated tracts.", false, 422);
				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_a_sale_working_set_with_cases_but_no_pending_or_withdrawn_tracts__should_be_able_to_delete_it()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				Wrappers.Subcutaneous
				        .NewSaleWorkingSet()
				        .GetModel(x => workingSetModel = x)
				        .NewSuit()
						.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
						.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				        .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				        .Set(x => x.CauseNumber = "C1234")
				        .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8)).Save()
                        .ReturnToCase()
                        .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				        .AddToWorkingSet()
				        .GotoMyWorkingSets()
				        .EditWorkingSet_ExpectSale(workingSetModel)
				        .Delete();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_sale_working_set_with_no_cases__should_be_able_to_delete_it()
			{
				WorkingSetListItemModel workingSetModel = null;

				Wrappers.Subcutaneous
				        .NewSaleWorkingSet()
				        .GetModel(x => workingSetModel = x)
				        .GotoMyWorkingSets()
				        .EditWorkingSet_ExpectSale(workingSetModel)
				        .Delete();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class SaleTractTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Can_reactivate_the_tract()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var tractSaleStatus = TractSaleStatus.Withdrawn;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(tractSaleStatus))
					.Update()
					.ReactivateTract();

				var saleTracts = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>().ToList();
				saleTracts.Count.ShouldBeEqualTo(1);
				saleTracts.First().Status.ShouldBeEqualTo(TractSaleStatus.SalePending);
			}

			[Test][Retry(2)]
			public void Can_remove_the_tract_from_sale()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.RemoveTractFromSale();

				var saleTracts = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>();
				saleTracts.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Can_save_fully_populated_Sale_Tract_with_Bid_in_trust_status()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				const int minimumBid = 50;
				var tractSaleStatus = TractSaleStatus.BidInTrust;
				const string trusteeName = "TrusteeName";
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.Set(x => x.MinimumBid = minimumBid)
					.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(tractSaleStatus))
					.Set(x => x.Trustee = trusteeName)
					.Update();

				var saleTract = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>().Single();
				saleTract.MinimumBid.ShouldBeEqualTo(minimumBid);
				saleTract.Status.ShouldBeEqualTo(tractSaleStatus);
				saleTract.PurchasePrice.ShouldBeEqualTo(0);
				saleTract.PurchaserName.ShouldBeNull();
				saleTract.Trustee.ShouldBeEqualTo(trusteeName);
			}

			[Test][Retry(2)]
			public void Can_save_fully_populated_Sale_Tract_with_SalePending_status()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				const int minimumBid = 50;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.Set(x => x.MinimumBid = minimumBid)
					.Update();

				var saleTract = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>().Single();
				saleTract.MinimumBid.ShouldBeEqualTo(minimumBid);
				saleTract.Status.ShouldBeEqualTo(TractSaleStatus.SalePending);
			}

			[Test][Retry(2)]
			public void Can_save_fully_populated_Sale_Tract_with_Sold_status()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				const int minimumBid = 50;
				var tractSaleStatus = TractSaleStatus.Sold;
				const int purchasePrice = 50;
				const string purchaserName = "PurchaserName";
				const string careOf = "c/o";
				const string street = "123 street";
				const string city = "Austin";
				var state = SystemDefaults.DefaultStateCode;
				const string zipCode = "78665";
				const string zipPlus = "1234";
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.Set(x => x.MinimumBid = minimumBid)
					.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(tractSaleStatus))
					.Set(x => x.PurchasePrice = purchasePrice)
					.Set(x => x.PurchaserName = purchaserName)
					.Set(x => x.PurchaserAddress.CareOf = careOf)
					.Set(x => x.PurchaserAddress.Street = street)
					.Set(x => x.PurchaserAddress.City = city)
					.Set(x => x.PurchaserAddress.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.GetFor(state)))
					.Set(x => x.PurchaserAddress.ZipCode = zipCode)
					.Set(x => x.PurchaserAddress.ZipPlus = zipPlus)
					.Update();

				var saleTract = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>().Single();
				saleTract.MinimumBid.ShouldBeEqualTo(minimumBid);
				saleTract.Status.ShouldBeEqualTo(tractSaleStatus);
				saleTract.PurchasePrice.ShouldBeEqualTo(purchasePrice);
				saleTract.PurchaserName.ShouldBeEqualTo(purchaserName);
                Debug.Assert(saleTract.PurchaserAddress != null, "saleTract.PurchaserAddress != null");
                saleTract.PurchaserAddress.CareOf.ShouldBeEqualTo(careOf);
				saleTract.PurchaserAddress.Street.ShouldBeEqualTo(street);
				saleTract.PurchaserAddress.City.ShouldBeEqualTo(city);
                Debug.Assert(saleTract.PurchaserAddress.State != null, "saleTract.PurchaserAddress.State != null");
                saleTract.PurchaserAddress.State.StateCode.ShouldBeEqualTo(state);
				saleTract.PurchaserAddress.ZipCode.ShouldBeEqualTo(zipCode);
				saleTract.PurchaserAddress.ZipPlus.ShouldBeEqualTo(zipPlus);
				saleTract.Trustee.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Can_save_fully_populated_Sale_Tract_with_Withdrawn_status()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var tractSaleStatus = TractSaleStatus.Withdrawn;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(tractSaleStatus))
					.Update();

				var saleTract = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>().Single();
				saleTract.Status.ShouldBeEqualTo(tractSaleStatus);
			}

			[Test][Retry(2)]
			public void CannotAddTractToNewSaleIfItIsAlreadyInASaleWithSalePendingStatus()
			{
                CreateSaleWorkingSetAngular.Request addWorkingSetModel = null;
				WorkingSetListItemModel workingSetModel1 = null;
				WorkingSetListItemModel workingSetModel2 = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
				                          .NewSaleWorkingSet()
				                          .GetModel(x => workingSetModel2 = x)
				                          .NewSaleWorkingSet(new DateTime(2011, 11, 16), TestObjects.AnyCounty)
										  .GetAddWorkingSetModel(x => addWorkingSetModel = x)
										  .GetModel(x => workingSetModel1 = x)
				                          .NewSuit()
										  .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
										  .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
										  .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                          .Set(x => x.CauseNumber = "C1234")
				                          .Save()
                                          .ReturnToCase()
                                          .NewTract()
				                          .Save()
				                          .GetModel(x => tractModel = x)
				                          .ReturnToCase();

				caseWrapper
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel1.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel1)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale();

				var secondSale = caseWrapper
					.SwitchWorkingSet(workingSetModel2)
					.SetWorkingSetToAddCaseTo(workingSetModel2.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel2)
					.GoToAddTracts()
					.SelectTract(tractModel.Id);

				try
				{
					secondSale.AddTractsToSale();
					Assert.Fail("Should have thrown exception");
				}
				catch (Exception e)
				{
                    var saleDate = addWorkingSetModel.SaleDate.GetDate();
					var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().First(x => x.SaleDate == saleDate);
					e.Message.ShouldContain($"Cannot add {tractModel.AccountNumber} to Sale as it already in {sale.SearchName}");
				}
			}

			[Test][Retry(2)]
			public void CannotAddTractToNewSaleIfItIsAlreadyInASaleWithSoldStatus()
			{
				WorkingSetListItemModel workingSetModel1 = null;
				WorkingSetListItemModel workingSetModel2 = null;
                CreateSaleWorkingSetAngular.Request addWorkingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
				                          .NewSaleWorkingSet()
				                          .GetModel(x => workingSetModel2 = x)
				                          .NewSaleWorkingSet(new DateTime(2011, 11, 16), TestObjects.AnyCounty)
				                          .GetModel(x => workingSetModel1 = x)
										  .GetAddWorkingSetModel(x => addWorkingSetModel = x)
										  .NewSuit()
										  .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
										  .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
										  .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                          .Set(x => x.CauseNumber = "C1234")
				                          .Save()
                                          .ReturnToCase()
                                          .NewTract()
				                          .Save()
				                          .GetModel(x => tractModel = x)
				                          .ReturnToCase();

				caseWrapper
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel1.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel1)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoEditTract(tractModel.Id)
					.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.Sold))
					.Update()
					.ReturnToSale();

				var secondSale = caseWrapper
					.SwitchWorkingSet(workingSetModel2)
					.SetWorkingSetToAddCaseTo(workingSetModel2.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel2)
					.GoToAddTracts()
					.SelectTract(tractModel.Id);

				try
				{
					secondSale.AddTractsToSale();
					Assert.Fail("Should have thrown exception");
				}
				catch (Exception e)
				{
                    var saleDate = addWorkingSetModel.SaleDate.GetDate();
					var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().First(x => x.SaleDate == saleDate);
					e.Message.ShouldContain($"Cannot add {tractModel.AccountNumber} to Sale as it already in {sale.SearchName}");
				}
			}

			[Test][Retry(2)]
			public void ReactivateAWithdrawnTract()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSaleWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
								   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
                                   .ReturnToCase()
                                   .NewTract()
				                   .Save()
				                   .GetModel(x => tractModel = x)
				                   .ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GoToRemoveTracts()
					.SelectTract(tractModel.Id)
					.RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn)
					.GoToReactivateTracts()
					.SelectTract(tractModel.Id)
					.ReactivateTracts();

				var saleTract = Wrappers.Subcutaneous.Repository.GetAll<SaleTract>();
				saleTract.First().Status.ShouldBeEqualTo(TractSaleStatus.SalePending);
			}
		}
	}
}