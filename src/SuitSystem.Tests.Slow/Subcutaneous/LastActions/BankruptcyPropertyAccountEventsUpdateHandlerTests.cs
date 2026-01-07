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
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.LastActions
{
    [UsedImplicitly]
    public class BankruptcyPropertyAccountEventsUpdateHandlerTests
    {
        [TestFixture]
        public class When_a_property_account_is_added : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_tract_property_account_added_event_and_generate_last_action()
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
                    .Update();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.PropertyAdded,
                    BankruptcyCaseEventType.TractAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.PropertyAdded);

                var expectedLastActions = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} added to Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description}). Filed on {@case.DateFiled.DisplayAs_9_23_1976()}",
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
        public class When_a_property_account_is_deactivated : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_property_account_deactivated_event_and_generate_last_action()
            {
                BankruptcyClaimantAngularModel claimant = null;
                BankruptcyTractAngularModel tractModel = null;
                BankruptcyPropertyAccountAngularModel propertyAccountModel = null;
                const string accountNumber = "A1234";

                var jurisdiction =TestObjects.AnyJurisdiction;
                var otherJurisdiction =TestObjects.GetOrCreateJurisdiction();
                otherJurisdiction.SubjurisdictionsArePlaintiffs = true;

                const int taxYear = 2009;
                var subjurisdiction =TestObjects.AnySubjurisdiction;
                var otherSubjurisdiction =TestObjects.GetNewSubjurisdiction();
                otherSubjurisdiction.Jurisdiction = otherJurisdiction;

                Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewBankruptcy()
                    .Set(x => x.DateFiled = new DateTime(taxYear, 2, 1))
                    .Save()
                    .NewTract()
                    .Save()
                    .GetModel(x => tractModel = x)
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
					.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.SaveWithActionFilter()
					.NewPropertyTaxRecord(otherSubjurisdiction.Id, taxYear, 50.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                    .Update()
	                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear + 1, 150.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear + 1))
                    .Update()
                    .GetModel(x => propertyAccountModel = x)
                    .ReturnToCase()
                    .NewPotentialClaimant(jurisdiction)
                    .Save()
                    .SetAsFullClaimant()
                    .Update()
                    .GetModel(x => claimant = x)
                    .ReturnToCase()
                    .GotoGenerateDocuments()
                    .SelectClaims()
                    .Select(DocumentType.AdminExpenseClaim)
                    .GotoGenerationDetails()
                    .SelectClaimant(claimant)
	                .SelectClaimantTracts(claimant, DocumentType.AdminExpenseClaim)
					.Generate()
                    .ReturnToCase()
                    .EditTract(tractModel)
                    .EditPropertyAccount(propertyAccountModel)
                    .Deactivate();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.PropertyDeactivated,
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.TractAdded,
                    BankruptcyCaseEventType.PropertyAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.PropertyDeactivated);

                var expectedLastActions = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} deactivated in Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description})",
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
        public class When_a_property_account_is_deleted : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_property_account_removed_event_and_generate_last_action()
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
					.Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, baseTax, null)
                    .UpdateWithActionFilter()
                    .Delete();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.PropertyRemoved,
                    BankruptcyCaseEventType.TractAdded,
                    BankruptcyCaseEventType.PropertyAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.PropertyRemoved);

                var expectedLastActions = @case.BankruptcyTracts
                    .SelectMany(x => x.BankruptcyPropertyAccounts)
                    .Select(y => new LastAction
                    {
                        Event = $"Property Account {accountNumber} removed from Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description})",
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
        public class When_a_property_account_is_reactivated : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Should_create_property_account_reactivated_event_and_generate_last_action()
            {
                BankruptcyClaimantAngularModel claimant = null;
                BankruptcyTractAngularModel tractModel = null;
                BankruptcyPropertyAccountAngularModel propertyAccountModel = null;
                const string accountNumber = "A1234";

                var jurisdiction =TestObjects.AnyJurisdiction;
                var otherJurisdiction =TestObjects.GetOrCreateJurisdiction();
                otherJurisdiction.SubjurisdictionsArePlaintiffs = true;

                const int taxYear = 2009;
                var subjurisdiction =TestObjects.AnySubjurisdiction;
                var otherSubjurisdiction =TestObjects.GetNewSubjurisdiction();
                otherSubjurisdiction.Jurisdiction = otherJurisdiction;

                Web.Tests.Subcutaneous.Wrappers.Subcutaneous
                    .NewBankruptcy()
                    .Set(x => x.DateFiled = new DateTime(taxYear, 2, 1))
                    .Save()
                    .NewTract()
                    .Save()
                    .GetModel(x => tractModel = x)
                    .NewPropertyAccount()
                    .Set(x => x.AccountNumber = accountNumber)
					.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                    .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
					.SaveWithActionFilter()
					.NewPropertyTaxRecord(otherSubjurisdiction.Id, taxYear, 50.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                    .Update()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear + 1, 150.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear + 1))
                    .Update()
                    .GetModel(x => propertyAccountModel = x)
                    .ReturnToCase()
                    .NewPotentialClaimant(jurisdiction)
                    .Save()
                    .SetAsFullClaimant()
                    .Update()
                    .GetModel(x => claimant = x)
                    .ReturnToCase()
                    .GotoGenerateDocuments()
                    .SelectClaims()
                    .Select(DocumentType.AdminExpenseClaim)
                    .GotoGenerationDetails()
                    .SelectClaimant(claimant)
	                .SelectClaimantTracts(claimant, DocumentType.AdminExpenseClaim)
					.Generate()
                    .ReturnToCase()
                    .EditTract(tractModel)
                    .EditPropertyAccount(propertyAccountModel)
                    .Deactivate()
                    .Reactivate();

                var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>().Single();
                @case.BankruptcyCaseHistory.ShouldOnlyContain(
                    BankruptcyCaseEventType.StatusChanged,
                    BankruptcyCaseEventType.PropertyReactivated,
                    BankruptcyCaseEventType.PropertyDeactivated,
                    BankruptcyCaseEventType.TractAdded,
                    BankruptcyCaseEventType.PropertyAdded
                );
                var historyItem = @case.BankruptcyCaseHistory.Last();
                historyItem.Event.ShouldBeEqualTo(BankruptcyCaseEventType.PropertyReactivated);

                var expectedLastActions = @case.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts).Select(y => new LastAction
                {
                    Event = $"Property Account {accountNumber} reactivated in Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description})",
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