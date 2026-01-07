using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Tests.Core.Common.Extensions.NumberExtensionsTests
{
    [TestFixture]
    public class When_asked_to_GroupNumbersAsText
    {
        [Test][Retry(2)]
        public void Should_return_a_formatted_string_separated_by_comma_and_dash_if_it_is_a_mixture_of_consecutive_and_non_consecutive_numbers_and_the_input_is_not_sorted()
        {
            var list = new List<int>
            {
                1,
                16,
                2,
                14,
                3,
                13,
                5,
                6,
                7,
                12
            };
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo("1-3, 5-7, 12-14, 16"));
        }

        [Test][Retry(2)]
        public void Should_return_a_formatted_string_separated_by_comma_and_dash_without_duplicates_if_the_input_contains_duplicates()
        {
            var list = new List<int>
            {
                1,
                7,
                2,
                6,
                3,
                5,
                5,
                6,
                7,
                12
            };
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo("1-3, 5-7, 12"));
        }

        [Test][Retry(2)]
        public void Should_return_a_formatted_string_separated_by_commas_if_the_numbers_are_not_consecutive()
        {
            var list = new List<int>
            {
                1,
                3,
                5,
                7,
                9
            };
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo("1, 3, 5, 7, 9"));
        }

        [Test][Retry(2)]
        public void Should_return_a_formatted_string_separated_by_dash_if_the_numbers_are_consecutive()
        {
            var list = new List<int>
            {
                1,
                2,
                3,
                4,
                5
            };
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo("1-5"));
        }

        [Test][Retry(2)]
        public void Should_return_a_formatted_string_separated_by_comma_and_dash_if_it_is_a_mixture_of_consecutive_and_non_consecutive_numbers()
        {
            var list = new List<int>
            {
                1,
                2,
                3,
                5,
                6,
                7,
                12,
                13,
                14,
                16
            };
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo("1-3, 5-7, 12-14, 16"));
        }

        [Test][Retry(2)]
        public void Should_return_an_empty_string_if_the_list_is_empty()
        {
            var list = new List<int>();
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo(""));
        }

        [Test][Retry(2)]
        public void Should_return_the_number_if_list_contains_one_element()
        {
            var list = new List<int>
            {
                1
            };
            Assert.That(list.GroupNumbersAsText(), Is.EqualTo("1"));
        }
    }
}