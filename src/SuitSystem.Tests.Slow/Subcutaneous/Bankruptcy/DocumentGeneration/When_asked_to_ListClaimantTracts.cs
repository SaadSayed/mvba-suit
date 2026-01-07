using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.DocumentGeneration
{
    [TestFixture]
    public class When_asked_to_ListClaimantTracts : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
        }

        private static BankruptcyClaimantReactModel CreateClaimant()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model);
            createResult.Count.ShouldBeEqualTo(1);
            var first = createResult.First();
            return first;
        }

        [Test][Retry(2)]
        public void Given_empty_Claimant_Id__should_return_an_error_alert()
        {
            var request = new ListBankruptcyClaimantTractsReact.Request();
            request.ClaimantIds.Add("");

            SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.ListClaimantTracts(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Claimant_Id_that_only_contains_spaces__should_return_an_error_alert()
        {
            var request = new ListBankruptcyClaimantTractsReact.Request();
            request.ClaimantIds.Add(" ");

            SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.ListClaimantTracts(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_invalid_Claimant_Id__should_return_an_error_alert()
        {
            var request = new ListBankruptcyClaimantTractsReact.Request();
            request.ClaimantIds.Add(25.ToString());

            SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.ListClaimantTracts(request, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Claimant_Id_and_active_Tract__should_return_its_tract_list()
        {
            var createResult = CreateClaimant();
            var request = new ListBankruptcyClaimantTractsReact.Request();
            request.ClaimantIds.Add(createResult.Id);

            var createTractResult = When_asked_to_ShowTaxes.AddTract(createResult.BankruptcyCaseId);
            var createPropertyAccountResult = When_asked_to_ShowTaxes.AddPropertyAccount(createTractResult);
            When_asked_to_ShowTaxes.AddTaxRecord(createPropertyAccountResult);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var claimant = mediator.GetClaimant(createResult.Id);
            claimant.Jurisdiction = mediator.GetJurisdiction(createPropertyAccountResult.Jurisdiction.Key);

            var listResult = SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.ListClaimantTracts(request);
            listResult.Any().ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Claimant_Id_and_inactive_Tract__should_NOT_return_it_in_the_list()
        {
            var createResult = CreateClaimant();
            var request = new ListBankruptcyClaimantTractsReact.Request();
            request.ClaimantIds.Add(createResult.Id);

            var createTractResult = When_asked_to_ShowTaxes.AddTract(createResult.BankruptcyCaseId);
            var createPropertyAccountResult = When_asked_to_ShowTaxes.AddPropertyAccount(createTractResult);
            When_asked_to_ShowTaxes.AddTaxRecord(createPropertyAccountResult);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var claimant = mediator.GetClaimant(createResult.Id);
            claimant.Jurisdiction = mediator.GetJurisdiction(createPropertyAccountResult.Jurisdiction.Key);
            var tract = mediator.GetBankruptcyTract(createTractResult.Id);
            tract.Inactive = true;

            var listResult = SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper.ListClaimantTracts(request);
            listResult.Any().ShouldBeFalse();
        }

    }
}