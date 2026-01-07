using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Web.Tests.Controllers.BatchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.Batches
{
    [TestFixture]
    public class When_asked_to_create_a_suit_from_a_batch : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Should_be_able_to_create_the_suit()
        {
            var batch = Guid.NewGuid().ToString().Substring(0, 29);
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .AddNewBatch(batch)
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
                .CreateCase(SuitType.Suit)
                .State(
                    x => x.Id.ToInt32().ShouldBeGreaterThan(0),
                    x => x.SuitType.SelectedKey.ShouldBeEqualTo(SuitType.Suit.Key)
                );
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_automatically_create_the_suit_if_the_accounts_are_already_in_another_active_case()
        {
            var batch = Guid.NewGuid().ToString().Substring(0, 29);
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .AddNewBatch(batch)
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Mary")
                .CreateCase(SuitType.Suit)
                .State(
                    x => x.Id.ToInt32().ShouldBeGreaterThan(0)
                );
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .EditBatch(batch)
                .CreateCase(SuitType.Suit, CreateCaseFromSelectedPropertyAccountsAngular.Warning_SelectedAccountsHaveActiveCases, MessageType.Informational, expectedStatusCode: 422)
                ;
        }

    }
    [TestFixture]
    public class When_asked_to_create_an_intervention_from_a_batch : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Should_be_able_to_create_the_intervention()
        {
            var batch = Guid.NewGuid().ToString().Substring(0, 29);
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .AddNewBatch(batch)
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
                .CreateCase(SuitType.Intervention)
                .State(
                    x => x.Id.ToInt32().ShouldBeGreaterThan(0),
                    x => x.SuitType.SelectedKey.ShouldBeEqualTo(SuitType.Intervention.Key)
                );
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_automatically_create_the_intervention_if_the_accounts_are_already_in_another_active_case()
        {
            var batch = Guid.NewGuid().ToString().Substring(0, 29);
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .AddNewBatch(batch)
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "Mary")
                .CreateCase(SuitType.Intervention)
                .State(
                    x => x.Id.ToInt32().ShouldBeGreaterThan(0)
                );
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .EditBatch(batch)
                .CreateCase(SuitType.Intervention, CreateCaseFromSelectedPropertyAccountsAngular.Warning_SelectedAccountsHaveActiveCases, MessageType.Informational, expectedStatusCode:422)
                ;
        }

    }
}