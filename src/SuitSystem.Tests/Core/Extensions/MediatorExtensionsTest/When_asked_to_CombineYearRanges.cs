using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Tests.Core.Extensions.MediatorExtensionsTest
{
    [TestFixture]
    public class When_asked_to_CombineYearRanges
    {
        [Test][Retry(2)]
        public void Given_an_input_that_contains_years_separated_by_dashes__should_return_the_correct_result()
        {
            var input = new[]{"2003-2004","2004-2006"};
            var result = MediatorExtensions.CombineYearRanges(null, input);
            result.ShouldBeEqualTo("2003-2006");
        }

        [Test][Retry(2)]
        public void Given_an_input_that_contains_years_separated_by_commas__should_return_the_correct_result()
        {
            var input = new[] { "2003,2004", "2004,2006" };
            var result = MediatorExtensions.CombineYearRanges(null, input);
            result.ShouldBeEqualTo("2003-2004, 2006");
        }

        [Test][Retry(2)]
        public void Given_an_input_that_contains_years_separated_by__and__should_return_the_correct_result()
        {
            var input = new[] { "2003, 2004 and 2006" };
            var result = MediatorExtensions.CombineYearRanges(null, input);
            result.ShouldBeEqualTo("2003-2004, 2006");
        }
    }
}
