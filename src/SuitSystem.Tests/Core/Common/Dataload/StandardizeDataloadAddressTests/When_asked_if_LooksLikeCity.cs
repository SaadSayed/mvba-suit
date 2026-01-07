using System;
using System.Collections.Generic;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload.StandardizeDataloadAddressTests
{
    [TestFixture]
    public class When_asked_if_LooksLikeCity
    {



        // Mock data for City -> State lookup (Case-insensitive city key)
        private static readonly IReadOnlyDictionary<string, HashSet<string>> CityToStateCodeLookup =
            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
            {
            { "NEW YORK", new HashSet<string> { "NY", "NJ" } },
            { "LOS ANGELES", new HashSet<string> { "CA" } },
            { "HOUSTON", new HashSet<string> { "TX" } },
            { "TORONTO", new HashSet<string> { "ON" } }
            };

        // Mock data for Zip -> City lookup (Case-sensitive zip key for realism)
        private static readonly IReadOnlyDictionary<string, HashSet<string>> ZipToCityLookup =
            new Dictionary<string, HashSet<string>>
            {
            { "10001", new HashSet<string> { "New York City", "Manhattan" } },
            { "77001", new HashSet<string> { "Houston", "HOU" } },
            { "L0L0L0", new HashSet<string> { "Small Canadian Town" } }
            };

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void LooksLikeCity_ReturnsFalse_ForNullOrEmptyInput(string str)
        {
            // Arrange/Act
            var result = StandardizeDataloadAddress.LooksLikeCity(str, CityToStateCodeLookup, ZipToCityLookup, "NY", "10001");

            // Assert
            Assert.That(result, Is.False, $"Input: '{str}' should be rejected.");
        }

        [Test]
        [TestCase("City123")]
        [TestCase("City-Name")]
        [TestCase("City!")]
        [TestCase("555 City")]
        public void LooksLikeCity_ReturnsFalse_ForInputWithNonLettersOrSpaces(string str)
        {
            // Arrange/Act
            var result = StandardizeDataloadAddress.LooksLikeCity(str, CityToStateCodeLookup, ZipToCityLookup, "NY", "10001");

            // Assert
            Assert.That(result, Is.False, $"Input: '{str}' should be rejected for containing invalid characters.");
        }

        // --- City-to-State Lookup Tests ---

        [Test]
        public void LooksLikeCity_ReturnsTrue_WhenCityMatchesStateExactly()
        {
            // Case: City "New York" is found in the lookup and associated with the state "NY".
            var result = StandardizeDataloadAddress.LooksLikeCity("New York", CityToStateCodeLookup, ZipToCityLookup, "NY", "99999");

            Assert.That(result, Is.True, "Should return true because 'New York' is mapped to 'NY'.");
        }

        [Test]
        public void LooksLikeCity_ReturnsTrue_WhenCityMatchesStateExactly_CaseInsensitive()
        {
            // Case: City "new york" should match the lookup key "NEW YORK" and state "NY".
            var result = StandardizeDataloadAddress.LooksLikeCity("new york", CityToStateCodeLookup, ZipToCityLookup, "nY", "99999");

            Assert.That(result, Is.True, "Should return true for case-insensitive city and state match.");
        }

        [Test]
        public void LooksLikeCity_ReturnsTrue_WhenCityIsKnownAndStateIsUS_ButStateDoesNotMatchCityList()
        {
            // Case: City "Los Angeles" is known (in lookup), but "NY" is the state code.
            // "NY" is a US state, triggering the "State.GetFor().Country == Country.UnitedStates" logic.
            var result = StandardizeDataloadAddress.LooksLikeCity("Los Angeles", CityToStateCodeLookup, ZipToCityLookup, "NY", "99999");

            Assert.That(result, Is.True, "Should return true because the city is known and the given state (NY) is US.");
        }

        [Test]
        public void LooksLikeCity_ReturnsTrue_WhenCityIsKnownAndStateIsCanadian_AndStateMatchesCityList()
        {
            // Case: City "Toronto" is known, and the state is "ON". This is a valid match (Check 2a).
            // The country check (Check 2b) is bypassed because 2a returned true.
            var result = StandardizeDataloadAddress.LooksLikeCity("Toronto", CityToStateCodeLookup, ZipToCityLookup, "NY", "99999", localStateCode: "ON");

            Assert.That(result, Is.True, "Should return true because 'Toronto' is explicitly mapped to 'ON', validating the exact city/state match (Check 2a).");
        }

        [Test]
        public void LooksLikeCity_ReturnsFalse_WhenCityIsKnown_NonUSStateDoesNotMatch()
        {
            // Case: City "Toronto" (known), but the state is "QC" (Quebec). 
            // 2a fails ('QC' is not 'ON'). 2b fails ('QC' is not US). Result should be false.
            var result = StandardizeDataloadAddress.LooksLikeCity("Toronto", CityToStateCodeLookup, ZipToCityLookup, "NY", "99999", localStateCode: "QC");

            Assert.That(result, Is.False, "Should return false because the city is known, but the state (QC) is not US and does not match the city's expected state list (ON).");
        }

        [Test]
        public void LooksLikeCity_ReturnsFalse_WhenCityIsUnknown()
        {
            // Case: City "UnknownCity" is not in the lookup.
            var result = StandardizeDataloadAddress.LooksLikeCity("UnknownCity", CityToStateCodeLookup, ZipToCityLookup, "NY", "99999");

            Assert.That(result, Is.False, "Should return false because city is not found in lookup and no zip code lookup is possible (zip is mock).");
        }

        // --- Zip-to-City Lookup Tests (When City-to-State Fails) ---

        [Test]
        public void LooksLikeCity_ReturnsTrue_ZipMatch_FirstThreeCharacters()
        {
            // Case: str="hou", zip="77001". "Houston" in zip lookup starts with "hou". str.Length >= 3 is true.
            var result = StandardizeDataloadAddress.LooksLikeCity("hou", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "77001");

            Assert.That(result, Is.True, "Should return true because 'hou' matches 'Houston' in the zip lookup by first 3 chars.");
        }

        [Test]
        public void LooksLikeCity_ReturnsTrue_ZipMatch_FirstAndLastCharacters()
        {
            // Case: str="Houstn", zip="77001". "H" and "n" match "Houston". Length < 3 check is skipped.
            var result = StandardizeDataloadAddress.LooksLikeCity("Houstn", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "77001");

            Assert.That(result, Is.True, "Should return true because 'Houstn' matches 'Houston' in the zip lookup by first and last chars.");
        }

        [Test]
        public void LooksLikeCity_ReturnsTrue_ZipMatch_FirstAndLastCharacters_ShortString()
        {
            // Case: str="HOU", zip="77001". "H" and "U" match "HOU" in the zip lookup.
            var result = StandardizeDataloadAddress.LooksLikeCity("HOU", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "77001");

            Assert.That(result, Is.True, "Should return true because 'HOU' matches 'HOU' in the zip lookup by first and last chars (H and U).");
        }

        [Test]
        public void LooksLikeCity_ReturnsFalse_WhenZipMatchFailsBothShortStringChecks()
        {
            // Case: str="Ho", zip="77001". 
            // 3a fails (length 2). 3b fails (ends in 'o', but lookup cities end in 'n'/'U'). 
            // Result should be FALSE.
            var result = StandardizeDataloadAddress.LooksLikeCity("Ho", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "77001");

            Assert.That(result, Is.False, "Should return false because the input 'Ho' does not match any city in the zip lookup by either the first 3 chars rule or the first/last char rule.");
        }

        [Test]
        public void LooksLikeCity_ReturnsFalse_WhenZipCodeIsNotFound()
        {
            // Case: Unknown zip code "99999" (not in mock data).
            var result = StandardizeDataloadAddress.LooksLikeCity("Houston", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "99999");

            Assert.That(result, Is.False, "Should return false because the city is unknown and the zip code is not found in the zip lookup.");
        }

        [Test]
        public void LooksLikeCity_ReturnsFalse_WhenCityNameIsTooShortAndNoMatch()
        {
            // Case: str="H", zip="77001". First 3 char check fails. First/Last char check: 'H' starts, but 'HOUSTON' ends with 'N'. No match.
            var result = StandardizeDataloadAddress.LooksLikeCity("H", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "77001");

            Assert.That(result, Is.False, "Should return false because 'H' fails both zip lookup criteria.");
        }

        // --- Parameter Overload Tests (localStateCode and localZipCode) ---

        [Test]
        public void LooksLikeCity_UsesLocalStateCode_WhenProvided()
        {
            // Base state is NY (US), but localStateCode is QC (Canada).
            // City "New York" is known in the city lookup. This test verifies that providing a non-matching, non-US localStateCode ("QC")
            // causes the city lookup (Check 2) to fail. We ensure the zip lookup (Check 3) also fails by using a mismatched zip.

            // Using base zip "77001" (cities: "Houston", "HOU") ensures Check 3 fails for input "New York".
            var result = StandardizeDataloadAddress.LooksLikeCity("New York", CityToStateCodeLookup, ZipToCityLookup, "NY", "77001", localStateCode: "QC");

            Assert.That(result, Is.False, "Should use 'QC' (Canada) and thus fail the US country check (2b), fail the exact state match (2a), and also fail the zip lookup (3a/3b).");
        }

        [Test]
        public void LooksLikeCity_UsesLocalZipCode_WhenProvided()
        {
            // Base zip is 10001 (NY), but localZipCode is L0L0L0 (Canadian zip).
            // The city "Small Canadian Town" is in the L0L0L0 zip lookup.
            var result = StandardizeDataloadAddress.LooksLikeCity("Small Canadian Town", CityToStateCodeLookup, ZipToCityLookup, "ZZ", "10001", localZipCode: "L0L0L0");

            Assert.That(result, Is.True, "Should use the localZipCode 'L0L0L0' and find the city match.");
        }
    }
}
