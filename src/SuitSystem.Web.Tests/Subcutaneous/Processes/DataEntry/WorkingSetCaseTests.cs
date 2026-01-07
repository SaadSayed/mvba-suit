using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class WorkingSetCaseTests
	{
		[TestFixture]
		public class AddCaseToActiveWorkingSet : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Should_add_a_case_to_working_set()
			{
				WorkingSetListItemModel workingSetModel = null;
				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Save()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet();

				var workingSet = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().Single();
				var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var orderedCases = workingSetContainer.GetOrderedCases().ToList();
				orderedCases.Count.ShouldBeEqualTo(1);
				orderedCases.First().Id.ShouldBeEqualTo(@case.Id);
			}

			[Test][Retry(2)]
			public void Should_add_case_to_sale_working_set_only_if_the_judgment_has_been_taken()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;
				var caseWrapper = Wrappers.Subcutaneous
					.NewSaleWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
					.Set(x => x.CauseNumber = "C1234")
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.ReturnToCase();

                var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                var caseNumber = @case.GetCaseNumber();

                caseWrapper.SetWorkingSetToAddCaseTo(workingSetModel.Id)
                    .AddToWorkingSet($"Case {caseNumber} cannot be added to the active working set - " + string.Format(AddSuitCaseToSale.CaseCannotBeAddedWithoutJudgmentDateToSaleErrorMessage, workingSetModel.Name), false);
			}

			[Test][Retry(2)]
			public void Should_add_case_to_sale_working_set_only_if_the_suit_has_been_filed()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSaleWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.ReturnToCase();

                var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                var caseNumber = @case.GetCaseNumber();

                caseWrapper.SetWorkingSetToAddCaseTo(workingSetModel.Id)
                    .AddToWorkingSet($"Case {caseNumber} cannot be added to the active working set - " +string.Format(AddSuitCaseToSetting.CaseCannotBeAddedWithoutFileDateToWorkingSetErrorMessage, workingSetModel.Name), false);
			}

			[Test][Retry(2)]
			public void Should_add_multiple_cases_to_working_set()
			{
				SuitCaseEditModel firstCaseModel = null;
				SuitCaseEditModel secondCaseModel = null;
				WorkingSetListItemModel workingSetModel = null;

				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Save()
					.GetModel(m => firstCaseModel = m)
                    .ReturnToCase()
                    .GotoCaseList()
					.NewSuit()
					.Save()
					.GetModel(m => secondCaseModel = m)
                    .ReturnToCase()
                    .GotoCaseList()
					.AddCase(firstCaseModel.Id)
					.AddCase(secondCaseModel.Id)
					.SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddMultipleCasesToActiveWorkingSet();

				var workingSet = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().Single();
				var cases = Wrappers.Subcutaneous.Repository.GetAll<Case>().OrderBy(x => x.Id).ToList();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var workingSetCases = workingSetContainer
					.GetOrderedCases()
					.OrderBy(x => x.Id)
					.ToList();
				workingSetCases.Count.ShouldBeEqualTo(2);
				workingSetCases.First().Id.ShouldBeEqualTo(cases.First().Id);
				workingSetCases.Last().Id.ShouldBeEqualTo(cases.Last().Id);
			}

			[Test][Retry(2)]
			public void Should_show_an_error_message_when_you_click_add_to_active_working_set_and_no_working_set_exist()
			{
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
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

				caseWrapper.AddToWorkingSet("Unable to find Working Set with id '0'.", false, 404);
			}
		}

		[TestFixture]
		public class RemoveCaseFromAnyGivenWorkingSet : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Given_a_case_that_has_tracts_that_are_part_of_a_Sale__Should_not_remove_the_case_from_the_working_set()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				const string causeNumber = "C1234";
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSaleWorkingSet()
					.GetModel(x => workingSetModel = x)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
					.Set(x => x.CauseNumber = causeNumber)
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.GetModel(x => tractModel = x)
					.ReturnToCase();

                SuitCaseEditModel caseModel = null;
                caseWrapper
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .SetDetails(x=> caseModel = x)
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(workingSetModel.Id)
					.AddToWorkingSet();

				caseWrapper
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(workingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale();

    			caseWrapper.RemoveFromWorkingSet(workingSetModel.Id, string.Format(WorkingSetType.CaseCannotBeRemovedFromTheSaleErrorMessage, causeNumber), false, 422);

				var workingSet = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().Single();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var orderedCases = workingSetContainer.GetOrderedCases().ToList();
				orderedCases.Any(x => x.Id == caseModel.Id.ToInt32()).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_case_that_is_in_two_Sales_where_it_has_tracts_that_are_part_of_the_first_Sale_but_none_in_the_Active_Sale_working_set__Should_remove_the_case_from_the_Active_working_set()
			{
				WorkingSetListItemModel saleWorkingSet = null;
				WorkingSetListItemModel normalWorkingSet = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
					.NewSaleWorkingSet(new DateTime(2011, 11, 7), TestObjects.AnyCounty)
					.GetModel(x => saleWorkingSet = x)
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
                    .SetWorkingSetToAddCaseTo(saleWorkingSet.Id)
					.AddToWorkingSet()
					.NewSaleWorkingSet()
					.GetWorkingSetListItemModel(x => normalWorkingSet = x)
					.SetWorkingSetToAddCaseTo(normalWorkingSet.Id)
					.AddToWorkingSet();

				caseWrapper
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(saleWorkingSet)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale();

				caseWrapper.RemoveFromWorkingSet(normalWorkingSet.Id);

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(2);

				var activeWorkingSet = workingSets.First(x => x.IsCurrent);
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = activeWorkingSet.WorkingSetType.GetWorkingSetContainer(mediator, activeWorkingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var orderedCases = workingSetContainer.GetOrderedCases().ToList();
				orderedCases.Count.ShouldBeEqualTo(0);

				var nonActiveSale = workingSets.First(x => !x.IsCurrent);
				var setContainer = nonActiveSale.WorkingSetType.GetWorkingSetContainer(mediator, nonActiveSale.ReferenceId);
                Debug.Assert(setContainer != null, nameof(setContainer) + " != null");
                orderedCases = setContainer.GetOrderedCases().ToList();
				orderedCases.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_a_case_that_is_on_normal_and_sale__Should_be_able_to_remove_the_case_from_the_normal_working_set()
			{
				WorkingSetListItemModel normalWorkingSetModel = null;
				WorkingSetListItemModel saleWorkingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => normalWorkingSetModel = x)
					.NewSaleWorkingSet()
					.GetModel(x => saleWorkingSetModel = x)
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

                SuitCaseEditModel caseModel = null;
                caseWrapper
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .GetModel(x=> caseModel = x)
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(saleWorkingSetModel.Id)
					.AddToWorkingSet()
					.SwitchWorkingSet(normalWorkingSetModel)
					.SetWorkingSetToAddCaseTo(normalWorkingSetModel.Id)
					.AddToWorkingSet();

				caseWrapper
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(saleWorkingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale();

				caseWrapper.RemoveFromWorkingSet(normalWorkingSetModel.Id);

				var workingSet = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().Single(x => x.WorkingSetType == WorkingSetType.Normal);
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var orderedCases = workingSetContainer.GetOrderedCases().ToList();
				orderedCases.Any(x => x.Id == caseModel.Id.ToInt32()).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_new_case_in_normal_working_set__Should_remove_the_case_from_working_set()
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
					.RemoveFromWorkingSet(workingSetModel.Id);

				var workingSet = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().Single();
				Wrappers.Subcutaneous.Repository.GetAll<Case>().Count.ShouldBeEqualTo(1);
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var orderedCases = workingSetContainer.GetOrderedCases().ToList();
				orderedCases.Count.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_multiple_new_cases_in_normal_working_set__Should_remove_them_from_working_set()
			{
				SuitCaseEditModel firstCaseModel = null;
				SuitCaseEditModel secondCaseModel = null;
				WorkingSetListItemModel activeWorkingSet = null;
				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(m => activeWorkingSet = m)
					.NewSuit()
					.Save()
					.GetModel(m => firstCaseModel = m)
                    .ReturnToCase()
                    .GotoCaseList()
					.NewSuit()
					.Save()
					.GetModel(m => secondCaseModel = m)
                    .ReturnToCase()
                    .GotoCaseList()
					.AddCase(firstCaseModel.Id)
					.AddCase(secondCaseModel.Id)
					.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
					.AddMultipleCasesToActiveWorkingSet()
					.GotoMyWorkingSets()
					.GoToCaseList(activeWorkingSet)
					.Select(firstCaseModel.Id)
					.Select(secondCaseModel.Id)
					.RemoveFromWorkingSet();

				var workingSet = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().Single();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var workingSetContainer = workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
                Debug.Assert(workingSetContainer != null, nameof(workingSetContainer) + " != null");
                var orderedCases = workingSetContainer.GetOrderedCases().ToList();
				orderedCases.Any().ShouldBeFalse();
				Wrappers.Subcutaneous.Repository.GetAll<CaseSetCase>().Count.ShouldBeEqualTo(0);
			}
		}
	}
}