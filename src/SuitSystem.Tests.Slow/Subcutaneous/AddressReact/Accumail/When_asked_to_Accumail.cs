using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.AddressReact.Accumail
{
    [TestFixture]
    public class When_asked_to_Accumail : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_address_without_info__should_return_success_alert()
        {
            var input = new GetAccumailedAddressForReact.Request();
            SubcutaneousAddressControllerWrapper.Accumail(input); // implicit
        }

        [Test][Retry(2)]
        public void Given_address_with_required_fields_except_Street__should_return_success_alert()
        {
            var input = new GetAccumailedAddressForReact.Request();
            Common.SetRequiredFields(input);
            input.Street = "";
            SubcutaneousAddressControllerWrapper.Accumail(input); // implicit
        }

        [Test][Retry(2)]
        public void Given_address_with_required_fields_except_ZipCode__should_return_warning_alert()
        {
            var input = new GetAccumailedAddressForReact.Request();
            Common.SetRequiredFields(input);
            input.ZipCode = "";
            SubcutaneousAddressControllerWrapper.Accumail(input, expectedMessage: "Unable to accumail the address. Please verify the address.", expectSuccess: true, expectedStatusCode:200);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_return_success_alert_and_accumailed_address()
        {
            var input = new GetAccumailedAddressForReact.Request();
            Common.SetRequiredFields(input);

            var result = SubcutaneousAddressControllerWrapper.Accumail(input);
            result.CareOf.ShouldBeEqualTo("");
            result.Street.ShouldBeEqualTo("700 Jeffrey Way");
            result.City.ShouldBeEqualTo("Round Rock");
            result.CountyName.ShouldBeEqualTo("Williamson");
            result.State.Key.ShouldBeEqualTo(State.Texas.Key);
            result.State.Description.ShouldBeEqualTo(State.Texas.Description);
            result.ZipCode.ShouldBeEqualTo("78665");
            result.ZipPlus.ShouldBeEqualTo("2413");
        }
    }
}
