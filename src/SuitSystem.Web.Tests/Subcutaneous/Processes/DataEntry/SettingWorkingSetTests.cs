using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Threading;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

using WorkingSet = SuitSystem.Core.Domain.WorkingSet;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class SettingWorkingSetTests
	{
		[TestFixture]
		public class AddCaseToActiveWorkingSet : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Should_add_a_case_to_setting_working_set_if_the_suit_is_filed_and_judgment_is_not_taken()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				Wrappers.Subcutaneous
				        .NewSettingWorkingSet()
						.GetModel(x => workingSetModel = x)
				        .NewSuit()
						.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				        .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				        .Set(x => x.CauseNumber = "C1234")
						.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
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

                var setting = IoCUtility.GetInstance<IMediator>().GetSetting(workingSetContainer.Id);
                var settingEvent = setting.SettingHistory.Last();
                settingEvent.Event.ShouldBeEqualTo(SettingEventType.CaseAdded);

                var caseEvent = @case.CaseHistory.Last();
                caseEvent.Event.ShouldBeEqualTo(SuitCaseEventType.AddedToSetting);
			}

			[Test][Retry(2)]
			public void Should_not_add_a_case_to_setting_working_set_if_the_case_is_active_in_another_working_set()
			{
				WorkingSetListItemModel workingSetModel = null;
				WorkingSetListItemModel workingSetModel2 = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;
				const string workingSetName = "new WorkingSet";
                var caseWrapper = Wrappers.Subcutaneous
				                          .NewSettingWorkingSet()
										  .GetModel(x => workingSetModel = x)
				                          .NewSuit()
									      .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                          .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                          .Set(x => x.CauseNumber = "C1234")
										  .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                          .Save()
                                          .ReturnToCase()
                                          .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                          .AddToWorkingSet()
				                          .NewSettingWorkingSet(workingSetName)
										  .GetWorkingSetListItemModel(x => workingSetModel2 = x);

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>();
				workingSets.Count.ShouldBeEqualTo(2);
				var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
				var caseNumber = @case.GetCaseNumber();

				caseWrapper.SetWorkingSetToAddCaseTo(workingSetModel2.Id)
                    .AddToWorkingSet($"Case {caseNumber} cannot be added to the active working set - Case {caseNumber} is already present in {county.Name} 10/26/2011 Setting. You have to withdraw from {county.Name} 10/26/2011 before you add to {workingSetName} working set", false);
			}

			[Test][Retry(2)]
			public void Should_not_add_a_case_to_setting_working_set_if_the_judgment_is_taken()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;
				var caseWrapper = Wrappers.Subcutaneous
				                          .NewSettingWorkingSet()
				                          .GetModel(x => workingSetModel = x)
				                          .NewSuit()
										  .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                          .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                          .Set(x => x.CauseNumber = "C1234")
										  .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                          .Set(x => x.JudgmentDate = new DateTime(2012, 8, 12))
				                          .Save();

                var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                var caseNumber = @case.GetCaseNumber();

                caseWrapper
                    .ReturnToCase().SetWorkingSetToAddCaseTo(workingSetModel.Id)
                    .AddToWorkingSet($"Case {caseNumber} cannot be added to the active working set - " +string.Format(AddSuitCaseToSetting.CaseCannotBeAddedWithJudgmentDateToSettingErrorMessage, workingSetModel.Name), false);
			}

			[Test][Retry(2)]
			public void Should_not_add_a_case_to_setting_working_set_if_the_suit_is_not_filed()
			{
				WorkingSetListItemModel workingSetModel = null;
				var caseWrapper = Wrappers.Subcutaneous
				                          .NewSettingWorkingSet()
				                          .GetModel(x => workingSetModel = x)
				                          .NewSuit()
				                          .Save()
                                          .ReturnToCase()
                                          .SetWorkingSetToAddCaseTo(workingSetModel.Id);
                
                var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                var caseNumber = @case.GetCaseNumber();

                caseWrapper.AddToWorkingSet($"Case {caseNumber} cannot be added to the active working set - " +string.Format(AddSuitCaseToSetting.CaseCannotBeAddedWithoutFileDateToWorkingSetErrorMessage, workingSetModel.Name), false);
			}
		}

		[TestFixture]
		public class AddToMyWorkingSets : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Add_new_setting_working_set_to_my_list__Should_create_new_judgment_and_add_to_my_lists()
			{
				Wrappers.Subcutaneous
				        .NewSettingWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				workingSets.First().IsCurrent.ShouldBeTrue();
				var settings = IoCUtility.GetInstance<IMediator>().GetAllSettings().ToList();
				settings.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Add_setting_working_set_to_my_list_that_already_exists_in_my_list__Should_not_create_new_judgment_and_not_add_to_my_lists()
			{
                var county = TestObjects.AnyCounty;
                var saleWrapper = Wrappers.Subcutaneous.NewSettingWorkingSet(new DateTime(2011, 10, 26), county, "Bob");

				try
				{
					saleWrapper.NewSettingWorkingSet(SettingType.Mvba, new DateTime(2011, 10, 26), county, SettingLocationType.IndividualCourt, name:"John");
					Assert.Fail("should not be able to create a new judgment");
				}
				catch (Exception e)
				{
					e.Message.ShouldContain("Judgment is already in your working sets as 'Bob'");
				}

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(1);
				workingSets.First().IsCurrent.ShouldBeTrue();

				var settings = IoCUtility.GetInstance<IMediator>().GetAllSettings().ToList();
				settings.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Add_setting_working_set_to_my_list_that_is_not_in_my_list_but_exists_in_the_system__Should_not_create_new_judgment_and_should_add_to_my_lists()
			{
				Wrappers.Subcutaneous.NewSettingWorkingSet();
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("test\\" + TestObjects.NewUser().LoginName), null); // change current user
                Wrappers.Subcutaneous.NewSettingWorkingSet();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(2);
				workingSets.Last().IsCurrent.ShouldBeTrue();

				var settings = IoCUtility.GetInstance<IMediator>().GetAllSettings().ToList();
				settings.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class ChangeJudgmentTypeTests : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_change_judgment_type()
			{
				WorkingSetListItemModel workingSetModel = null;
                CreateSettingWorkingSetAngular.Request settingModel = null;
				SuitCaseEditModel caseModel = null;
				const decimal courtCosts = 10.0m;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .GetAddWorkingSetModel(x => settingModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
				                   .Save()
				                   .GetModel(x => caseModel = x)
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                   .AddToWorkingSet();

				var setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
				setting.Cases.First().Case.CaseFees.Count.ShouldBeEqualTo(0);
				setting.Cases.First().Case.JudgmentType.ShouldNotBeEqualTo(JudgmentType.CourtCostsJudgment);

				suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.UpdateCase(caseModel, JudgmentType.CourtCostsJudgment, courtCosts)
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.WorkingSet.WorkingSetName = settingModel.Name)
					.Set(x => x.SettingType.SelectedValue = GetSettingTypesDropDownList.GetItem(SettingType.Intervention))
					.Set(x => x.SettingLocationType.SelectedValue = GetSettingLocationTypesDropDownList.GetItem(SettingLocationType.IndividualCourt))
					.Set(x =>
                    {
                        var settingDate = settingModel.SettingDate.GetDate();
                        x.SettingDate = settingDate;
                    })
					.Update();

				setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);

				setting.Cases.First().Case.JudgmentType.ShouldBeEqualTo(JudgmentType.CourtCostsJudgment);
				var caseFees = setting.Cases.First().Case.CaseFees;
				caseFees.Count.ShouldBeEqualTo(1);
				caseFees.First().Amount.ShouldBeEqualTo(courtCosts);
			}
		}

		[TestFixture]
		public class OrderSettingCases : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_order_setting_cases()
			{
				WorkingSetListItemModel workingSetModel = null;
				DisplayOrderModel displayOrderModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var settingWrapper = Wrappers.Subcutaneous
				                             .NewSettingWorkingSet()
				                             .GetModel(x => workingSetModel = x)
				                             .NewSuit()
											 .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                             .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                             .Set(x => x.CauseNumber = "C1234")
											 .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                             .Save()
                                             .ReturnToCase()
                                             .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                             .AddToWorkingSet()
				                             .GotoCaseList()
				                             .NewSuit()
											 .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                             .Set(x => x.FileDate = new DateTime(2012, 12, 8))
				                             .Set(x => x.CauseNumber = "C3245")
											 .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                             .Save()
                                             .ReturnToCase()
                                             .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                             .AddToWorkingSet();

				settingWrapper
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.NormalizeWorkingSetCaseDisplayOrderNumbers(workingSetModel.Id)
					.GetDisplayOrderModel(x => displayOrderModel = x);

				var settingCases = Wrappers.Subcutaneous.Repository.GetAll<SettingCase>().OrderBy(x => x.DisplayOrderNumber).ToList();
				settingCases.Count.ShouldBeEqualTo(2);
				settingCases.First().Id.ShouldBeEqualTo(displayOrderModel.SortOrder.First());
				settingCases.Last().Id.ShouldBeEqualTo(displayOrderModel.SortOrder.Last());
			}
		}

		[TestFixture]
		public class PostJudgmentTests : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_post_judgments()
			{
				WorkingSetListItemModel workingSetModel = null;
				var judgmentDate = new DateTime(2012, 10, 4);
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Save()
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                   .AddToWorkingSet();

				var setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
				setting.Cases.First().Case.JudgmentDate.ShouldBeNull();

				var settingCase = setting.Cases.First();

				suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.GoToPostJudgments()
					.SelectCase(settingCase.Id)
					.Set(x => x.SettingDate = judgmentDate)
					.PostJudgments()
					.ReturnToJudgment();

				setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);

				setting.Cases.First().Case.JudgmentDate.ShouldBeEqualTo(judgmentDate);
			    var settingEvent = setting.SettingHistory.Last();
			    settingEvent.Event.ShouldBeEqualTo(SettingEventType.JudgmentPosted);

			    var @case = settingCase.Case;
			    var caseEvent = @case.CaseHistory.Last();
                caseEvent.Event.ShouldBeEqualTo(SuitCaseEventType.JudgmentTaken);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.JudgmentTaken.GetCaseEventDescription(DocumentType.None, null, @case.SuitType, @case.JudgmentType)} on {caseEvent.EventDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})",
                    EventDate = caseEvent.EventDate,
                    CreateDate = caseEvent.CreateDate,
                    AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
                    CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
			}
		}

		[TestFixture]
		public class ReverseJudgmentTests : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_reverse_posted_judgments()
			{
				WorkingSetListItemModel workingSetModel = null;
				var judgmentDate = new DateTime(2012, 10, 4);
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Save()
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                   .AddToWorkingSet();

				var setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
				setting.Cases.First().Case.JudgmentDate.ShouldBeNull();

				var settingCase = setting.Cases.First();

				suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.GoToPostJudgments()
					.SelectCase(settingCase.Id)
					.Set(x => x.SettingDate = judgmentDate)
					.PostJudgments()
					.ReturnToJudgment()
                    .GoToReverseJudgments()
                    .SelectCase(settingCase.Id)
                    .ReverseJudgments()
                    .ReturnToJudgment();

				setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);

				setting.Cases.First().Case.JudgmentDate.ShouldBeNull();
			    var settingEvent = setting.SettingHistory.Last();
			    settingEvent.Event.ShouldBeEqualTo(SettingEventType.JudgmentReversed);

			    var @case = settingCase.Case;
			    var caseEvent = @case.CaseHistory.Last();
                caseEvent.Event.ShouldBeEqualTo(SuitCaseEventType.JudgmentRemoved);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{JudgmentType.CourtCostsJudgment.Description} ({judgmentDate.DisplayAs_9_23_1976()}) removed from Case {@case.GetCaseNumber()}",
                    EventDate = caseEvent.EventDate,
                    CreateDate = caseEvent.CreateDate,
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = y.GetLastActionCauseNumber(),
                    JudgmentDate = y.GetLastActionJudgmentDate(),
                    JudgmentFromYear = y.JudgmentFromYear(),
                    JudgmentToYear = y.JudgmentToYear()
                });
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
			}
		}

		[TestFixture]
		public class ReactivateWithdrawnCaseInSettingTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
		{
			[Test][Retry(2)]
			public void Should_not_reinstate_withdrawn_case_in_setting_if_it_is_active_in_another_setting()
			{
				WorkingSetListItemModel workingSetModel1 = null;
				WorkingSetListItemModel workingSetModel2 = null;
				CreateSettingWorkingSetAngular.Request addWorkingSetModel = null;
				SuitCaseEditModel caseModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet("new WorkingSet")
				                   .GetModel(x => workingSetModel2 = x)
								   .GetAddWorkingSetModel(x => addWorkingSetModel = x)
								   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel1 = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Save()
				                   .GetModel(x => caseModel = x)
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel1.Id)
				                   .AddToWorkingSet();

				var settingWorkingSetEditWrapper = suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel1)
					.SelectCase(caseModel)
					.GoToRemoveCases()
					.Set(x => x.ReasonToRemoveCaseFromSetting = ReasonToRemoveCaseFromSetting.Withdrawn.Key)
					.RemoveCaseFromSettingWorkingSet(caseModel);

				suit
					.SwitchWorkingSet(workingSetModel2)
					.SetWorkingSetToAddCaseTo(workingSetModel2.Id)
					.AddToWorkingSet();

				var filingCounty = GetCountiesDropDownList.TryGetSelectedCounty(addWorkingSetModel.SelectedCounty);
				var @case = Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
				var caseNumber = @case.GetCaseNumber();

				settingWorkingSetEditWrapper
					.GoToReinstateCases()
					.ReinstateCase(caseModel, $"Cannot reinstate Case {caseNumber} as it is active in {filingCounty?.Name} {addWorkingSetModel.SettingDate.GetDate().DisplayAs_09_23_1976()} setting", false, 422);
			}

			[Test][Retry(2)]
			public void Should_reinstate_withdrawn_case_in_setting()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseEditModel caseModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Save()
				                   .GetModel(x => caseModel = x)
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                   .AddToWorkingSet();

				var setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
			    var settingCase = setting.Cases.First();
			    settingCase.Withdrawn.ShouldBeFalse();

				suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.SelectCase(caseModel)
					.GoToRemoveCases()
                    .SelectCase(settingCase.Id)
					.Set(x => x.ReasonToRemoveCaseFromSetting = ReasonToRemoveCaseFromSetting.Withdrawn.Key)
					.RemoveCaseFromSettingWorkingSet(caseModel)
					.GoToReinstateCases()
                    .SelectCase(settingCase.Id)
					.ReinstateCase(caseModel);

				setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
				setting.Cases.First().Withdrawn.ShouldBeFalse();

                var settingEvent = setting.SettingHistory.Last();
                settingEvent.Event.ShouldBeEqualTo(SettingEventType.CaseReinstated);

                var caseEvent = settingCase.Case.CaseHistory.Last();
                caseEvent.Event.ShouldBeEqualTo(SuitCaseEventType.ReinstatedInSetting);
			}
		}

		[TestFixture]
		public class RemoveCaseFromSettingTests : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_remove_case_from_setting()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseEditModel caseModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Save()
				                   .GetModel(x => caseModel = x)
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                   .AddToWorkingSet();

				var setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
			    var settingCase = setting.Cases.First();
				suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.SelectCase(caseModel)
					.GoToRemoveCases()
                    .SelectCase(settingCase.Id)
					.Set(x => x.ReasonToRemoveCaseFromSetting = ReasonToRemoveCaseFromSetting.Delete.Key)
					.RemoveCaseFromSettingWorkingSet(caseModel);

				setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(0);

                var settingEvent = setting.SettingHistory.Last();
                settingEvent.Event.ShouldBeEqualTo(SettingEventType.CaseRemoved);

                var caseEvent = settingCase.Case.CaseHistory.Last();
                caseEvent.Event.ShouldBeEqualTo(SuitCaseEventType.RemovedFromSetting);
			}
		}

		[TestFixture]
		public class RemoveSettingFromMyWorkingSet : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_remove_setting_from_my_working_set_lists()
			{
				WorkingSetListItemModel workingSetModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				Wrappers.Subcutaneous
				        .NewSettingWorkingSet()
				        .GetModel(x => workingSetModel = x)
				        .NewSuit()
						.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				        .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				        .Set(x => x.CauseNumber = "C1234")
						.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				        .Save()
                        .ReturnToCase()
                        .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				        .AddToWorkingSet()
				        .GotoMyWorkingSets()
				        .EditWorkingSet_ExpectSetting(workingSetModel)
				        .RemoveFromMyWorkingSets();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);

				var settings = IoCUtility.GetInstance<IMediator>().GetAllSettings().ToList();
				settings.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class WithdrawCaseFromSettingTests : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_withdraw_case_from_judgment()
			{
				WorkingSetListItemModel workingSetModel = null;
				SuitCaseEditModel caseModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var suit = Wrappers.Subcutaneous
				                   .NewSettingWorkingSet()
				                   .GetModel(x => workingSetModel = x)
				                   .NewSuit()
								   .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				                   .Set(x => x.FileDate = new DateTime(2011, 11, 8))
				                   .Set(x => x.CauseNumber = "C1234")
								   .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				                   .Save()
				                   .GetModel(x => caseModel = x)
                                   .ReturnToCase()
                                   .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				                   .AddToWorkingSet();

				var setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
			    var settingCase = setting.Cases.First();
			    settingCase.Withdrawn.ShouldBeFalse();
				suit
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSetting(workingSetModel)
					.GoToRemoveCases()
                    .SelectCase(settingCase.Id)
					.Set(x => x.ReasonToRemoveCaseFromSetting = ReasonToRemoveCaseFromSetting.Withdrawn.Key)
					.RemoveCaseFromSettingWorkingSet(caseModel);

				setting = IoCUtility.GetInstance<IMediator>().GetAllSettings().Single();
				setting.Cases.Count.ShouldBeEqualTo(1);
				setting.Cases.First().Withdrawn.ShouldBeTrue();

                var settingEvent = setting.SettingHistory.Last();
                settingEvent.Event.ShouldBeEqualTo(SettingEventType.CaseWithdrawn);

                var caseEvent = settingCase.Case.CaseHistory.Last();
                caseEvent.Event.ShouldBeEqualTo(SuitCaseEventType.WithdrawnFromSetting);
			}
		}
	}
}