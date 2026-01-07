using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.LastActions
{
    [UsedImplicitly]
    public class BankruptcyCaseEventsUpdateHandlerTests
    {
        [TestFixture]
        public class When_a_bankruptcy_case_is_status_is_changed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_status_changed_event()
            {
                const string accountNumber = "A1234";
                var subjurisdiction =TestObjects.AnySubjurisdiction;
                const int taxYear = 2009;
                const decimal baseTax = 121.50m;
	            var jurisdiction =TestObjects.AnyJurisdiction;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewBankruptcy()
                    .Save()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
					.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.SaveWithActionFilter()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, null)
                    .Update()
                    .ReturnToCase()
                    .Set(x => x.Status.SelectedValue = GetBankruptcyStatusTypesDropDownList.GetItem(BankruptcyStatusType.PlanConfirmed))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.TractAdded,
                    BankruptcyCaseEventType.PropertyAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.StatusChanged);
                ITestFileSystemExtensions.VerifyLastActionMessages();

                var expectedLastActions = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{@case.Status.Description} ({@case.CaseNumber})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
                    BankruptcyCaseNumber = @case.GetLastActionCaseNumber(),
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key
				});
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }
        
        [TestFixture]
        public class When_a_bankruptcy_case_status_date_is_changed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_status_changed_event()
            {
                const string accountNumber = "A1234";
                var subjurisdiction =TestObjects.AnySubjurisdiction;
                const int taxYear = 2009;
                const decimal baseTax = 121.50m;
                DateTime? oldStatusDate = new DateTime(2014, 2, 1);
                var statusDate = new DateTime(2014, 2, 3);
	            var jurisdiction =TestObjects.AnyJurisdiction;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewBankruptcy()
                    .Set(x => oldStatusDate = x.DateFiled)
                    .Save()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
					.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.SaveWithActionFilter()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, null)
                    .Update()
                    .ReturnToCase()
                    .Set(x => x.StatusDate = statusDate)
                    // .Set(x => x.Status.SelectedValue = GetBankruptcyStatusTypesDropDownList.GetItem(BankruptcyStatusType.PlanConfirmed))
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.TractAdded,
                    BankruptcyCaseEventType.PropertyAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.StatusChanged);
                historyItem.Details.ShouldBeEqualTo($"{@case.Status.GetHistoryDescription(statusDate, @case.DateFiled)} Date changed from {oldStatusDate.DisplayAs_9_23_1976()}");
                ITestFileSystemExtensions.VerifyLastActionMessages();

                var expectedLastActions = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"{@case.Status.GetHistoryDescription(statusDate, @case.DateFiled)} Date changed from {oldStatusDate.DisplayAs_9_23_1976()} to {@case.StatusDate.DisplayAs_9_23_1976()} ({@case.CaseNumber})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
                    BankruptcyCaseNumber = @case.GetLastActionCaseNumber(),
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key
				});
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }

        [TestFixture]
        public class When_a_bankruptcy_case_date_filed_is_changed : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_status_changed_event()
            {
                const string accountNumber = "A1234";
                var subjurisdiction =TestObjects.AnySubjurisdiction;
                const int taxYear = 2009;
                const decimal baseTax = 121.50m;
                DateTime? oldDateFiled = new DateTime(2014, 2, 1);
                var dateFiled = new DateTime(2014, 2, 3);

				var anyJurisdiction =TestObjects.AnyJurisdiction;
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewBankruptcy()
                    .Set(x => x.Status.SelectedValue = GetBankruptcyStatusTypesDropDownList.GetItem(BankruptcyStatusType.Pending))
                    .Set(x => x.StatusDate = oldDateFiled)
                    .Set(x => x.DateFiled = oldDateFiled)
                    .Save()
                    .NewTract()
                    .Save()
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
					.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(anyJurisdiction, false))
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.SaveWithActionFilter()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, null)
                    .Update()
                    .ReturnToCase()
                    .Set(x => x.DateFiled = dateFiled)
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.TractAdded,
                    BankruptcyCaseEventType.PropertyAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.StatusChanged);
                historyItem.Details.ShouldBeEqualTo($"Date Filed changed from {oldDateFiled.DisplayAs_9_23_1976()}");
                ITestFileSystemExtensions.VerifyLastActionMessages();

                var expectedLastActions = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Date Filed changed from {oldDateFiled.DisplayAs_9_23_1976()} to {@case.DateFiled.DisplayAs_9_23_1976()} ({@case.CaseNumber})",
                    EventDate = historyItem.EventDate,
                    CreateDate = historyItem.CreateDate,
                    BankruptcyCaseNumber = @case.GetLastActionCaseNumber(),
					AccountNumber = y.AccountNumber,
					JurisdictionKey = y.Jurisdiction.Key
				});
                ITestFileSystemExtensions.VerifyLastActionMessages(expectedLastActions);
            }
        }
    }
}