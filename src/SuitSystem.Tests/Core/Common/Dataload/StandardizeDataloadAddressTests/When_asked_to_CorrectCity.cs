using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.StandardizeDataloadAddressTests
{
    [TestFixture]
    public class When_asked_to_CorrectCity
    {
        private IReadOnlyDictionary<string, HashSet<string>> _zipToCityLookup;
        private IReadOnlyDictionary<string, HashSet<string>> _cityToStateCodeLookup;

        [SetUp]
        public void SetUp()
        {
            // Setup realistic lookup data
            _zipToCityLookup = new Dictionary<string, HashSet<string>>
            {
                // ZIP 75001 maps to DALLAS (TX) and PLANO (TX)
                { "75001", new HashSet<string> { "DALLAS", "PLANO" } },
                // ZIP 77001 maps to HOUSTON (TX) and HUESTON (TX) - typo for Levenshtein test
                { "77001", new HashSet<string> { "HOUSTON", "HUESTON" } },
                // ZIP 10001 maps only to NEW YORK (NY)
                { "10001", new HashSet<string> { "NEW YORK" } },
            };

            _cityToStateCodeLookup = new Dictionary<string, HashSet<string>>
            {
                { "DALLAS", new HashSet<string> { "TX" } },
                { "PLANO", new HashSet<string> { "TX" } },
                { "HOUSTON", new HashSet<string> { "TX" } },
                { "HUESTON", new HashSet<string> { "TX" } },
                { "NEW YORK", new HashSet<string> { "NY" } },
                { "SPRINGFIELD", new HashSet<string> { "IL", "MO" } },
            };
        }

        // --- Scenario 1: Correction via Zip Code & Name List (Priority 1) ---

        [Test]
        public void It_should_use_a_matching_name_from_name_list_if_city_matches_zip_state_constraints()
        {
            // Arrange
            var inputCity = "SOME CITY";
            var stateCode = "TX";
            var zipCode = "75001"; // Maps to DALLAS, PLANO (both TX)
            var nameList = new List<string> { "OTHER NAME", "PLANO", "THIRD NAME" }; // "PLANO" is valid
            var originalCity = "SOME CITY";

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            // Correction happens at Priority 1: Match found in nameList that is valid for ZIP/State.
            Assert.That(result, Is.EqualTo("PLANO"), "The function must return the city found in the name list if it matches the zip code constraints.");
            Assert.That(nameList, Does.Not.Contain("PLANO"), "The matched city must be removed from the name list.");
        }

        [Test]
        public void It_should_not_remove_from_name_list_if_originalCity_is_used_but_does_not_match_name_list()
        {
            // Arrange
            var inputCity = "DALLAS";
            var stateCode = "TX";
            var zipCode = "99999"; // Non-existent ZIP -> Priority 1 fails
            var originalCity = "DALLAS"; // Valid for state TX -> Priority 2 succeeds
            var nameList = new List<string> { "PLANO" }; // Does NOT match DALLAS

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("DALLAS"), "Should return originalCity after zip check fails.");
            Assert.That(nameList, Has.Count.EqualTo(1).And.Contains("PLANO"), "Name list should be unmodified.");
        }


        // --- Scenario 2: Correction via Original City & State Match (Priority 2) ---

        [Test]
        public void It_should_prioritize_originalCity_if_it_matches_state_lookup()
        {
            // Arrange
            var inputCity = "WRONG CITY"; // Initial 'city' value
            var stateCode = "TX";
            var zipCode = "77001"; // Zip maps to HOUSTON/HUESTON.
            var originalCity = "PLANO"; // This is the original input, which matches TX.

            // NOTE: The nameList contains a valid zip city ("HOUSTON") 
            // This test will FAIL because HOUSTON is found first (Priority 1).
            // To test Priority 2, the nameList must *not* contain a match.

            // Corrected Arrange to force Priority 2 check:
            var nameList = new List<string> { "NO MATCH" };

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            // Priority 1 fails (no match in nameList).
            // Priority 2 executes: originalCity "PLANO" matches state "TX".
            Assert.That(result, Is.EqualTo("PLANO"), "Should use the originalCity if it is valid for the state and no name match exists.");
            Assert.That(nameList, Has.Count.EqualTo(1).And.Contains("NO MATCH"), "Name list should be completely unmodified.");
        }

        [Test]
        public void It_should_use_originalCity_and_remove_from_name_if_originalCity_matches_name()
        {
            // Arrange
            var inputCity = "WRONG CITY";
            var stateCode = "TX";
            var zipCode = "99999";
            var originalCity = "DALLAS";
            var nameList = new List<string> { "DALLAS" };

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("DALLAS"), "Should use originalCity.");
            Assert.That(nameList, Does.Not.Contain("DALLAS"), "Matching item should be removed from name list.");
        }

        // --- Scenario 3: TryMatchCityInList using Original City (If city is empty) ---

        [Test]
        public void It_should_match_originalCity_to_zipToCityMatches_if_city_is_empty()
        {
            // Arrange
            var inputCity = ""; // Triggers the city.Length == 0 block
            var stateCode = "TX";
            var zipCode = "77001"; // Valid cities: HOUSTON, HUESTON
            var originalCity = "HOSTIN"; // Levenshtein match to HOUSTON or HUESTON
            var nameList = new List<string> { "CITY" };

            // Act
            // TryMatchCityInList(originalCity (HOSTIN), zipToCityMatches (HOUSTON, HUESTON))
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("HOUSTON"), "Should use Levenshtein match of original city against zip list.");
            Assert.That(nameList, Contains.Item("CITY"), "Name list should be preserved.");
        }

        // --- Scenario 4: Use First Zip Match (If city is empty/null and zip matches exist) ---

        [Test]
        public void It_should_default_to_the_first_zip_match_if_city_is_empty_and_no_Levenshtein_match()
        {
            // Arrange
            var inputCity = ""; // Triggers the string.IsNullOrEmpty(city) block
            var stateCode = "NY";
            var zipCode = "10001"; // Valid cities: NEW YORK
            var originalCity = "NO MATCH"; // Will not match via Levenshtein
            List<string> nameList = null;

            // Act
            // After failing Levenshtein, it hits the empty city/zipToCityMatches.Any() check
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("NEW YORK"), "Should default to the first city found for the ZIP.");
        }

        // --- Scenario 5: Correction via Comments List ---

        [Test]
        public void It_should_use_a_matching_city_from_comments_list()
        {
            // Arrange
            var inputCity = "FAIL";
            var stateCode = "TX";
            var zipCode = "75001"; // Valid cities: DALLAS, PLANO
            var originalCity = "WRONG";
            var commentsList = new List<string> { "SOME COMMENT", "DALLAS", "ANOTHER COMMENT" };

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, comments: commentsList);

            // Assert
            Assert.That(result, Is.EqualTo("DALLAS"), "Should use the first matching comment in the list.");
            Assert.That(commentsList, Does.Not.Contain("DALLAS"), "Matched comment should be removed from the comments list.");
        }

        // --- Scenario 6: Final Checks/Default Behavior ---

        [Test]
        public void It_should_return_input_city_if_it_exactly_matches_one_of_the_zip_cities()
        {
            // Arrange
            var inputCity = "PLANO"; // Exact match
            var stateCode = "TX";
            var zipCode = "75001";
            var originalCity = "GARBAGE";
            List<string> nameList = null;

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("PLANO"), "Should return the input city if it's an exact match in zip list.");
        }

        [Test]
        public void It_should_use_TryMatchCityInList_on_input_city_as_a_final_attempt()
        {
            // Arrange
            var inputCity = "DALLASSS"; // Levenshtein match to DALLAS
            var stateCode = "TX";
            var zipCode = "75001"; // Valid cities: DALLAS, PLANO
            var originalCity = "WRONG";
            List<string> nameList = null;

            // Act
            // This hits the final TryMatchCityInList(city (DALLASSS), zipToCityMatches (DALLAS, PLANO))
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("DALLAS"), "Should use Levenshtein match of the input city against zip list.");
        }

        [Test]
        public void It_should_return_input_city_if_all_correction_attempts_fail()
        {
            // Arrange
            var inputCity = "UNKNOWN"; // No match anywhere
            var stateCode = "TX";
            var zipCode = "75001"; // Valid cities: DALLAS, PLANO
            var originalCity = "GARBAGE";
            List<string> nameList = null;

            // Act
            var result = StandardizeDataloadAddress.CorrectCity(
                inputCity, stateCode, zipCode, _zipToCityLookup, originalCity, _cityToStateCodeLookup, nameList);

            // Assert
            Assert.That(result, Is.EqualTo("UNKNOWN"), "Should return the initial input city if no correction is possible.");
        }
    }
}