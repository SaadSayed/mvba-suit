using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class StandardizeDataloadAddress : RequestHandler<StandardizeDataloadAddress.Request, StandardizeDataloadAddress.DataloadAddress>
    {
        private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

        private static readonly Lazy<Regex> _careOfAbbreviationRegex = new Lazy<Regex>(() => new Regex(
            @"^c[\\/][O0]\s*[a-z]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled,
            RegexTimeout));

        private static readonly Lazy<Regex> _ukPostalCodeRegex = new Lazy<Regex>(() => new Regex(
            @"[A-Z]{1,2}\d[A-Z\d]? ?\d[A-Z]{2}$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled,
            RegexTimeout));

        private static readonly Lazy<Regex> _canadianPostalCodeRegex = new Lazy<Regex>(() => new Regex(
            "[ABCEGHJ-NPRSTVXY][0-9][ABCEGHJ-NPRSTV-Z]( |-)?[0-9](-)?[ABCEGHJ-NPRSTV-Z][0-9]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled,
            RegexTimeout));

        private static readonly Lazy<StringMatchGroup> _endingStateNameMatches = new Lazy<StringMatchGroup>(() =>
            new StringMatchGroup(State.GetAll()
                .Where(x => x.Country == Country.UnitedStates)
                .Select(x => x.Description)
                .Select(x => new StringMatch { Text = x, MatchType = StringMatchType.EndsWith })
            )
        );

        private static bool LooksLikeStateCode([CanBeNull] string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }

            var state = State.GetFor(str);
            if (state is null)
            {
                return false;
            }

            if (state.Country != Country.UnitedStates)
            {
                return false;
            }

            return true;
        }

        public static bool LooksLikeCity(string str, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup, IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup, string stateCode, string zipCode, string localStateCode = null, string localZipCode = null)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }

            // Check 1: Must contain only letters and spaces
            if (str.Any(x => !char.IsLetter(x) && x != ' '))
            {
                return false;
            }

            if (localStateCode is null)
            {
                localStateCode = stateCode;
            }

            // Check 2: City to State Lookup
            if (!string.IsNullOrEmpty(localStateCode) && cityToStateCodeLookup.TryGetValue(str.ToUpper(), out var states))
            {
                // Sub-Check 2a: City matches state
                if (states.Any(x => x.Equals(localStateCode, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }

                // Sub-Check 2b: City is known, and state is in US (allows city name flexibility)
                if (State.GetFor(localStateCode)?.Country == Country.UnitedStates)
                {
                    return true;
                }
            }

            if (localZipCode is null)
            {
                localZipCode = zipCode;
            }

            // Check 3: Zip to City Lookup
            if (!string.IsNullOrEmpty(localZipCode))
            {
                if (zipToCityLookup.TryGetValue(localZipCode, out var matches))
                {
                    // Optimization: Pre-calculate substrings outside the inner Any() loop for checks 3a and 3b 
                    // to avoid redundant allocations on every iteration, and switch to OrdinalIgnoreCase.

                    // Sub-Check 3a: Match based on first 3 characters
                    if (str.Length >= 3)
                    {
                        var prefix3 = str.Substring(0, 3);
                        if (matches.Any(x => x.StartsWith(prefix3, StringComparison.OrdinalIgnoreCase)))
                        {
                            return true;
                        }
                    }

                    // Sub-Check 3b: Match based on first and last characters
                    var startChar = str.Substring(0, 1);
                    var endChar = str.Substring(str.Length - 1, 1);

                    if (matches.Any(x => x.StartsWith(startChar, StringComparison.OrdinalIgnoreCase) && x.EndsWith(endChar, StringComparison.OrdinalIgnoreCase)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Removes a standard 5-digit zip code from the end of an address string, 
        /// optimizing performance by reducing string allocations/copies.
        /// </summary>
        /// <param name="s">The input address string.</param>
        /// <param name="localZipCode">Outputs the extracted 5-digit zip code, or null if none is found.</param>
        /// <returns>The address string with the zip code and preceding separators removed.</returns>
        public static string RemoveTrailingZipCode(string s, [CanBeNull] out string localZipCode)
        {
            localZipCode = null;
            if (string.IsNullOrEmpty(s)) return s;

            var endIndex = s.Length;

            // 1. Trim trailing hyphens by adjusting endIndex, avoiding string copy (O(1) approach for adjustment)
            while (endIndex > 0 && s[endIndex - 1] == '-')
            {
                endIndex--;
            }

            // If the remaining string is shorter than 5 characters, it can't contain a zip code.
            if (endIndex < 5)
            {
                // If hyphens were trimmed, return the hyphen-trimmed string (one allocation).
                // If no hyphens were trimmed, return the original string (no allocation).
                return s.Substring(0, endIndex);
            }

            var potentialZipStart = endIndex - 5;
            var isZip = true;

            // 2. Check if the 5 characters at the end are all digits, avoiding string copy/Linq
            for (var i = 0; i < 5; i++)
            {
                if (!char.IsDigit(s[potentialZipStart + i]))
                {
                    isZip = false;
                    break;
                }
            }

            if (isZip)
            {
                // 3. Zip code found: Extract it (one allocation) and determine new address length.
                localZipCode = s.Substring(potentialZipStart, 5);

                var newEndIndex = potentialZipStart;

                // 4. Trim preceding spaces or commas by adjusting newEndIndex, avoiding string copy
                while (newEndIndex > 0 && (s[newEndIndex - 1] == ' ' || s[newEndIndex - 1] == ','))
                {
                    newEndIndex--;
                }

                // 5. Return the final address (one allocation for the final result)
                return s.Substring(0, newEndIndex);
            }

            // 6. No zip found. Return the string trimmed of hyphens (one allocation if hyphens were present).
            if (endIndex < s.Length)
            {
                return s.Substring(0, endIndex);
            }

            // Otherwise, return the original string unchanged (no allocation).
            return s;
        }
        private static string RemoveTrailingUsaOrNonUs(string part)
        {
            if (part.Length > 3)
            {
                if (" ,".Contains(part.Substring(part.Length - "usa".Length - 1, 1)))
                {
                    var potentialUsa = part.Substring(part.Length - "usa".Length);
                    if (potentialUsa.Equals("usa", StringComparison.InvariantCultureIgnoreCase))
                    {
                        part = part.Substring(0, part.Length - "usa".Length).TrimEnd(' ', ',');
                    }
                }

                if (part.Length > "(usa)".Length)
                {
                    if (" ,".Contains(part.Substring(part.Length - "nonus".Length - 1, 1)))
                    {
                        var potential = part.Substring(part.Length - "nonus".Length);
                        if (potential.Equals("nonus", StringComparison.InvariantCultureIgnoreCase))
                        {
                            part = part.Substring(0, part.Length - "nonus".Length).TrimEnd(' ', ',');
                        }
                        else if (potential.Equals("(usa)", StringComparison.InvariantCultureIgnoreCase))
                        {
                            part = part.Substring(0, part.Length - "(usa)".Length).TrimEnd(' ', ',');
                        }
                    }
                }
            }

            return part;
        }
        
        private static string CleanString(string p,
            ICollection<AddressPartAndTypes> parts,
            StringMatchGroup undeliverableStringMatches,
            int lineNumber,
            Notification notification,
            string zipPlus,
            ref bool isReturn)
        {
            var part = CheckForAndPossiblyRemoveUndeliverableString(p, zipPlus, undeliverableStringMatches, lineNumber, notification, ref isReturn);
            if (part.Length >= 3)
            {
                if (part.Equals("usa", StringComparison.CurrentCultureIgnoreCase))
                {
                    part = "";
                }
                else
                {
                    part = RemoveTrailingUsaOrNonUs(part);
                    if (part.Length > 3 && _careOfAbbreviationRegex.Value.IsMatch(part))
                    {
                        part = "%" + part.Substring(3);
                    }
                    else if (part.Length == 5)
                    {
                        if (part.All(x => x == '0') || part.All(x => x == '9'))
                        {
                            part = "";
                            // 'default' zip codes
                        }
                    }
                }
            }

            return part;
        }
        private static IEnumerable<string> GetMultiplePartsIfAny(
            string part,
            string originalCity,
            string zipCodeParameter,
            string zipPlusParameter,
            string stateCodeParameter,
            IReadOnlyDictionary<string, string> cityZipToStateCodeLookup,
            IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup,
            IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup,
            StringMatchGroup careOfStringMatches,
            StringMatchGroup addressStringMatches,
            StringMatchGroup commentStringMatches,
            int lineNumber,
            Notification notification)
        {
            if (LooksLikeCareOf(part, careOfStringMatches, lineNumber, notification))
            {
                return new[] { part };
            }

            if (part.IndexOf(';') != -1)
            {
                return part.Split(';').Select(x => x.Trim());
            }

            if (!LooksLikeCityStateZip(part, addressStringMatches, lineNumber, notification, commentStringMatches, cityToStateCodeLookup, zipPlusParameter, cityZipToStateCodeLookup, originalCity, zipToCityLookup, stateCodeParameter, zipCodeParameter))
            {
                return new[] { part };
            }

            var originalPart = part;

            part = RemoveTrailingUsaOrNonUs(part);
            part = RemoveTrailingStateCodeOrStateName(part, out var localStateCode1, out _, lineNumber, notification, cityToStateCodeLookup);
            // b/c LONGVIEW TX 78663, TX
            part = RemoveTrailingZipPlus(part, out var localZipPlus, zipPlusParameter);
            // Assumes RemoveTrailingZipCode is accessible
            part = RemoveTrailingZipCode(part, out var localZipCode);
            if (!(localZipPlus is null) && localZipCode is null)
            {
                return new[] { originalPart };
                // passed away in 2000
            }

            part = RemoveTrailingStateCodeOrStateName(part, out var localStateCode2, out _, lineNumber, notification, cityToStateCodeLookup);
            var subParts = new List<string>();
            if (!(localZipPlus is null))
            {
                subParts.Add(localZipPlus);
            }

            if (!(localZipCode is null))
            {
                subParts.Add(localZipCode);
            }

            if (!(localStateCode1 is null) || !(localStateCode2 is null))
            {
                subParts.Add(localStateCode2 ?? localStateCode1);
            }

            if (LooksLikeCity(part, cityToStateCodeLookup, zipToCityLookup, stateCodeParameter, zipCodeParameter, localStateCode: localStateCode2 ?? localStateCode1, localZipCode: localZipCode))
            {
                subParts.Add(part);
                part = "";
            }
            else if (originalCity.Length > 0 && part == originalCity)
            {
                subParts.Add(originalCity);
                part = part.Substring(0, part.Length - originalCity.Length).TrimEnd(' ');
            }

            if (part.Length > 0)
            {
                subParts.Add(part);
            }

            subParts.Reverse();
            return subParts;
        }

        private static DataloadAddress Standardize(
            string name1,
            IEnumerable<string> addressLines,
            [CanBeNull] string city,
            [CanBeNull] string stateCode,
            [CanBeNull] string zipCode,
            [CanBeNull] string zipPlus,
            IReadOnlyDictionary<string, string> cityZipToStateCodeLookup,
            IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup,
            IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup,
            StringMatchGroup addressStringMatches,
            StringMatchGroup commentStringMatches,
            StringMatchGroup careOfStringMatches,
            StringMatchGroup businessStringMatches,
            StringMatchGroup undeliverableStringMatches,
            StringMatchGroup foreignAddressStringMatches,
            int lineNumber,
            Notification notification)
        {
            if (zipPlus == "0000")
            {
                zipPlus = "";
            }

            var isReturn = false;
            var originalCity = city ?? "";
            var originalZipPlus = zipPlus ?? "";

            var parts = new List<AddressPartAndTypes>();

            var anyNonZeroZipCodeDigits = zipCode?.Where(char.IsDigit).Any(x => x != '0') ?? false;

            string comment = null;
            var commentSymbolIndex = name1.IndexOfAny(new[] { '*', '>' });
            if (commentSymbolIndex != -1)
            {
                comment = name1.Substring(commentSymbolIndex);
                name1 = name1.Substring(0, commentSymbolIndex);
            }

            // they sometimes shift the columns to the left when columns are empty
            foreach(var part in new[] { comment }.Concat(addressLines).Concat(new[] { city, stateCode, zipCode, zipPlus })
                .Select(x => x?.Trim(' ', ',').EmptyToNull()) // typos
                .Where(x => !(x is null))
                .SelectMany(x=> GetMultiplePartsIfAny(x, originalCity, zipCode, zipPlus, stateCode, cityZipToStateCodeLookup, cityToStateCodeLookup, zipToCityLookup, careOfStringMatches, addressStringMatches, commentStringMatches, lineNumber, notification))
                .Select(x=> CleanString(x, parts, undeliverableStringMatches, lineNumber, notification, zipPlus, ref isReturn))
                .Select(x => x.EmptyToNull())
                .Where(x => !(x is null))
                .Reverse() // go in order of stateCode, city, street so that street suffixes like CT aren't interpreted as state codes
                .Distinct() // city, state, zip also in address line
                .Select(x => new AddressPartAndTypes(x)))
            {
                parts.Add(part);
            }

            SetPartTypes(parts, addressStringMatches, lineNumber, notification, commentStringMatches, name1, careOfStringMatches, businessStringMatches, cityToStateCodeLookup, zipCode, foreignAddressStringMatches, city, originalZipPlus);

            var name = new List<string>();
            name1 = CheckForAndPossiblyRemoveUndeliverableString(name1, zipPlus, undeliverableStringMatches, lineNumber, notification, ref isReturn) ?? "";
            var careOf = new List<string>();
            var comments = new List<string>();
            var street = new List<string>();
            city = "";
            stateCode = "";
            zipCode = "";
            zipPlus = "";

            foreach (var part in parts)
            {
                switch (part.PartTypes.First())
                {
                    case PartType.Name:
                        name.Insert(0, part.Part);
                        break;
                    case PartType.NameContinuation:
                        name1 = name1 + " " + part.Part;
                        break;
                    case PartType.Comment:
                        comments.Insert(0, part.Part);
                        break;
                    case PartType.CareOf:
                        careOf.Insert(0, part.Part);
                        break;
                    case PartType.Street:
                        street.Insert(0, part.Part);
                        break;
                    case PartType.ForeignAddress:
                        street.Insert(0, part.Part);
                        break;
                    case PartType.City:
                        city = part.Part;
                        break;
                    case PartType.State:
                        stateCode = part.Part;
                        if (stateCode.Length > 2)
                        {
                            var potentialState = State.GetFor(part.Part);
                            if (!(potentialState is null))
                            {
                                stateCode = potentialState.StateCode;
                            }
                        }

                        break;
                    case PartType.ZipCode:
                        zipCode = part.Part;
                        break;
                    case PartType.ZipPlus:
                        zipPlus = part.Part;
                        break;
                    case PartType.BusinessName:
                        name.Add(part.Part);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            if (anyNonZeroZipCodeDigits)
            {
                if (zipToCityLookup.TryGetValue(zipCode, out var citiesForZip))
                {
                    var states = citiesForZip
                        .Where(x => cityZipToStateCodeLookup.ContainsKey(x + zipCode))
                        .Select(x => cityZipToStateCodeLookup[x + zipCode])
                        .Distinct()
                        .ToList();
                    var matchedCityInList = TryMatchCityInList(city, citiesForZip, out _);
                    if (states.Count == 1 && (city.Length == 0 || matchedCityInList))
                    {
                        stateCode = states[0];
                    }
                    else
                    {
                        states = citiesForZip
                            .Where(cityToStateCodeLookup.ContainsKey)
                            .SelectMany(x => cityToStateCodeLookup[x])
                            .Distinct()
                            .ToList();
                        if (states.Count == 1 && (city.Length == 0 || matchedCityInList))
                        {
                            stateCode = states[0];
                        }
                    }
                }

                city = CorrectCity(city, stateCode, zipCode, zipToCityLookup, originalCity, cityToStateCodeLookup, name, comments);
            }

            if (city.Length == 0 && originalCity.Length > 0 &&
                (stateCode.Length > 0 || cityToStateCodeLookup.ContainsKey(originalCity.ToUpper())) &&
                (name.Contains(originalCity) || comments.Contains(originalCity)))
            {
                city = originalCity;
                name.Remove(originalCity);
                comments.Remove(originalCity);
            }
            else if (city.Length > 0 && city != originalCity)
            {
                name.Remove(originalCity);
                comments.Remove(originalCity);
            }

            if (city.Length > 0 && stateCode.Length == 0)
            {
                if (zipCode.Length == 5 && cityZipToStateCodeLookup.TryGetValue(city.ToUpper() + zipCode, out var stateMatch))
                {
                    stateCode = State.GetFor(stateMatch)?.StateCode;
                }
                else if (cityToStateCodeLookup.TryGetValue(city.ToUpper(), out var stateMatches) && stateMatches.Count == 1)
                {
                    stateCode = State.GetFor(stateMatches.First()).StateCode;
                }
            }

            if (name.Any())
            {
                var nameCont = name.FirstOrDefault(x => LooksLikeNameContinuation(name1, x, careOfStringMatches, lineNumber, notification, businessStringMatches, addressStringMatches, commentStringMatches));
                while (!(nameCont is null))
                {
                    name1 = (name1 + " " + nameCont).Trim();
                    name.Remove(nameCont);
                    nameCont = name.FirstOrDefault(x => LooksLikeNameContinuation(name1, x, careOfStringMatches, lineNumber, notification, businessStringMatches, addressStringMatches, commentStringMatches));
                }
            }

            var name2 = string.Join(", ", name);
            if (name2.Length == 0 && !street.Any())
            {
                isReturn = true;
            }

            if (careOf.Any())
            {
                // put in name2 b/c Aeridy wants them combined
                var strCareOf = string.Join(", ", careOf);
                if (string.IsNullOrEmpty(name2))
                {
                    name2 = strCareOf;
                }
                else
                {
                    name2 = strCareOf + "; " + name2;
                }

                careOf.Clear();
            }

            var dataloadAddress = new DataloadAddress
            {
                Name1 = name1,
                Name2 = name2,
                Address = new Address
                {
                    Street = street.Join(", ").Replace(" CANA, DA,", " CANADA,"),
                    City = city,
                    State = stateCode,
                    ZipCode = zipCode,
                    ZipPlus = zipPlus
                },
                IsReturn = isReturn
            };
            if (comments.Any())
            {
                var strComments = string.Join(", ", comments);
                dataloadAddress.Comments = strComments;
                comments.Clear();
            }

            return dataloadAddress;
        }

        private static void SetPartTypes(IReadOnlyList<AddressPartAndTypes> addressPartAndTypes, StringMatchGroup addressStringMatches, int lineNumber, Notification notification, StringMatchGroup commentStringMatches, string name1, StringMatchGroup careOfStringMatches, StringMatchGroup businessStringMatches, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup, string zipCode, StringMatchGroup foreignAddressStringMatches, string city, string originalZipPlus)
        {
            var haveStreet = false;
            var haveCity = false;
            var haveState = false;
            var haveZipCode = false;
            var haveForeign = false;

            // --- Optimization 1: Pre-calculate list bounds/references outside the loop. ---
            var lastPart = addressPartAndTypes.Count > 0 ? addressPartAndTypes[addressPartAndTypes.Count - 1] : null;
            var cityContainsAlphaOrSpace = !string.IsNullOrEmpty(city) && HasAlphaOrSpace(city);

            foreach (var part in addressPartAndTypes)
            {
                // Optimization 2: Efficiently check if it's the last part.
                var isLastPart = ReferenceEquals(part, lastPart);
                var looksLikeStreet = LooksLikeStreet(part.Part, addressStringMatches, lineNumber, notification, commentStringMatches);

                // --- TYPE ASSIGNMENT LOGIC (First Pass) ---

                if (LooksLikeNameContinuation(haveStreet && isLastPart && !looksLikeStreet ? name1 : "", part.Part, careOfStringMatches, lineNumber, notification, businessStringMatches, addressStringMatches, commentStringMatches))
                {
                    part.PartTypes.Add(PartType.NameContinuation);
                }

                if (LooksLikeBusiness(part.Part, businessStringMatches, lineNumber, notification))
                {
                    part.PartTypes.Add(PartType.BusinessName);
                }

                if (LooksLikeCareOf(part.Part, careOfStringMatches, lineNumber, notification))
                {
                    part.PartTypes.Add(PartType.CareOf);
                }

                if (!haveZipCode && LooksLikeForeignAddress(part.Part, cityToStateCodeLookup, zipCode, foreignAddressStringMatches, lineNumber, notification))
                {
                    part.PartTypes.Add(PartType.ForeignAddress);
                    haveForeign = true;
                }
                else if (looksLikeStreet)
                {
                    haveStreet = true;
                    part.PartTypes.Add(PartType.Street);
                }

                // --- Optimization 3: City lookup uses allocation-efficient helper. ---
                var partPartCleaned = CleanPartForCityLookup(part.Part);

                if ((!haveCity && (haveState || haveZipCode) && cityToStateCodeLookup.ContainsKey(partPartCleaned)) ||
                    (part.Part == city && cityContainsAlphaOrSpace))
                {
                    haveCity = true;
                    part.PartTypes.Add(PartType.City);
                }

                if (LooksLikeStateCode(part.Part))
                {
                    haveState = true;
                    part.PartTypes.Add(PartType.State);
                }

                // ReSharper disable once PossibleNullReferenceException
                // --- Optimization 4: Zip code check uses manual loop helper. ---
                if (!haveZipCode && part.Part.Length == 5 && IsZipLike(part.Part)) // Replaces LINQ All
                {
                    haveZipCode = true;
                    part.PartTypes.Add(PartType.ZipCode);
                }
                else if ((part.Part.Length == 4 && IsZipPlusLike(part.Part)) || part.Part == originalZipPlus) // Replaces LINQ All and Substring
                {
                    part.PartTypes.Add(PartType.ZipPlus);
                }

                if (LooksLikeComment(part.Part, commentStringMatches, lineNumber, notification))
                {
                    part.PartTypes.Add(PartType.Comment);
                }

                if (part.PartTypes.Count == 0 && !haveForeign && isLastPart)
                {
                    part.PartTypes.Add(PartType.Name);
                }

                // --- TYPE CONFLICT RESOLUTION LOGIC ---
                // LINQ All/Any checks are left here but are performed on the small PartTypes collection. 
                // If PartTypes is usually 1-3 items, this overhead is minimal compared to the string processing above.
                if (part.PartTypes.Count > 1)
                {
                    // alphabetical parts and alphabetical by first part
                    if (part.PartTypes.All(x => x == PartType.BusinessName || x == PartType.CareOf))
                    {
                        part.PartTypes.Remove(PartType.BusinessName);
                    }
                    else if (part.PartTypes.All(x => x == PartType.BusinessName || x == PartType.City))
                    {
                        part.PartTypes.Remove(PartType.BusinessName);
                    }
                    else if (part.PartTypes.All(x => x == PartType.BusinessName || x == PartType.NameContinuation))
                    {
                        part.PartTypes.Remove(PartType.BusinessName);
                    }
                    else if (part.PartTypes.All(x => x == PartType.CareOf || x == PartType.NameContinuation))
                    {
                        part.PartTypes.Remove(PartType.NameContinuation);
                    }
                    else if (part.PartTypes.All(x => x == PartType.CareOf || x == PartType.Comment))
                    {
                        part.PartTypes.Remove(PartType.CareOf);
                    }
                    else if (part.PartTypes.All(x => x == PartType.CareOf || x == PartType.ForeignAddress))
                    {
                        part.PartTypes.Remove(PartType.ForeignAddress);
                    }
                    else if (part.PartTypes.All(x => x == PartType.CareOf || x == PartType.Street))
                    {
                        part.PartTypes.Remove(PartType.Street);
                    }
                    else if (part.PartTypes.All(x => x == PartType.City || x == PartType.ForeignAddress))
                    {
                        // saskatoon
                        part.PartTypes.Remove(PartType.City);
                    }
                    else if (part.PartTypes.All(x => x == PartType.City || x == PartType.NameContinuation))
                    {
                        // SYLVIA
                        part.PartTypes.Remove(PartType.City);
                    }
                    else if (part.PartTypes.All(x => x == PartType.City || x == PartType.State))
                    {
                        // TX
                        part.PartTypes.Remove(PartType.City);
                    }
                    else if (part.PartTypes.All(x => x == PartType.City || x == PartType.Street))
                    {
                        part.PartTypes.Remove(PartType.Street);
                    }
                    else if (part.PartTypes.All(x => x == PartType.ForeignAddress || x == PartType.NameContinuation))
                    {
                        part.PartTypes.Remove(PartType.ForeignAddress);
                    }
                    else if (part.PartTypes.All(x => x == PartType.Street || x == PartType.ZipCode))
                    {
                        part.PartTypes.Remove(PartType.Street);
                    }
                    else if (part.PartTypes.All(x => x == PartType.Street || x == PartType.ZipPlus))
                    {
                        part.PartTypes.Remove(PartType.Street);
                    }
                    else if (part.PartTypes.All(x => x == PartType.BusinessName || x == PartType.CareOf || x == PartType.Street))
                    {
                        part.PartTypes.Clear();
                        part.PartTypes.Add(PartType.BusinessName);
                    }
                }
            }

            // --- FOREIGN ADDRESS FIXUP (Second Pass) ---

            // The original uses .Any() which is fine outside the main loop, but we can simplify to a bool flag
            // to potentially avoid another list iteration if haveForeign is sufficient, though the original code
            // is ensuring the ForeignAddress type was actually assigned to *some* part. Let's keep the .Any() 
            // for correctness unless profiling proves it to be slow.
            if (addressPartAndTypes.Any(x => x.PartTypes.Contains(PartType.ForeignAddress)))
            {
                var lastStreet = addressPartAndTypes.LastOrDefault(x => x.PartTypes.Contains(PartType.Street));
                foreach (var part in addressPartAndTypes)
                {
                    if (ReferenceEquals(part, lastStreet))
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        part.PartTypes.Clear();
                        part.PartTypes.Add(PartType.ForeignAddress);
                        break;
                    }

                    if (!part.PartTypes.Any())
                    {
                        part.PartTypes.Add(PartType.ForeignAddress);
                        continue;
                    }

                    if (part.PartTypes.Contains(PartType.ForeignAddress))
                    {
                        part.PartTypes.Clear();
                        part.PartTypes.Add(PartType.ForeignAddress);
                        continue;
                    }

                    if (!part.PartTypes.Any(x => x == PartType.Street || x == PartType.City || x == PartType.State || x == PartType.ZipCode))
                    {
                        continue;
                    }

                    part.PartTypes.Clear();
                    part.PartTypes.Add(PartType.ForeignAddress);
                }
            }

            // --- FINAL PASS: ASSIGN UNTYPED PARTS ---

            for (var i = 0; i < addressPartAndTypes.Count; i++)
            {
                if (addressPartAndTypes[i].PartTypes.Any())
                {
                    if (addressPartAndTypes[i].PartTypes.Count > 1)
                    {
                        addressPartAndTypes[i].PartTypes.Clear();
                        addressPartAndTypes[i].PartTypes.Add(PartType.Comment);
                    }

                    continue;
                }

                if (i > 0 && addressPartAndTypes[i - 1].PartTypes.Contains(PartType.State))
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.City);
                }
                else if (i > 0 && i < addressPartAndTypes.Count - 1 &&
                         addressPartAndTypes[i - 1].PartTypes.Contains(PartType.ZipCode) &&
                         addressPartAndTypes[i + 1].PartTypes.Contains(PartType.Street))
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.City);
                }
                else if (i > 0 && i < addressPartAndTypes.Count - 1 &&
                         addressPartAndTypes[i - 1].PartTypes.Contains(PartType.City) &&
                         addressPartAndTypes[i + 1].PartTypes.Contains(PartType.Street))
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.Street);
                }
                else if (i > 0 && i < addressPartAndTypes.Count - 1 &&
                         addressPartAndTypes[i - 1].PartTypes.Contains(PartType.ZipCode) &&
                         addressPartAndTypes[i + 1].PartTypes.Contains(PartType.City))
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.State);
                }
                else if (i == addressPartAndTypes.Count - 1)
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.Name);
                }
                // --- Optimization 5: Replace LINQ All with manual loop. ---
                else if (IsDigitsOrSlashes(addressPartAndTypes[i].Part))
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.Comment);
                }
                else
                {
                    addressPartAndTypes[i].PartTypes.Add(PartType.BusinessName);
                }
            }
        }


        /// <summary>
        /// Replaces the expensive part.Part.Where(x => char.IsLetter(x) || x == ' ').ToArray() and new string() chain.
        /// Avoids multiple intermediate allocations by using a pre-sized char array buffer.
        /// </summary>
        private static string CleanPartForCityLookup(string part)
        {
            var tempChars = new char[part.Length];
            var index = 0;

            for (var i = 0; i < part.Length; i++)
            {
                var c = part[i];
                if (char.IsLetter(c) || c == ' ')
                {
                    tempChars[index++] = c;
                }
            }

            // Create the final string from the character array segment.
            return new string(tempChars, 0, index);
        }

        /// <summary>
        /// Replaces the city.Any(x => char.IsLetter(x) || x == ' ').
        /// </summary>
        private static bool HasAlphaOrSpace(string part)
        {
            if (string.IsNullOrEmpty(part)) return false;
            for (var i = 0; i < part.Length; i++)
            {
                var c = part[i];
                if (char.IsLetter(c) || c == ' ')
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Replaces part.Part.All(x => char.IsDigit(x) || x == '-').
        /// </summary>
        private static bool IsZipLike(string part)
        {
            if (string.IsNullOrEmpty(part)) return false;
            for (var i = 0; i < part.Length; i++)
            {
                var c = part[i];
                if (!(char.IsDigit(c) || c == '-'))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Replaces (part.Part.All(char.IsDigit) || (part.Part[0] == '-' && part.Part.Substring(1).All(char.IsDigit))).
        /// Avoids Substring allocation.
        /// </summary>
        private static bool IsZipPlusLike(string part)
        {
            if (string.IsNullOrEmpty(part)) return false;

            // Check if all digits
            var allDigits = true;
            for (var i = 0; i < part.Length; i++)
            {
                if (!char.IsDigit(part[i]))
                {
                    allDigits = false;
                    break;
                }
            }
            if (allDigits) return true;

            // Check if it's a "bad zip plus" (e.g., -451)
            if (part[0] == '-')
            {
                // Check the rest of the characters for digits
                for (var i = 1; i < part.Length; i++)
                {
                    if (!char.IsDigit(part[i]))
                    {
                        return false;
                    }
                }
                return part.Length > 1;
            }

            return false;
        }

        /// <summary>
        /// Replaces addressPartAndTypes[i].Part.All(x => char.IsDigit(x) || x == '/').
        /// </summary>
        private static bool IsDigitsOrSlashes(string part)
        {
            if (string.IsNullOrEmpty(part)) return false;
            for (var i = 0; i < part.Length; i++)
            {
                var c = part[i];
                if (!(char.IsDigit(c) || c == '/'))
                {
                    return false;
                }
            }
            return true;
        }
        
        private static bool LooksLikeCityStateZip(string part, StringMatchGroup addressStringMatches, int lineNumber, Notification notification, StringMatchGroup commentStringMatches, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup, string zipPlus, IReadOnlyDictionary<string, string> cityZipToStateCodeLookup, string originalCity, IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup, string stateCode, string zipCode)
        {
            if (part.Length < 5 || (part.Length > 0 && char.IsDigit(part[0])))
            {
                return false;
            }

            part = RemoveTrailingUsaOrNonUs(part);
            var couldBeAddress = LooksLikeStreet(part, addressStringMatches, lineNumber, notification, commentStringMatches);
            part = RemoveTrailingStateCodeOrStateName(part, out var localStateCode1, out var offsetByComma1, lineNumber, notification, cityToStateCodeLookup); // b/c LONGVIEW TX 78663, TX
            part = RemoveTrailingZipPlus(part, out _, zipPlus);
            part = RemoveTrailingZipCode(part, out var localZipCode);

            if (localZipCode is null && localStateCode1 is null && couldBeAddress)
            {
                return false;
            }

            part = RemoveTrailingStateCodeOrStateName(part, out var localStateCode2, out var offsetByComma2, lineNumber, notification, cityToStateCodeLookup);
            var localStateCode = localStateCode2 ?? localStateCode1;
            if (!(localZipCode is null) && !(localStateCode is null) && cityZipToStateCodeLookup.ContainsKey(localZipCode) && !cityZipToStateCodeLookup[localZipCode].Contains(localStateCode))
            {
                return false; // state code found does not match zip code
            }

            var hasState = !(localStateCode is null);
            var validCity = IsValidCity(part, localStateCode, localZipCode, originalCity, cityToStateCodeLookup, zipToCityLookup, stateCode, zipCode) || (hasState && (offsetByComma1 || offsetByComma2));

            return (validCity && (hasState || !(localZipCode is null) || zipCode.Length == 5)) ||
                   (hasState && !(localZipCode is null));
        }

        private static bool LooksLikeNameContinuation(string str1, string str2, StringMatchGroup careOfStringMatches, int lineNumber, Notification notification, StringMatchGroup businessStringMatches, StringMatchGroup addressStringMatches, StringMatchGroup commentStringMatches)
        {
            if (str2.Equals("inc", StringComparison.CurrentCultureIgnoreCase) ||
                str1.EndsWith(" or", StringComparison.CurrentCultureIgnoreCase) ||
                str1.EndsWith(" for", StringComparison.CurrentCultureIgnoreCase) ||
                str1.EndsWith(" and", StringComparison.CurrentCultureIgnoreCase) ||
                (str1.EndsWith(" of", StringComparison.CurrentCultureIgnoreCase) && !LooksLikeCareOf(str2, careOfStringMatches, lineNumber, notification)) ||
                str2.StartsWith("and ", StringComparison.CurrentCultureIgnoreCase) ||
                str2.StartsWith("of ", StringComparison.CurrentCultureIgnoreCase) ||
                str2.StartsWith("for ", StringComparison.CurrentCultureIgnoreCase)
               )
            {
                return true;
            }

            if (str2.StartsWith("&") && !LooksLikeBusiness(str2, businessStringMatches, lineNumber, notification))
            {
                return true;
            }

            var name2LooksLikeCareOf = LooksLikeCareOf(str2, careOfStringMatches, lineNumber, notification);
            if (name2LooksLikeCareOf)
            {
                return false;
            }

            if (str1.EndsWith("&"))
            {
                return true;
            }

            // ReSharper disable StringLiteralTypo
            if ((str1.EndsWith(" etux", StringComparison.CurrentCultureIgnoreCase) ||
                 str1.EndsWith(" et ux", StringComparison.CurrentCultureIgnoreCase) ||
                 str2.StartsWith("etux", StringComparison.CurrentCultureIgnoreCase) ||
                 str2.StartsWith("et ux", StringComparison.CurrentCultureIgnoreCase) ||
                 str2.StartsWith("et vir", StringComparison.CurrentCultureIgnoreCase)) &&
                // ReSharper restore StringLiteralTypo
                !LooksLikeStreet(str2, addressStringMatches, lineNumber, notification, commentStringMatches) && !LooksLikeComment(str2, commentStringMatches, lineNumber, notification))
            {
                return true;
            }

            return false;
        }




        /// <summary>
        /// Removes a trailing ZIP+4 code (e.g., "-1234" or " 1234") from a string 
        /// while being robust against trailing non-address characters (commas and spaces).
        /// Optimized for speed by avoiding Regex and minimizing string allocations.
        /// </summary>
        /// <param name="s">The input string (e.g., "123 Main St -1234, ").</param>
        /// <param name="localZipPlus">The found 4-digit code, or null if not found/invalid.</param>
        /// <param name="expectedZipPlus">The expected 4-digit code for validation. 
        /// If null, empty, or "0000", validation is bypassed.</param>
        /// <returns>The address string with the ZIP+4 and trailing punctuation removed.</returns>
        public static string RemoveTrailingZipPlus(string s, out string localZipPlus, string expectedZipPlus)
        {
            // Initialize the out parameter
            localZipPlus = null;

            if (string.IsNullOrEmpty(s))
            {
                return s;
            }

            var totalLength = s.Length;
            var effectiveLength = totalLength;

            // Step 1: Find the effective end of the address part by skipping trailing commas/spaces.
            while (effectiveLength > 0 && (s[effectiveLength - 1] == ' ' || s[effectiveLength - 1] == ','))
            {
                effectiveLength--;
            }

            // Check if the remaining effective length is long enough for the pattern: 
            // The pattern '[- ]####' is 5 characters long.
            if (effectiveLength < 5)
            {
                // If the string is too short or was only garbage characters, return the trimmed result.
                return s.Substring(0, effectiveLength);
            }

            // The pattern must be '[- ]####' at the effective end.
            var zipPlus4StartIndex = effectiveLength - 5;

            // 2. Check for the separator at the calculated index
            var separator = s[zipPlus4StartIndex];
            if (separator != '-' && separator != ' ')
            {
                // If the pattern is not found at the effective end, return the initially trimmed string.
                return s.Substring(0, effectiveLength);
            }

            // 3. Check the four characters after the separator for digits
            for (var i = zipPlus4StartIndex + 1; i < effectiveLength; i++)
            {
                if (!char.IsDigit(s[i]))
                {
                    // If the pattern is not valid, return the initially trimmed string.
                    return s.Substring(0, effectiveLength);
                }
            }

            // At this point, we have confirmed the pattern '[- ]####' exists at the effective end.

            // 4. Extract the 4-digit code (minimal allocation here)
            var foundZipPlus4 = s.Substring(zipPlus4StartIndex + 1, 4);

            // Set the out parameter here, immediately after the code is successfully found, 
            // regardless of validation result.
            localZipPlus = foundZipPlus4;

            // 5. Validation check (original logic retained)
            var isValid = foundZipPlus4 == expectedZipPlus ||
                          string.IsNullOrEmpty(expectedZipPlus) ||
                          expectedZipPlus == "0000";

            if (isValid)
            {
                // 6. Remove the trailing part and trim
                // The substring excludes the ZIP+4 and any preceding separator.
                var result = s.Substring(0, zipPlus4StartIndex);

                // Re-apply the trimming check for any preceding spaces/commas (e.g., if the separator was ' ').
                return result.TrimEnd(' ', ',');
            }

            // If validation fails, return the string trimmed up to the effective length (before the ZIP+4 pattern).
            return s.Substring(0, effectiveLength);
        }
        private static bool IsValidCity(string part, string localStateCode, string localZipCode, string originalCity, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup, IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup, string stateCode, string zipCode)
        {
            if ((originalCity.Length > 0 && part.EndsWith(originalCity) && part.All(x => char.IsLetter(x) || x == ' ')) ||
                LooksLikeCity(part, cityToStateCodeLookup, zipToCityLookup, stateCode, zipCode, localStateCode, localZipCode))
            {
                return true;
            }

            return false;
        }

        private static string RemoveTrailingStateCodeOrStateName(string s, out string localStateCode, out bool offsetByComma, int lineNumber, Notification notification, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup)
        {
            localStateCode = null;
            offsetByComma = false;
            var endingStateMatch = _endingStateNameMatches.Value.TryGetMatch(s, lineNumber, notification, "match ending state");
            if (!(endingStateMatch is null))
            {
                var tempState = State.GetFor(endingStateMatch.Text);
                var temp = s.Substring(0, s.Length - tempState.Description.Length).TrimEnd(' ');
                var origLength = temp.Length;
                temp = temp.TrimEnd(',');
                if (temp.Length != origLength)
                {
                    offsetByComma = true;
                }

                temp = temp.TrimEnd(' ');
                if (cityToStateCodeLookup.ContainsKey(temp) && cityToStateCodeLookup[temp].Contains(tempState.StateCode))
                {
                    localStateCode = tempState.StateCode;
                    s = temp;
                }
                else
                {
                    offsetByComma = false;
                }
            }

            if (s.Length == 2 ||
                (s.Length > 3 && " ,".Contains(s.Substring(s.Length - 3, 1))))
            {
                var possStateCode = s.Substring(s.Length - 2);
                var tempState = State.GetFor(possStateCode);
                if (!(tempState is null) && tempState.Country == Country.UnitedStates)
                {
                    localStateCode = tempState.StateCode;
                    s = s.Substring(0, s.Length - 2).TrimEnd(' ');
                }

                var origLength = s.Length;
                s = s.TrimEnd(',');
                if (s.Length != origLength)
                {
                    offsetByComma = true;
                }

                s = s.TrimEnd(' ');
            }

            return s;
        }

        private static bool LooksLikeForeignAddress(string str, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup, string zipCode, StringMatchGroup foreignAddressStringMatches, int lineNumber, Notification notification)
        {
            if (str.Length == 0)
            {
                return false;
            }

            if (char.IsDigit(str[0]))
            {
                return _ukPostalCodeRegex.Value.IsMatch(str) || _canadianPostalCodeRegex.Value.IsMatch(str);
            }

            if (cityToStateCodeLookup.ContainsKey(str) && !(zipCode is null) && zipCode.All(char.IsDigit) && zipCode != "00000" && zipCode != "99999")
            {
                // ontario, ca; victoria, tx
                return false;
            }

            return !(foreignAddressStringMatches.TryGetMatch(str, lineNumber, notification, "foreign address check") is null);
        }

        private static bool LooksLikeStreet(string str, StringMatchGroup addressStringMatches, int lineNumber, Notification notification, StringMatchGroup commentStringMatches)
        {
            if (str?.All(char.IsDigit) != false)
            {
                return false;
            }

            if (str.Length > 4 && str[str.Length - 3 - 1] == ',' && str.Substring(str.Length - 2).All(char.IsLetter))
            {
                return false;
            }

            var anyAddress = !(addressStringMatches.TryGetMatch(str, lineNumber, notification, "street address check") is null);
            if (!anyAddress)
            {
                return false;
            }

            var anyComment = LooksLikeComment(str, commentStringMatches, lineNumber, notification);
            return !anyComment;
        }

        private static bool LooksLikeComment(string str, StringMatchGroup commentStringMatches, int lineNumber, Notification notification) => !(str is null) && !(commentStringMatches.TryGetMatch(str, lineNumber, notification, "comment address check") is null);

        private static bool LooksLikeCareOf(string str, StringMatchGroup careOfStringMatches, int lineNumber, Notification notification) => !(careOfStringMatches.TryGetMatch(str, lineNumber, notification, "care of address check") is null);

        private static bool LooksLikeBusiness(string str, StringMatchGroup businessStringMatches, int lineNumber, Notification notification) => !(businessStringMatches.TryGetMatch(str, lineNumber, notification, "business address check") is null);

        private static string CheckForAndPossiblyRemoveUndeliverableString(string str, string zipPlus, StringMatchGroup undeliverableStringMatches, int lineNumber, Notification notification, ref bool isReturn)
        {
            if (string.IsNullOrEmpty(str) || str == zipPlus) // per Aeridy: Don't look for undeliverable indicators in the zipPlus field
            {
                return str;
            }

            var match = undeliverableStringMatches.TryGetMatch(str, lineNumber, notification, "undeliverable address check");
            if (match is null)
            {
                return str;
            }

            isReturn = true;
            // var part = new AddressPartAndTypes(match.Text); // uncomment these to put the rule text in the mapout comment field
            // part.PartTypes.Add(PartType.Comment);
            // addressPartAndTypesList.Add(part);
            if (match.RemoveIt)
            {
                return ReplaceUndeliverableString(str, match);
            }

            return str;
        }

        public static bool TryMatchCityInList(string theCity, HashSet<string> hashSet, out string correctCity)
        {
            theCity = theCity.Replace("'", " "); // zip code file does this
            var nearMatches = hashSet
                .Select(x => new { City = x, Distance = ComputeLevenshteinDistance(theCity, x) })
                .Where(x => x.Distance < Math.Ceiling(Math.Max(x.City.Length, theCity.Length) / 3m))
                .OrderByDescending(x => x.City.Length)
                .ThenBy(x => x.Distance)
                .ToList();
            if (nearMatches.Any())
            {
                correctCity = (nearMatches.FirstOrDefault(x => x.Distance == 0) ?? nearMatches[0]).City;
                return true;
            }

            if (theCity.IndexOf(' ') != -1) // qv 76140
            {
                var lookup = hashSet.GroupBy(x => string.Join("", x.Split(' ').Where(y => y.Length > 0).Select(y => y[0]))).ToDictionary(x => x.Key, x => x.ToList());
                if (lookup.TryGetValue(string.Join("", theCity.Split(' ').Where(x => x.Length > 0).Select(y => y[0])), out var firstLetterOfEachWordMatches))
                {
                    correctCity = firstLetterOfEachWordMatches.First();
                    return true;
                }
            }
            else if (theCity.Length > 1)
            {
                var lookup = hashSet.GroupBy(x => x.Substring(0, 2)).ToDictionary(x => x.Key, x => x.ToList());
                if (lookup.TryGetValue(theCity.Substring(0, 2), out var firstTwoLettersMatch))
                {
                    correctCity = firstTwoLettersMatch.First();
                    return true;
                }
            }

            correctCity = null;
            return false;
        }

        public static string CorrectCity(string city, [CanBeNull] string stateCode, [CanBeNull] string zipCode, IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup, string originalCity, IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup, ICollection<string> name = null, ICollection<string> comments = null)
        {
            if (zipCode?.Length > 0 && zipToCityLookup.TryGetValue(zipCode, out var zipToCityMatches))
            {
                zipToCityMatches = zipToCityMatches.Where(x => cityToStateCodeLookup.ContainsKey(x) && cityToStateCodeLookup[x].Contains(stateCode)).ToHashSet();

                var match = name?.FirstOrDefault(x => zipToCityMatches.Any(y => y.Equals(x, StringComparison.CurrentCultureIgnoreCase)));
                if (!(match is null))
                {
                    city = match;
                    name.Remove(match);
                    return city;
                }
            }
            else
            {
                zipToCityMatches = new HashSet<string>();
            }

            if (cityToStateCodeLookup.TryGetValue(originalCity, out var cityToStateCodeMatches) && cityToStateCodeMatches.Contains(stateCode))
            {
                city = originalCity;
                var match = name?.FirstOrDefault(x => x.Equals(city, StringComparison.CurrentCultureIgnoreCase));
                if (!(match is null))
                {
                    name.Remove(match);
                }

                return city; // zip doesn't match city, zip or city is wrong, we don't know which
            }

            if (city.Length == 0)
            {
                if (TryMatchCityInList(originalCity, zipToCityMatches, out var origCityMatch))
                {
                    city = origCityMatch;
                    var match = name?.FirstOrDefault(x => x.Equals(city, StringComparison.CurrentCultureIgnoreCase));
                    if (!(match is null))
                    {
                        name.Remove(match);
                    }

                    return city;
                }
            }

            if (string.IsNullOrEmpty(city) && zipToCityMatches.Any())
            {
                city = zipToCityMatches.First();
                return city;
            }

            {
                var match = comments?.FirstOrDefault(x => zipToCityMatches.Any(y => y.Equals(x, StringComparison.CurrentCultureIgnoreCase)));
                if (!(match is null))
                {
                    city = match;
                    comments.Remove(match);
                }
            }

            if (zipToCityMatches.Any(x => x.Equals(city, StringComparison.CurrentCultureIgnoreCase)))
            {
                return city;
            }

            if (TryMatchCityInList(city, zipToCityMatches, out var s))
            {
                return s;
            }

            return city;
        }

        public static string ReplaceUndeliverableString(string input, StringMatch match)
        {
            if (match.MatchType == StringMatchType.RegularExpression)
            {
                var result = Regex.Replace(input, match.Text, "", RegexOptions.IgnoreCase);
                return result.Trim();
            }

            if (match.MatchType == StringMatchType.Is ||
                (input.Length == match.Text.Length &&
                 (match.MatchType == StringMatchType.StartsWith || match.MatchType == StringMatchType.EndsWith)))
            {
                return "";
            }

            if (match.MatchType == StringMatchType.StartsWith)
            {
                var result = input.Substring(match.Text.Length);
                return result;
            }

            if (match.MatchType == StringMatchType.EndsWith)
            {
                var result = input.Substring(0, input.Length - match.Text.Length);
                return result;
            }

            if (match.MatchType == StringMatchType.Contains)
            {
                var loc = input.IndexOf(match.Text, StringComparison.CurrentCultureIgnoreCase);
#if DEBUG
                if (EnvironmentExtensions.IsProgrammerBox())
                {
                    if (loc == -1)
                    {
                        throw new Exception("Could not find '" + match.Text + "' in '" + input + "'");
                    }
                }
#endif
                var result = input.Substring(0, loc) + input.Substring(loc + match.Text.Length);
                return result.Trim();
            }

            throw new NotImplementedException("MatchType " + match.MatchType.Description + " is not supported in " + nameof(TryRemoveUndeliverableStringsFromDataloadAddress));
        }

        /// <summary>
        /// Compute the distance between two strings.
        /// </summary>
        private static int ComputeLevenshteinDistance(string s, string t)
        {
            return Fastenshtein.Levenshtein.Distance(s, t);
        }

        protected override DataloadAddress Handle(Request request)
        {
            var cacheKey = new[] { request.Name1, request.City, request.StateCode, request.ZipCode, request.ZipPlus }.Concat(request.AddressLines).ToArray().Join("|");
            var result = cacheKey.TryGetFromSessionStorage(() => Standardize(request.Name1.Replace('|', ' '),
                request.AddressLines.Select(x=>x.Replace('|', ' ')),
                request.City,
                request.StateCode,
                request.ZipCode,
                request.ZipPlus,
                request.CityZipToStateCodeLookup,
                request.CityToStateCodeLookup,
                request.ZipToCityLookup,
                request.AddressStringMatches,
                request.CommentStringMatches,
                request.CareOfStringMatches,
                request.BusinessStringMatches,
                request.UndeliverableStringMatches,
                request.ForeignAddressStringMatches,
                request.LineNumber,
                request.Notification));
            return result;
        }

        public class DataloadAddress
        {
            public string Name1 { get; set; }
            public string Name2 { get; set; }
            public Address Address { get; set; }
            public bool IsReturn { get; set; }
            public string Comments { get; set; }
        }

        private class AddressPartAndTypes
        {
            public AddressPartAndTypes(string part)
            {
                Part = part;
                PartTypes = new HashSet<PartType>();
            }

            public string Part { get; }
            public HashSet<PartType> PartTypes { get; }
        }

        private enum PartType
        {
            NameContinuation,
            Comment,
            CareOf,
            Street,
            ForeignAddress,
            City,
            State,
            ZipCode,
            BusinessName,
            ZipPlus,
            Name
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadAddress>
        {
            public Request(string name1,
                string[] addressLines,
                string city,
                string stateCode,
                string zipCode,
                string zipPlus,
                IReadOnlyDictionary<string, string> cityZipToStateCodeLookup,
                IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup,
                IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup,
                StringMatchGroup addressStringMatches,
                StringMatchGroup commentStringMatches,
                StringMatchGroup careOfStringMatches,
                StringMatchGroup businessStringMatches,
                StringMatchGroup undeliverableStringMatches,
                StringMatchGroup foreignAddressStringMatches,
                int lineNumber,
                Notification notification)
            {
                Name1 = name1;
                AddressLines = addressLines;
                City = city;
                StateCode = stateCode;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
                CityZipToStateCodeLookup = cityZipToStateCodeLookup;
                CityToStateCodeLookup = cityToStateCodeLookup;
                ZipToCityLookup = zipToCityLookup;
                LineNumber = lineNumber;
                Notification = notification;
                AddressStringMatches = addressStringMatches;
                CommentStringMatches = commentStringMatches;
                CareOfStringMatches = careOfStringMatches;
                BusinessStringMatches = businessStringMatches;
                UndeliverableStringMatches = undeliverableStringMatches;
                ForeignAddressStringMatches = foreignAddressStringMatches;
            }

            public string Name1 { get; }
            public string[] AddressLines { get; }
            public string City { get; }
            public string StateCode { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
            public IReadOnlyDictionary<string, string> CityZipToStateCodeLookup { get; }
            public IReadOnlyDictionary<string, HashSet<string>> CityToStateCodeLookup { get; }
            public IReadOnlyDictionary<string, HashSet<string>> ZipToCityLookup { get; }
            public StringMatchGroup AddressStringMatches { get; }
            public StringMatchGroup CommentStringMatches { get; }
            public StringMatchGroup CareOfStringMatches { get; }
            public StringMatchGroup BusinessStringMatches { get; }
            public StringMatchGroup UndeliverableStringMatches { get; }
            public StringMatchGroup ForeignAddressStringMatches { get; }
            public int LineNumber { get; }
            public Notification Notification { get; }
        }
    }
}