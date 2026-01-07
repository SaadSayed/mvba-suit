using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.LastActions
{
    public class TractPropertyAccountEventsUpdateHandlerTests
    {
        [TestFixture]
        public class When_a_tract_property_account_is_added_after_suit_is_filed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_added_event_and_generate_last_action()
            {
                const string accountNumber = "A1234";
	            const int taxYear = 2010;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
	                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Set(x => x.AccountNumber = accountNumber)
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
                    .SaveWithActionFilter()
	                .NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.TractPropertyAccountAddedToCase
                );
                
                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.TractPropertyAccountAddedToCase);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} added to Case {@case.GetCaseNumber()}" + $" (Suit Filed on {@case.FileDate.DisplayAs_9_23_1976()})",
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
        public class When_a_tract_property_account_is_deactivated : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_deactivated_event_and_generate_last_action()
            {
                const string accountNumber = "A1234";
	            const int taxYear = 2010;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Update()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Set(x => x.AccountNumber = accountNumber)
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
                    .SaveWithActionFilter()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.Deactivate();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.TractPropertyAccountDeactivatedInCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.TractPropertyAccountDeactivatedInCase);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} deactivated in Case {@case.GetCaseNumber()}",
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
        public class When_a_tract_property_account_is_reactivated : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_reactivated_event_and_generate_last_action()
            {
                const string accountNumber = "A1234";
	            const int taxYear = 2010;
	            var county =TestObjects.AnyCounty;
	            var court =TestObjects.AnyCourt;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .Set(x => x.FileDate = new DateTime(2011, 6, 30))
                    .Set(x => x.CauseNumber = Guid.NewGuid().ToString())
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                    .Update()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Set(x => x.AccountNumber = accountNumber)
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
                    .SaveWithActionFilter()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
					.Deactivate()
                    .Reactivate();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.CauseNumberAdded,
                    SuitCaseEventType.SuitFiled,
                    SuitCaseEventType.TractPropertyAccountDeactivatedInCase,
                    SuitCaseEventType.TractPropertyAccountReactivatedInCase
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.TractPropertyAccountReactivatedInCase);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} reactivated in Case {@case.GetCaseNumber()} (Suit Filed on {@case.FileDate.DisplayAs_9_23_1976()})",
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
        public class When_a_tract_property_account_is_added_before_suit_is_filed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_added_event_and_generate_last_action()
            {
                const string accountNumber = "A1234";
	            const int taxYear = 2010;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Set(x => x.AccountNumber = accountNumber)
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
                    .SaveWithActionFilter()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase
                );


                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.TractPropertyAccountAddedToCase);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} added to Case {@case.GetCaseNumber()}",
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
        public class When_a_tract_property_account_without_enterprise_id_is_added_before_suit_is_filed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_added_event_and_not_generate_last_action()
            {
                const string accountNumber = "A1234";
	            const int taxYear = 2010;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Set(x => x.AccountNumber = accountNumber)
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
                    .SaveWithActionFilter(false)
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.TractPropertyAccountAddedToCase);

                var expectedLastActions = new List<LastAction>();
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_tract_property_account_is_deleted : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_deleted_event_and_generate_last_action()
            {
                const string accountNumber = "A1234";
	            const int taxYear = 2010;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewSuit()
                    .Save()
                    .ReturnToCase()
                    .NewDefendant()
                    .Save()
                    .ReturnToCase()
                    .NewTract()
                    .Set(x => x.AccountNumber = accountNumber)
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
                    .SaveWithActionFilter()
					.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
					.Update()
                    .Delete();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().Single();
                @case.CaseHistory.ShouldOnlyContain(
                    SuitCaseEventType.CaseCreated,
                    SuitCaseEventType.TractAddedToCase,
                    SuitCaseEventType.TractPropertyAccountAddedToCase,
                    SuitCaseEventType.TractRemovedFromCase
                );

                var historyItem = @case.CaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(SuitCaseEventType.TractRemovedFromCase);

                var expectedLastActions = @case.Tracts.SelectMany(x => x.TractPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} removed from Case {@case.GetCaseNumber()}",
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