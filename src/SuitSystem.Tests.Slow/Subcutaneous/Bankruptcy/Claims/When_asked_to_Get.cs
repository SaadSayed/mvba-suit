using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claims
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_invalid_Id__should_return_a_success_error_result()
        {
            SubcutaneousBankruptcyClaimsReactControllerWrapper.Get("3", expectSuccess: false, expectedStatusCode:404); // implicit
        }

        [Test][Retry(2)]
        public void Given_valid_Id__should_return_a_success_alert()
        {
            var claim = Common.CreateClaim();
            SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString()); // implicit
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Id.ShouldBeEqualTo(claim.Id.ToString());
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BaseTax()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.BaseTax.ShouldBeEqualTo(claim.BaseTax.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalDue()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.TotalDue.ShouldBeEqualTo(claim.TotalDue.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_YearsDue()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.YearsDue.ShouldBeEqualTo(claim.YearsDue);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EstimatedYears()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.EstimatedYears.ShouldBeEqualTo(claim.EstimatedYears);
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyPropertyAccount()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.BankruptcyPropertyAccount.Key.ShouldBeEqualTo(claim.BankruptcyPropertyAccount.Id.ToString());
            getResult.BankruptcyPropertyAccount.Description.ShouldBeEqualTo(claim.BankruptcyPropertyAccount.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_Id()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.Id.ShouldBeEqualTo(claim.BankruptcyCaseEvent.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_CreateDate()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.CreateDate.ShouldBeEqualTo(claim.BankruptcyCaseEvent.CreateDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_EventDescription()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.EventDescription.ShouldBeEqualTo(claim.BankruptcyCaseEvent.Details??"");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_CanEditEvent()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.CanEditEvent.ShouldBeTrue(); // created by this user
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_User()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.User.ShouldNotBeNull(); // created by this user
            var expected = new KeyAndDescriptionReactModel(claim.BankruptcyCaseEvent.CreatedBy);
            getResult.Event.User.Key.ShouldBeEqualTo(expected.Key);
            getResult.Event.User.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_Date()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.User.ShouldNotBeNull(); // created by this user
            getResult.Event.EventDate.ShouldBeEqualTo(claim.BankruptcyCaseEvent.EventDate.ToIso8601String()??"");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_Document()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.User.ShouldNotBeNull(); // created by this user
            var expected = new KeyAndDescriptionReactModel(claim.BankruptcyCaseEvent.Document);
            getResult.Event.Document.Key.ShouldBeEqualTo(expected.Key);
            getResult.Event.Document.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Event_ReferenceId()
        {
            var claim = Common.CreateClaim();
            var getResult = SubcutaneousBankruptcyClaimsReactControllerWrapper.Get(claim.Id.ToString());

            getResult.Event.ReferenceId.ShouldNotBeNull(); // created by this user
            getResult.Event.ReferenceId.ShouldBeEqualTo(claim.BankruptcyCaseEvent.ReferenceId?.ToString() ?? "");
        }
    }
}