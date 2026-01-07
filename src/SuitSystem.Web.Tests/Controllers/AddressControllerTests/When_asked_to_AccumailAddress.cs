using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.AddressControllerTests
{
    [TestFixture]
    public class When_asked_to_AccumailAddress : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_address_without_info__should_return_error_alert()
        {
            var input = new GetAccumailedAddressForAngular.Request();
            SubcutaneousAddressControllerWrapper.AccumailAddress(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_address_with_required_fields_except_Street__should_return_error_alert()
        {
            var input = new GetAccumailedAddressForAngular.Request();
            SetRequiredFields(input);
            input.Street = null;
            SubcutaneousAddressControllerWrapper.AccumailAddress(input, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_address_with_required_fields_except_ZipCode__should_return_error_alert()
        {
            var input = new GetAccumailedAddressForAngular.Request();
            SetRequiredFields(input);
            input.ZipCode = null;
            SubcutaneousAddressControllerWrapper.AccumailAddress(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_return_success_alert_and_accumailed_address()
        {
            var input = new GetAccumailedAddressForAngular.Request();
            SetRequiredFields(input);
            var result = SubcutaneousAddressControllerWrapper.AccumailAddress(input);
            result.Alert.IsSuccess().ShouldBeTrue();
            result.Street.ShouldBeEqualTo("700 Jeffrey Way");
            result.State.SelectedValue?.Key.ShouldBeEqualTo(State.Texas.Key);
        }

        private static void SetRequiredFields(GetAccumailedAddressForAngular.Request input)
        {
            input.Street = "700 jeffrey way";
            input.ZipCode = "78665";
        }
    }
}