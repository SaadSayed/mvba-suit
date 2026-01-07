using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Tests.Core.Common.Extensions.NumberExtensionsTests
{
    [TestFixture]
    public class When_asked_to_GroupNumbersAsTextLong
    {
        [Test][Retry(2)]
        public void Given_a_mixture_of_consecutive_and_non_consecutive_numbers_and_the_input_is_not_sorted__Should_return_the_values_formatted_as_expected()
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
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("1-3, 5-7, 12-14, 16"));
        }

        [Test][Retry(2)]
        public void Given_no_tract_numbers_are_consecutive__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                1,
                3,
                5,
                7,
                9
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("1, 3, 5, 7, 9"));
        }

        [Test][Retry(2)]
        public void Given_no_years_are_consecutive__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                2011,
                2013,
                2015,
                2017,
                2019
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("2011, 2013, 2015, 2017, and 2019"));
        }

        [Test][Retry(2)]
        public void Given_all_numbers_are_consecutive__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                1,
                2,
                3,
                4,
                5
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("1-5"));
        }

        [Test][Retry(2)]
        public void Given_an_empty_list__should_return_an_empty_string()
        {
            var list = new List<int>();
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo(""));
        }

        [Test][Retry(2)]
        public void Given_one_number__Should_return_the_number()
        {
            var list = new List<int>
            {
                1
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("1"));
        }

        [Test][Retry(2)]
        public void Given_one_number_multiple_times__Should_return_the_number_once()
        {
            var list = new List<int>
            {
                1,
                1,
                1
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("1"));
        }

        [Test][Retry(2)]
        public void Given_two_tract_numbers_that_are_consecutive__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                2,
                1
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("1-2"));
        }

        [Test][Retry(2)]
        public void Given_two_years_that_are_consecutive__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                2021,
                2020
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("2020 and 2021"));
        }

        [Test][Retry(2)]
        public void Given_years_in_2_ranges__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                2017,
                2018,
                2020,
                2021
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("2017-2018 and 2020-2021"));
        }

        [Test][Retry(2)]
        public void Given_years_in_1_range_and_2_singles__Should_return_the_values_formatted_as_expected()
        {
            var list = new List<int>
            {
                2015,
                2016,
                2017,
                2019,
                2021
            };
            Assert.That(list.GroupNumbersAsTextLong(), Is.EqualTo("2015-2017, 2019, and 2021"));
        }
    }
}
