using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class NormalWorkingSetTests
	{
		[TestFixture]
		public class AddCaseToNormalWorkingSetTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Attempt_to_Add_Case_twice_should_result_in_only_one_entry_in_the_normal_working_set()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
					.NewNormalWorkingSet()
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
					.ReturnToCase();

				suit
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.AddToWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				var caseSet = Wrappers.Subcutaneous.Repository.GetAll<CaseSet>().Single();
				caseSet.Cases.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class AddToMyWorkingSets : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Add_new_normal_working_set_to_my_list__Should_create_new_caseset_and_add_to_my_lists()
			{
				Wrappers.Subcutaneous
					.NewNormalWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				workingSets.First().IsCurrent.ShouldBeTrue();

				var caseSets = Wrappers.Subcutaneous.Repository.GetAll<CaseSet>().ToList();
				caseSets.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class DeleteAnyGivenWorkingSet : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_normal_working_set_with_cases__should_be_able_to_delete_it()
			{
				WorkingSetListItemModel workingSetModel = null;

				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.GoToCaseList(workingSetModel)
					.Delete();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_a_normal_working_set_with_no_cases__should_be_able_to_delete_it()
			{
				WorkingSetListItemModel workingSetModel = null;
				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => workingSetModel = x)
                    .GoToCaseList(workingSetModel)
					.Delete();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class OrderCaseSetCases : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_order_case_set_cases()
			{
				WorkingSetListItemModel workingSetModel = null;
				DisplayOrderModel displayOrderModel = null;

				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseSetWrapper = Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
					.Set(x => x.CauseNumber = "C1234")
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
					.Save()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet();

				caseSetWrapper
					.GotoMyWorkingSets()
					.GoToCaseList(workingSetModel)
					.NormalizeWorkingSetCaseDisplayOrderNumbers(workingSetModel.Id)
					.GetDisplayOrderModel(x => displayOrderModel = x);

				var caseSetCases = Wrappers.Subcutaneous.Repository.GetAll<CaseSetCase>().OrderBy(x => x.DisplayOrderNumber).ToList();
				caseSetCases.Count.ShouldBeEqualTo(2);
				var workingSetCaseIds = displayOrderModel.SortOrder.OrderByDescending(x => x).ToList();
				caseSetCases.First().Case.Id.ShouldBeEqualTo(workingSetCaseIds.First());
				caseSetCases.Last().Case.Id.ShouldBeEqualTo(workingSetCaseIds.Last());
			}
		}

		[TestFixture]
		public class Generate_documents_without_filing_county_int_at_least_one_case_in_the_working_set : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_a_working_set_with_at_least_one_case_without_filing_county()
			{
				WorkingSetListItemModel activeWorkingSet = null;

				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(m => activeWorkingSet = m)
					.NewSuit()
                    .Set(x=>x.County.SelectedValue = null)
					.Save()
                    .ReturnToCase()
                    .NewPlaintiffWithoutCounty()
					.Save()
					.ReturnToCase()
					.NewTract()
					.Save()
					.NewPropertyAccount()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.GoToCaseList(activeWorkingSet)
					.SelectAll()
					.GotoGenerateDocuments("One or more cases in the working set don't have filing county. Update filing counties before you continue.", false, 422);
			}
		}
	}
}