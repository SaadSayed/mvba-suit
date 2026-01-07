using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.DataloadFileFieldValueTests
{
    [TestFixture]
    public class When_asked_if_string_passed_to_OptionallyNegativeDecimalWithoutDot_IsValid
    {
       
        [Test]
        public void Given_positive_integer__should_return_true()
        {
            const string input = "12345";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        [Test]
        public void Given_positive_integer_with_leading_zeros__should_return_true()
        {
            const string input = "000123";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        [Test]
        public void Given_negative_integer__should_return_true()
        {
            const string input = "-123";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        [Test]
        public void Given_negative_integer_with_leading_zeros__should_return_true()
        {
            const string input = "-00123";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        // --- Specific Required Format (Expected: True) ---

        [Test]
        public void Given_zeros_then_hyphen_then_digits_0000_DASH_1234__should_return_true()
        {
            const string input = "0000-1234";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        // --- Edge Cases (Expected: True) ---

        [Test]
        public void Given_string_of_only_zeroes_0000__should_return_true()
        {
            const string input = "0000";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        [Test]
        public void Given_negative_integer_with_only_zeros_DASH_000__should_return_true()
        {
            const string input = "-000";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue();
        }

        // --- Invalid Format Cases (Expected: False) ---

        [Test]
        public void Given_invalid_format__internal_hyphen__0_DASH_1_DASH_123__should_return_false()
        {
            const string input = "0-1-123";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeFalse();
        }

        [Test]
        public void Given_string_with_decimal_point__should_return_false()
        {
            const string input = "123.45";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeFalse();
        }

        [Test]
        public void Given_string_with_a_letter__should_return_false()
        {
            const string input = "1a23";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeFalse();
        }

        [Test]
        public void Given_empty_string__should_return_false()
        {
            const string input = "";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeFalse();
        }

        [Test]
        public void Given_only_hyphen__should_return_false()
        {
            const string input = "-";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeFalse();
        }

        [Test]
        public void Given_only_hyphen_and_zeros__DASH_00__should_return_true()
        {
            const string input = "-00";
            var result = DataColumnContentType.OptionallyNegativeDecimalWithoutDot.IsValid(input);
            result.ShouldBeTrue(); // Re-evaluation: This is technically "-0", which should be true.
        }
    }
}