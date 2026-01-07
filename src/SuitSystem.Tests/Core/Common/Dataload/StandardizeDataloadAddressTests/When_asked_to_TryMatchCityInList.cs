using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.StandardizeDataloadAddressTests
{
    [TestFixture]
    public class When_asked_to_TryMatchCityInList
    {
        private HashSet<string> _cityHashSet;

        [SetUp]
        public void SetUp()
        {
            // Setup a representative set of city names for the tests
            _cityHashSet = new HashSet<string>
            {
                "FORT WORTH",
                "SAN ANTONIO",
                "NEW YORK",
                "LOS ANGELES",
                "CHICAGO",
                "ST. PETERSBURG",
                "ST PETERSBURG",
                "CORPUS CHRISTI",
                "O'FALLON",
                "ARLINGTON",
                "DALLAS"
            };
        }

        // --- Levenshtein Distance Matching (Near Matches) ---

        [Test]
        public void It_should_return_True_and_exact_city_on_perfect_match()
        {
            // Arrange
            var inputCity = "DALLAS";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(correctCity, Is.EqualTo("DALLAS"));
        }

        [Test]
        public void It_should_return_True_and_best_match_within_Levenshtein_threshold()
        {
            // Arrange
            // "LOS ANGELOS" has a Levenshtein distance of 1 from "LOS ANGELES"
            var inputCity = "LOS ANGELOS";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(correctCity, Is.EqualTo("LOS ANGELES"));
        }

        [Test]
        public void It_should_handle_apostrophes_by_replacing_them_with_space_and_finding_match()
        {
            // Arrange
            // Input "O'FALLON" is changed to "O FALLON" before matching.
            var inputCity = "O'FALLON";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            // It returns the original city name from the hashset, not the modified input.
            Assert.That(correctCity, Is.EqualTo("O'FALLON"));
        }

        // --- Acronym Matching (for multi-word cities) ---

        [Test]
        public void It_should_match_multi_word_cities_using_first_letter_acronyms()
        {
            // Arrange
            // Input: "F W" -> Acronym "FW" matches "FORT WORTH"
            var inputCity = "F W";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(correctCity, Is.EqualTo("FORT WORTH"));
        }

        [Test]
        public void It_should_match_acronyms_for_cities_with_internal_punctuation()
        {
            // Arrange
            // "S P" matches "ST. PETERSBURG" and "ST PETERSBURG" (both 'SP' acronym)
            var inputCity = "S P";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            // Checks if the result is one of the possible correct matches
            Assert.That(new[] { "ST. PETERSBURG", "ST PETERSBURG" }, Contains.Item(correctCity));
        }


        // --- First Two Letters Matching (for single-word cities) ---

        [Test]
        public void It_should_match_single_word_cities_using_the_first_two_letters()
        {
            // Arrange
            // Input: "ARL" (single word, length > 1) -> First two letters "AR"
            var inputCity = "ARL";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(correctCity, Is.EqualTo("ARLINGTON")); // Should return the first city matching "AR"
        }

        [Test]
        public void It_should_match_on_a_two_letter_input_for_single_word_city()
        {
            // Arrange
            // Input: "DA" (single word, length > 1) -> First two letters "DA"
            var inputCity = "DA";
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(correctCity, Is.EqualTo("DALLAS"));
        }


        // --- No Match Cases ---

        [Test]
        public void It_should_return_False_and_null_when_no_match_is_found()
        {
            // Arrange
            var inputCity = "XYZZYVILLE"; // No match, no near match, no acronym/two-letter match
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(correctCity, Is.Null);
        }

        [Test]
        public void It_should_return_False_and_null_for_single_letter_input()
        {
            // Arrange
            var inputCity = "A"; // Too short for the two-letter check
            string correctCity;

            // Act
            var result = StandardizeDataloadAddress.TryMatchCityInList(inputCity, _cityHashSet, out correctCity);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(correctCity, Is.Null);
        }
    }
}