using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_UpdateTaxes : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test]
        [Retry(2)]
        public void Given_invalid_Id__Should_return_error_alert()
        {
            var request = new UpdatedBankruptcyTaxesReact.Request
            {
                Id = "1000000"
            };
            SubcutaneousBankruptcyCaseReactControllerWrapper.UpdateTaxes(request, "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }

        [Test]
        [Retry(2)]
        public void Given_Bankruptcy_without_Items__should_return_an_error_alert()
        {
            var bankruptcyId = When_asked_to_ShowTaxes.CreateBankruptcy();
            var request = new UpdatedBankruptcyTaxesReact.Request
            {
                Id = bankruptcyId
            };
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.UpdateTaxes(request, expectedMessage: "Select an Item.", expectSuccess:false);
            result.ShouldBeNull();
        }

        [Test]
        [Retry(2)]
        public void Given_Bankruptcy_with_tax_records_linked_to_an_Enterprise_Property_Account__should_succeed()
        {
            var bankruptcyId = When_asked_to_ShowTaxes.CreateBankruptcy();
            var tractResult = When_asked_to_ShowTaxes.AddTract(bankruptcyId);

            var model = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(model, tractResult);

            var account = PropertyAccounts_React.Common.GetRandomEnterprisePropertyAccount();
            model.JurisdictionKey = account.JurisdictionKey;
            model.AccountNumber = account.AccountNumber;
            
            account.EnterprisePropertyAccountId.ShouldNotBeNullOrEmpty();
            model.EnterprisePropertyAccountId = account.EnterprisePropertyAccountId;

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model); // implicit

            var showResult = SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId);

            var request = new UpdatedBankruptcyTaxesReact.Request
            {
                Id = bankruptcyId,
                ItemIds = showResult.Tracts
                    .SelectMany(x=>x.PropertyAccounts)
                    .SelectMany(x=>x.TaxRecords)
                    .Select(x=>x.Id)
                    .ToList()
            };
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.UpdateTaxes(request);
            result.BankruptcyCaseId.ShouldBeEqualTo(bankruptcyId);
            result.Tracts.Count.ShouldBeEqualTo(1);
            var tractTaxDisplayReactModel = result.Tracts.First();
            tractTaxDisplayReactModel.PropertyAccounts.Count.ShouldBeEqualTo(1);
            var propertyAccountTaxDisplayReactModel = tractTaxDisplayReactModel.PropertyAccounts.First();
            propertyAccountTaxDisplayReactModel.TaxRecords.Count.ShouldBeEqualTo(account.TaxRecords.Count);
        }
    }
}