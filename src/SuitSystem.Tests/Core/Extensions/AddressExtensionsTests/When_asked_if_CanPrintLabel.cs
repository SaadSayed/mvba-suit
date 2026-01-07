using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Extensions.AddressExtensionsTests
{
    [TestFixture]
    public class When_asked_if_CanPrintLabel
    {
        private static void SetRequiredFields(Address address)
        {
            address.Street = "700 Jeffrey way";
            address.City = "Round Rock";
            address.State = State.Texas;
            address.ZipCode = "78665";
        }
        [Test][Retry(2)]
        public void Given_address_is_null__Should_return_false()
        {
            var result = ((Address)null).CanPrintLabel();
            result.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_street_due_to_null__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.Street = null;
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_street_due_to_empty__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.Street = "";
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_street_due_to_only_whitespace__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.Street = "  ";
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_city_due_to_null__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.City = null;
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_city_due_to_empty__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.City = "";
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_city_due_to_only_whitespace__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.City = "  ";
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }


        [Test][Retry(2)]
        public void Given_required_fields_except_state__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.State = null;
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_zipcode_due_to_null__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.ZipCode = null;
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_zipcode_due_to_empty__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.ZipCode = "";
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields_except_zipcode_due_to_only_whitespace__Should_return_false()
        {
            var address = new Address();
            SetRequiredFields(address);
            address.ZipCode = "  ";
            var result = address.CanPrintLabel();
            result.ShouldBeFalse();
        }
        [Test][Retry(2)]
        public void Given_required_fields__Should_return_true()
        {
            var address = new Address();
            SetRequiredFields(address);
            var result = address.CanPrintLabel();
            result.ShouldBeTrue();
        }

    }
}
