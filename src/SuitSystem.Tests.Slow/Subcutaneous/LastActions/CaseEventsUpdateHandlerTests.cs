using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.LastActions
{
	[UsedImplicitly]
    public class CaseEventsUpdateHandlerTests
    {
        [TestFixture]
        public class When_a_case_is_created_with_no_property_accounts : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_case_created_event()
            {
                Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated
                );

                var historyItem = @case.CaseHistory.First();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseCreated);

                ITestFileSystemExtensions.VerifyLastActionMessages();
            }
        }

        [TestFixture]
        public class When_a_case_is_created_with_property_accounts : SubcutaneousIntegrationTestBase
        {
			protected override void After_Last_Test()
			{
				ClearRavenDb();
				base.After_Last_Test();
			}

            [Test][Retry(2)]
            [Ignore("crosstalk")]
            public void Should_create_case_created_event_and_generate_last_action_for_each_property_account()
            {
				var batchWrapper =TestObjects.NewBatch("W123487")
					.AddBatchEnterprisePropertyAccount("A1235674");
				batchWrapper
		            .GotoBatchDetails()
					.SelectBatchPropertyAccount("A1235674", batchWrapper)
					.CreateCase();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated
                );

                var historyItem = @case.CaseHistory.First();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseCreated);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.CaseCreated.Description} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_suit_is_filed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_suit_filed_event_and_generate_last_action_for_each_property_account()
            {
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.SuitFiled);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.SuitFiled.GetCaseEventDescription(DocumentType.None, null, @case.SuitType, @case.JudgmentType)} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_suit_is_filed_with_property_accounts_with_no_enterprise_id : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_suit_filed_event_and_not_generate_last_action_for_each_property_account()
            {
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.SuitFiled);

                ITestFileSystemExtensions.VerifyLastActionMessages(new List<LastAction>());
            }            
        }

        [TestFixture]
        public class When_a_suit_file_date_is_changed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_suit_filed_event_and_generate_last_action_for_each_property_account()
            {
                var oldFileDate = new DateTime(2011, 6, 29);
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = oldFileDate)
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.SuitFiled
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.SuitFiled);
                historyItem.Details.ShouldBeEqualTo($"Suit File Date Changed from {oldFileDate}");

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Suit File Date changed from {oldFileDate.DisplayAs_9_23_1976()} to {@case.FileDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_cause_number_is_changed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_cause_number_changed_event_and_generate_last_action_for_each_property_account()
            {
                var oldCauseNumber = Guid.NewGuid().ToString();
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.CauseNumber = oldCauseNumber)
                    .Set(x => x.FileDate = new DateTime(2011, 6, 29))
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.CauseNumberChanged
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CauseNumberChanged);
                historyItem.Details.ShouldBeEqualTo($"{SuitCaseEventType.CauseNumberChanged.Description} from {oldCauseNumber}");

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.CauseNumberChanged.Description} from {oldCauseNumber} to {@case.CauseNumber}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_suit_file_date_is_removed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_remove_suit_filed_event_and_generate_last_action_for_each_property_account()
            {
                var oldFileDate = new DateTime(2011, 6, 29);
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = oldFileDate)
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.FileDate = null)
                    .Set(x => x.CauseNumber = null)
                    .Set(x => x.CourtNumber.SelectedValue = new KeyValue())
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.CauseNumberRemoved,
                    SuitCaseEventType.SuitRemoved
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.SuitRemoved);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Suit File Date ({oldFileDate.DisplayAs_9_23_1976()}) removed",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_case_is_deleted : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_delete_the_case_and_generate_last_action_for_each_property_account()
            {
                var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Case deleted ({@case.GetCaseNumber()})",
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key,
					CauseNumber = null,
                    JudgmentDate = null,
                    JudgmentFromYear = null,
                    JudgmentToYear = null
                });

                caseWrapper.Delete();
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }            
        }

        [TestFixture]
        public class When_a_case_is_deactivated : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_add_a_case_dismissed_event_and_generate_last_action_for_each_property_account()
            {
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 29))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .ReturnToCase()
                    .GotoGenerateDocuments()
                    .SelectDismissalsAndReleases()
                    .Select(DocumentType.DismissalMotionAndOrderCostsPaid)
                    .GotoGenerationDetails()
                    .Generate();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.DocumentCreated,
                    SuitCaseEventType.CaseDismissed
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseDismissed);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.CaseDismissed.GetCaseEventDescription(DocumentType.DismissalMotionAndOrderCostsPaid, null, @case.SuitType, @case.JudgmentType)} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_case_is_reactivated : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_add_a_case_reactivated_event_and_generate_last_action_for_each_property_account()
            {
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 29))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .ReturnToCase()
                    .GotoGenerateDocuments()
                    .SelectDismissalsAndReleases()
                    .Select(DocumentType.DismissalMotionAndOrderCostsPaid)
                    .GotoGenerationDetails()
                    .Generate()
                    .ReturnToCase()
                    .Reactivate();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.DocumentCreated,
                    SuitCaseEventType.CaseDismissed,
                    SuitCaseEventType.CaseReactivated
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CaseReactivated);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.CaseReactivated.Description} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_judgment_is_taken : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_judgment_taken_event_and_generate_last_action_for_each_property_account()
            {
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
	                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.CourtCostsJudgmentTaken
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CourtCostsJudgmentTaken);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{SuitCaseEventType.CourtCostsJudgmentTaken.GetCaseEventDescription(DocumentType.None, null, @case.SuitType, @case.JudgmentType)} on {historyItem.EventDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_judgment_type_is_changed_after_the_judgment_is_taken : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_judgment_taken_event_and_generate_last_action_for_each_property_account()
            {
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 7, 26))
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentTaken,
                    SuitCaseEventType.CourtCostsJudgmentTaken
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.JudgmentTaken);
                historyItem.Details.ShouldBeEqualTo($"Judgment Type changed from {JudgmentType.CourtCostsJudgment.Description}");
                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Judgment Type changed from {JudgmentType.CourtCostsJudgment.Description} to {@case.JudgmentType.OrDefault().Description} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_judgment_date_is_changed_after_the_judgment_is_taken : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_judgment_taken_event_and_generate_last_action_for_each_property_account()
            {
                var oldJudgmentDate = new DateTime(2011, 7, 26);
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
                    .Set(x => x.JudgmentDate = oldJudgmentDate)
                    .Update()
                    .Set(x => x.JudgmentDate = new DateTime(2011, 7, 28))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.CourtCostsJudgmentTaken,
                    SuitCaseEventType.CourtCostsJudgmentTaken
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.CourtCostsJudgmentTaken);
                historyItem.Details.ShouldBeEqualTo($"Judgment Date changed from {oldJudgmentDate.DisplayAs_9_23_1976()}");

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Judgment Date changed from {oldJudgmentDate.DisplayAs_9_23_1976()} to {@case.JudgmentDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_judgment_type_and_date_is_changed_after_the_judgment_is_taken : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_judgment_taken_event_and_generate_last_action_for_each_property_account()
            {
                var oldJudgmentDate = new DateTime(2011, 7, 26);
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
                    .Set(x => x.JudgmentDate = oldJudgmentDate)
                    .Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
                    .Set(x => x.JudgmentDate = new DateTime(2011, 7, 28))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.CourtCostsJudgmentTaken,
                    SuitCaseEventType.JudgmentTaken
                );
                
                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.JudgmentTaken);
                historyItem.Details.ShouldBeEqualTo($"Judgment changed from {JudgmentType.CourtCostsJudgment.Description} ({oldJudgmentDate.DisplayAs_9_23_1976()})");
                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Judgment changed from {JudgmentType.CourtCostsJudgment.Description} - {oldJudgmentDate.DisplayAs_9_23_1976()} to {JudgmentType.Judgment.Description} - {@case.JudgmentDate.DisplayAs_9_23_1976()} ({@case.GetCaseNumber()})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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
        public class When_a_judgment_date_is_removed_after_the_judgment_is_taken : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_judgment_removed_event_and_generate_last_action_for_each_property_account()
            {
                var oldJudgmentDate = new DateTime(2011, 7, 26);

	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Save()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, 2010, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2010))
					.Update()
                    .ReturnToCase()
                    .Edit()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
                    .Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.CourtCostsJudgment))
                    .Set(x => x.JudgmentDate = oldJudgmentDate)
                    .Update()
                    .Set(x => x.JudgmentDate = null)
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.JudgmentRemoved,
                    SuitCaseEventType.CourtCostsJudgmentTaken
                );
                
                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.JudgmentRemoved);
                historyItem.Details.ShouldBeEqualTo($"{JudgmentType.CourtCostsJudgment.Description} ({oldJudgmentDate.DisplayAs_9_23_1976()}) removed");
                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{JudgmentType.CourtCostsJudgment.Description} ({oldJudgmentDate.DisplayAs_9_23_1976()}) removed from Case {@case.GetCaseNumber()}",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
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


    }
}