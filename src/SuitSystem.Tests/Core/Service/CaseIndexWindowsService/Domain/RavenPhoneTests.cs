using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Tests.Core.Service.CaseIndexWindowsService.Domain
{
    [UsedImplicitly]
    public class RavenPhoneTests
    {
        [TestFixture]
        public class When_asked_for_ToString
        {
            [Test][Retry(2)]
            public void Given_number_and_extension_are_null__should_return_empty_string()
            {
                var input = new RavenPhone();
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo("");
            }
            [Test][Retry(2)]
            public void Given_number_has_exactly_7_digits__should_format_it_without_the_area_code()
            {
                var input = new RavenPhone
                {
                    Number = "5551212"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo("555-1212");
            }
            [Test][Retry(2)]
            public void Given_number_has_exactly_7_digits_and_other_non_digits__should_format_it_without_the_area_code()
            {
                var input = new RavenPhone
                {
                    Number = "a555-1212bee"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo("555-1212");
            }
            [Test][Retry(2)]
            public void Given_number_has_exactly_10_digits__should_format_it_without_the_area_code()
            {
                var input = new RavenPhone
                {
                    Number = "5125551212"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo("(512) 555-1212");
            }
            [Test][Retry(2)]
            public void Given_number_has_exactly_10_digits_and_other_non_digits__should_format_it_with_the_area_code()
            {
                var input = new RavenPhone
                {
                    Number = "512a555-1212bee"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo("(512) 555-1212");
            }
            [Test][Retry(2)]
            public void Given_number_has_less_than_7_digits__should_return_it_as_is()
            {
                var input = new RavenPhone
                {
                    Number = "aaa551212"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo(input.Number);
            }
            [Test][Retry(2)]
            public void Given_number_has_more_than_10_digits__should_return_it_as_is()
            {
                var input = new RavenPhone
                {
                    Number = "55125551212"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo(input.Number);
            }
            [Test][Retry(2)]
            public void Given_an_extension_without_a_number__should_return_it_formatted()
            {
                var input = new RavenPhone
                {
                    Extension = "66"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo(", ext. " + input.Extension);
            }
            [Test][Retry(2)]
            public void Given_an_extension_with_a_number__should_append_it_formatted_to_the_formatted_number()
            {
                var input = new RavenPhone
                {
                    Number = "5125551212",
                    Extension = "66"
                };
                var result = input.ToString();
                result.ShouldNotBeNull();
                result.ShouldBeEqualTo("(512) 555-1212, ext. " + input.Extension);
            }
        }
    }
}
