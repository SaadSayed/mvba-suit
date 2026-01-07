using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_GetClaimantJurisdictionsForBankruptcy : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_that_has_no_debtors_or_property_accounts__should_return_an_error_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyClaimantsReactControllerWrapper.GetPotentialClaimantJurisdictionsForBankruptcy(model.BankruptcyCaseId, expectSuccess:true);
        }
    }
}