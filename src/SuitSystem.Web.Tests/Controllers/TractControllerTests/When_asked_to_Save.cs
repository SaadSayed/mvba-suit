using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Service.SubstantialAccountService;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.TractControllerTests
{
    [TestFixture]
    public class When_asked_to_Save : SubcutaneousIntegrationTestBase
    {
        private PropertyAccountSearchResultAngularModel _account;

        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            var accounts = DataSetUp.GetAccounts();
            DataSetUp.LoadAccountsIntoRavenDb(accounts);
            PreserveRavenDb = true;
            var searchResult = SubcutaneousAccountsControllerWrapper.SearchAccountsToAddTract(new SearchAccountsAngular.Request { SearchName = "jones", PageSize = 25});
            searchResult.List.Count.ShouldBeGreaterThan(0);
            _account = searchResult.List.First();
        }

        [Test][Retry(2)]
        public void Given_the_user_populated_the_tract_via_account_search_then_changed_the_legal_description__should_retain_the_change()
        {

            var caseEditModel = SubcutaneousCaseControllerWrapper.New(SuitType.Suit);
            caseEditModel.LegalAssistant.SelectedValue = caseEditModel.LegalAssistant.Values.First();
            var caseModel = SubcutaneousCaseControllerWrapper.Save(caseEditModel);
            caseModel.Alert.IsSuccess().ShouldBeTrue(caseModel.Alert.Text);

            var tractModel = SubcutaneousTractControllerWrapper.PopulateTract(new PopulateTractFromBatchPropertyAccountAngular.Request
            {
                EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId,
                CaseId = caseModel.Id
            });
            tractModel.Alert.IsSuccess().ShouldBeTrue(tractModel.Alert.Text);

            tractModel.LegalDescription = Guid.NewGuid().ToString();
            var tractSavedModel = SubcutaneousTractControllerWrapper.Save(tractModel);

            var tractEditModel = SubcutaneousTractControllerWrapper.Edit(tractSavedModel.Id);
            tractEditModel.LegalDescription.ShouldBeEqualTo(tractModel.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_the_user_populated_the_tract_via_account_search_then_changed_the_assessed_name__should_retain_the_change()
        {

            var caseEditModel = SubcutaneousCaseControllerWrapper.New(SuitType.Suit);
            caseEditModel.LegalAssistant.SelectedValue = caseEditModel.LegalAssistant.Values.First();
            var caseModel = SubcutaneousCaseControllerWrapper.Save(caseEditModel);
            caseModel.Alert.IsSuccess().ShouldBeTrue(caseModel.Alert.Text);

            var tractModel = SubcutaneousTractControllerWrapper.PopulateTract(new PopulateTractFromBatchPropertyAccountAngular.Request
            {
                EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId,
                CaseId = caseModel.Id
            });
            tractModel.Alert.IsSuccess().ShouldBeTrue(tractModel.Alert.Text);

            tractModel.AssessedName = Guid.NewGuid().ToString();
            var tractSavedModel = SubcutaneousTractControllerWrapper.Save(tractModel);

            var tractEditModel = SubcutaneousTractControllerWrapper.Edit(tractSavedModel.Id);
            tractEditModel.AssessedName.ShouldBeEqualTo(tractModel.AssessedName);
        }

        [Test][Retry(2)]
        public void Given_the_user_populated_the_tract_via_account_search_then_changed_the_deed_reference__should_retain_the_change()
        {

            var caseEditModel = SubcutaneousCaseControllerWrapper.New(SuitType.Suit);
            caseEditModel.LegalAssistant.SelectedValue = caseEditModel.LegalAssistant.Values.First();
            var caseModel = SubcutaneousCaseControllerWrapper.Save(caseEditModel);
            caseModel.Alert.IsSuccess().ShouldBeTrue(caseModel.Alert.Text);

            var tractModel = SubcutaneousTractControllerWrapper.PopulateTract(new PopulateTractFromBatchPropertyAccountAngular.Request
            {
                EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId,
                CaseId = caseModel.Id
            });
            tractModel.Alert.IsSuccess().ShouldBeTrue(tractModel.Alert.Text);

            tractModel.DeedReference = Guid.NewGuid().ToString();
            var tractSavedModel = SubcutaneousTractControllerWrapper.Save(tractModel);

            var tractEditModel = SubcutaneousTractControllerWrapper.Edit(tractSavedModel.Id);
            tractEditModel.DeedReference.ShouldBeEqualTo(tractModel.DeedReference);
        }

        [Test][Retry(2)]
        public void Given_the_user_populated_the_tract_via_account_search_then_changed_the_linked_defendants__should_retain_the_change()
        {

            var caseEditModel = SubcutaneousCaseControllerWrapper.New(SuitType.Suit);
            caseEditModel.LegalAssistant.SelectedValue = caseEditModel.LegalAssistant.Values.First();
            var caseModel = SubcutaneousCaseControllerWrapper.Save(caseEditModel);
            caseModel.Alert.IsSuccess().ShouldBeTrue(caseModel.Alert.Text);

            var defendantModel1 = SubcutaneousDefendantsControllerWrapper.New(caseModel.Id);
            defendantModel1.Name = Guid.NewGuid().ToString();
            SubcutaneousDefendantsControllerWrapper.Save(defendantModel1); // implicit

            var defendantModel2 = SubcutaneousDefendantsControllerWrapper.New(caseModel.Id);
            defendantModel2.Name = Guid.NewGuid().ToString();
            SubcutaneousDefendantsControllerWrapper.Save(defendantModel2); // implicit

            var tractModel = SubcutaneousTractControllerWrapper.PopulateTract(new PopulateTractFromBatchPropertyAccountAngular.Request
            {
                EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId,
                CaseId = caseModel.Id
            });
            tractModel.Alert.IsSuccess().ShouldBeTrue(tractModel.Alert.Text);

            tractModel.TractDefendants.Count.ShouldBeGreaterThan(1);
            tractModel.TractDefendants.First().Selected.ShouldBeTrue();
            tractModel.TractDefendants.Last().Selected = false;
            var tractSavedModel = SubcutaneousTractControllerWrapper.Save(tractModel);

            var tractEditModel = SubcutaneousTractControllerWrapper.Edit(tractSavedModel.Id);
            tractEditModel.TractDefendants.First().Selected.ShouldBeTrue();
            tractEditModel.TractDefendants.Last().Selected.ShouldBeFalse();
        }
    }
}
