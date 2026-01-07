using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Tests.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public class ParsePhoneNumberTests
    {
        [TestFixture]
        public class When_asked_to_convert_from_a_string
        {
            [Test]
            public void Given_a_formatted_phone_number__should_parse_correctly()
            {
                const string input = "(254) 248-3143";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2542483143");
                phone.Extension.ShouldBeNull();
            }
            [Test]
            public void Given_a_DASH_formatted_phone_number__should_parse_correctly()
            {
                const string input = "903-757-5757";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("9037575757");
                phone.Extension.ShouldBeNull();
            }

            [Test]
            public void Given_a_formatted_phone_number_SPACE_Ext_COLON_extension__should_parse_correctly()
            {
                const string input = "(254) 865-5911 Ext:263";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2548655911");
                phone.Extension.ShouldBeEqualTo("263");
            }

            [Test]
            public void Given_a_formatted_phone_number_SPACE_ext_DOT_SPACE_extension__should_parse_correctly()
            {
                const string input = "(254) 865-5911 ext. 2264";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2548655911");
                phone.Extension.ShouldBeEqualTo("2264");
            }

            [Test]
            public void Given_a_formatted_phone_number_COMMA_SPACE_ext_DOT_SPACE_extension__should_parse_correctly()
            {
                const string input = "(254) 865-9111, ext. 2264";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2548659111");
                phone.Extension.ShouldBeEqualTo("2264");
            }

            [Test]
            public void Given_a_formatted_phone_number_SPACE_x_extension__should_parse_correctly()
            {
                const string input = "(903) 793-8936 x208";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("9037938936");
                phone.Extension.ShouldBeEqualTo("208");
            }

            [Test]
            public void Given_a_formatted_phone_number_SPACE_x_extension_SPACE_or_SPACE_formatted_phone_number__should_parse_correctly()
            {
                const string input = "(903) 793-8936 x208 or (512) 555 1212";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(2);

                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("9037938936");
                phone.Extension.ShouldBeEqualTo("208");

                phone = phones.Last();
                phone.Number.ShouldBeEqualTo("5125551212");
                phone.Extension.ShouldBeNull();
            }

            [Test]
            public void Given_a_DASH_formatted_phone_number_COMMA_SPACE_ext_DOT_SPACE_extension__should_parse_correctly()
            {
                const string input = "254-865-5911, ext. 2264";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(1);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2548655911");
                phone.Extension.ShouldBeEqualTo("2264");
            }

            [Test]
            public void Given_formatted_phone_number_SPACE_or_SPACE_formatted_phone_number___should_parse_correctly()
            {
                const string input = "(254) 613-1790 or (254) 314-8164";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(2);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2546131790");
                phone.Extension.ShouldBeNull();

                phone = phones.Last();
                phone.Number.ShouldBeEqualTo("2543148164");
                phone.Extension.ShouldBeNull();
            }

            [Test]
            public void Given_formatted_phone_number_SPACE_ext_DOT_SPACE_extension_SPACE_or_SPACE_extension___should_parse_correctly()
            {
                const string input = "(254) 939-5841 ext. 1790 or 1046";
                var phones = ParsePhoneNumber.Parse(input);
                phones.Count.ShouldBeEqualTo(2);
                var phone = phones.First();
                phone.Number.ShouldBeEqualTo("2549395841");
                phone.Extension.ShouldBeEqualTo("1790");

                phone = phones.Last();
                phone.Number.ShouldBeEqualTo("2549395841");
                phone.Extension.ShouldBeEqualTo("1046");
            }
        }
    }
}
