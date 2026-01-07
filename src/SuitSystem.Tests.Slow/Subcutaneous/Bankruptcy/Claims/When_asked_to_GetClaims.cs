using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claims
{
    [TestFixture]
    public class When_asked_to_GetClaims : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_invalid_Id__should_return_a_success_error_result()
        {
            var request = new GetSelectedBankruptcyClaimsReact.Request();
            request.ClaimIds.Add("3");
            SubcutaneousBankruptcyClaimsReactControllerWrapper.GetClaims(request, expectSuccess: false, expectedStatusCode:422); // implicit
        }

        [Test][Retry(2)]
        public void Given_valid_Id__should_return_a_success_alert()
        {
            var claim = Common.CreateClaim();
            var model = new GetSelectedBankruptcyClaimsReact.Request();
            model.ClaimIds.Add(claim.Id.ToString());
            var result = SubcutaneousBankruptcyClaimsReactControllerWrapper.GetClaims(model);
            result.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_multiple_Ids__should_return_a_success_alert()
        {
            var model = new GetSelectedBankruptcyClaimsReact.Request();
            model.ClaimIds.Add(Common.CreateClaim().Id.ToString());
            model.ClaimIds.Add(Common.CreateClaim().Id.ToString());
            model.ClaimIds.Add(Common.CreateClaim().Id.ToString());
            var result = SubcutaneousBankruptcyClaimsReactControllerWrapper.GetClaims(model);
            result.Count.ShouldBeEqualTo(3);
        }
        
    }
}