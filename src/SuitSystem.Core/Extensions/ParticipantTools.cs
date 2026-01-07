using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;

using TexasCourtFiling.Domain.eFileTexas;

using Defendant = SuitSystem.Core.Domain.Defendant;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Core.Extensions
{
	public static class ParticipantTools
	{
		public static List<Tuple<Party, CaseParticipant>> MatchSuitPartiesToEFilingCaseParticipants(IList<CaseParticipant> caseParticipants, Case @case)
		{
			var suitParties = @case.Plaintiffs.Concat(@case.Intervenors).Concat(@case.CoPlaintiffs).Where(x => !x.Inactive).ToList();
			var originalIndex = suitParties.Select((x, i) => new { Item = x, Index = i }).ToDictionary(x => x.Item, x => x.Index);

			var remainingCaseParticipants = caseParticipants.Where(x=>x.RoleCode != "ATTY").ToList();
			var resultsWithOrder = new List<Tuple<Tuple<Party, CaseParticipant>, int>>();

			bool anyMatched;
			do
			{
				// we try to match them all and take the best match
				var matches = suitParties
					.Select(party => new Tuple<Tuple<Party, CaseParticipant>, int>(new Tuple<Party, CaseParticipant>(party, GetMatchingEFilingCaseParticipantForSuitParty(remainingCaseParticipants, party.Name, 2)), originalIndex[party]))
					.Where(x=>!(x.Item1.Item2 is null))
					.OrderByDescending(x =>GetMatchDetail(x.Item1.Item2, x.Item1.Item1.Name)) // percentage then num words matched
					.ToList();

				anyMatched = matches.Count > 0;
				if (anyMatched)
				{
					var match = matches.First();
					var (party, bestMatch) = match.Item1;
					resultsWithOrder.Add(match);
					remainingCaseParticipants.Remove(bestMatch);
					suitParties.Remove(party);
				}

			} while (anyMatched);

			var results = resultsWithOrder
				.OrderBy(x => x.Item2)
				.Select(x => x.Item1)
				.ToList();

			return results;
		}

		public static List<Tuple<Defendant, CaseParticipant>> MatchSuitDefendantsToEFilingCaseParticipants(IList<CaseParticipant> caseParticipants, Case @case)
		{
			var defendants = @case.Defendants.Where(x => !x.Inactive).ToList();
			var originalIndex = defendants.Select((x, i) => new { Item = x, Index = i }).ToDictionary(x => x.Item, x => x.Index);

			var remainingCaseParticipants = caseParticipants.Where(x=>x.RoleCode != "ATTY").ToList();
			var resultsWithOrder = new List<Tuple<Tuple<Defendant, CaseParticipant>, int>>();

			var defendantToExpandedName = defendants.ToDictionary(x => x, x => GetExpandedName(x.Name));
			var caseParticipantToExpandedName = remainingCaseParticipants.ToDictionary(x => x, GetExpandedName);

			var defendantsByName = defendantToExpandedName.GroupBy(x=> x.Value).ToDictionary(x => x.Key, x=>x.Select(y=>y.Key).ToList());
			var caseParticipantsByName = caseParticipantToExpandedName.GroupBy(x=>x.Value).ToDictionary(x=>x.Key, x=>x.Select(y=>y.Key).ToList());

			// handle exact matches first
			foreach (var kvp in defendantsByName)
			{
				if (!caseParticipantsByName.TryGetValue(kvp.Key, out var matchingCaseParticipants))
				{
					continue;
				}

				// exact name match and PROBABLY same number of participants
				var matches = kvp.Value.Zip(matchingCaseParticipants, (defendant, cp) => new Tuple<Tuple<Defendant, CaseParticipant>, int>(new Tuple<Defendant, CaseParticipant>(defendant, cp), originalIndex[defendant]));
				foreach (var match in matches.Where(x=>null != x.Item1.Item1 && null !=x.Item1.Item2))
				{
					var (defendant, bestMatch) = match.Item1;
					resultsWithOrder.Add(match);
					remainingCaseParticipants.Remove(bestMatch);
					defendants.Remove(defendant);
				}
			}

			bool anyMatched;
			do
			{
				// for inexact matches, we try to match them all and take the best match
				var matches = defendants
					.Select(defendant => new Tuple<Tuple<Defendant, CaseParticipant>, int>(new Tuple<Defendant, CaseParticipant>(defendant, GetMatchingEFilingCaseParticipantForSuitParty(remainingCaseParticipants, defendant.Name, 2)), originalIndex[defendant]))
					.Where(x=>!(x.Item1.Item2 is null))
					.OrderByDescending(x =>GetMatchDetail(x.Item1.Item2, x.Item1.Item1.Name)) // percentage then num words matched
					.ToList();

				anyMatched = matches.Count > 0;
				if (anyMatched)
				{
					var match = matches.First();
					var (defendant, bestMatch) = match.Item1;
					resultsWithOrder.Add(match);
					remainingCaseParticipants.Remove(bestMatch);
					defendants.Remove(defendant);
				}

			} while (anyMatched);

			var results = resultsWithOrder
				.OrderBy(x => x.Item2)
				.Select(x => x.Item1)
				.ToList();

			return results;
		}

		[CanBeNull]
		// ReSharper disable once MemberCanBePrivate.Global
		public static CaseParticipant GetMatchingEFilingCaseParticipantForSuitParty([NotNull] IEnumerable<CaseParticipant> caseParticipants, [NotNull] string suitPartyName, int minMatchingWords)
		{
			var matches = caseParticipants
				.Select(x => new { Participant = x, MatchDetail = GetMatchDetail(x, suitPartyName) })
				.Where(x => x.MatchDetail.NumMatchingParts >= Math.Min(minMatchingWords, Math.Max(1,GetNameParts(suitPartyName).Count())))
				.Where(x => x.MatchDetail.Percentage > 0)
				.GroupBy(x => x.MatchDetail)
				.OrderByDescending(x => x.Key)
				.ToList();
			if (matches.Count == 0)
			{
				// no matches
				return null;
			}

			var best = matches.First();
			var bestMatches = best.ToList();

			if (bestMatches.Count == 1)
			{
				return bestMatches.Single().Participant;
			}

			// if first group is 100% match, take first one from that group
			if (bestMatches.First().MatchDetail.Percentage == 1m)
			{
				return bestMatches.First().Participant;
			}

			// ignore case
			var groupedByName = bestMatches
				.GroupBy(x => GetExpandedName(x.Participant).ToUpper())
				.OrderByDescending(x => x.Count())
				.ToList();
			if (groupedByName.Count == 1)
			{
				return bestMatches.First().Participant;
			}

			// multiple indistinguishable matches
			return null;
		}

		
		private static IEnumerable<string> GetNameParts(string name)
		{
			return new string(name.ToUpper().Where(x=>x != '\'').Select(x => char.IsLetterOrDigit(x) ? x : ' ').ToArray())
				.Split(new []{' ', '.'}, StringSplitOptions.RemoveEmptyEntries)
				.Where(x => x.Length > 0);
		}

		public static string GetRawNameFromParticipant(CaseParticipant caseParticipant)
		{
			if (!caseParticipant.IsIndividual)
			{
				return caseParticipant.OrganizationName;
			}

			var participantName = "";
			if (caseParticipant.PersonFullNameSpecified)
			{
				participantName = caseParticipant.PersonFullName;
			}
			else
			{
				if (caseParticipant.PersonGivenNameSpecified)
				{
					participantName += (participantName.Length > 0 ? " " : "") + caseParticipant.PersonGivenName;
				}

				if (caseParticipant.PersonMiddleNameSpecified)
				{
					participantName += (participantName.Length > 0 ? " " : "") + caseParticipant.PersonMiddleName;
				}

				if (caseParticipant.PersonSurnameSpecified)
				{
					participantName += (participantName.Length > 0 ? " " : "") + caseParticipant.PersonSurname;
				}
			}

			return participantName;
		}
		private static string GetExpandedName(CaseParticipant caseParticipant)
		{
			var participantName = GetRawNameFromParticipant(caseParticipant);

			return GetExpandedName(participantName);
		}

		private static string GetExpandedName(string name)
		{
			var sheriffNames = "sheriff-names".TryGetFromSessionStorage<List<LawOfficerEFileModel>>(() => null);
			if (!(sheriffNames is null))
			{
				foreach (var sheriff in sheriffNames
					.Where(x=>!x.Inactive)
					.Where(x=>!x.Name.IsNullOrEmpty(true))
					.Where(x=>name.Contains(x.Name)))
				{
					name = name.Replace(sheriff.Name, sheriff.CountyName + " County " + sheriff.LawOfficerType);
				}
			}

			// expand acronyms and shortened words
			var parts = name.Split(' ');
			for(var i = 0; i < parts.Length; i++)
			{
				switch (parts[i].ToUpper())
				{
					
					case "CCD":
					{
						parts[i] = "Community College District";
						break;
					}
					case "ISD":
					case "I.S.D.":
					{
						parts[i] = "Independent School District";
						break;
					}
					case "C.I.S.D.":
					{
						parts[i] = "Consolidated Independent School District";
						break;
					}
					case "I.R.S.":
					{
						parts[i] = "Internal Revenue Service";
						break;
					}
				}
			}
			return string.Join(" ", parts);
		}

		public class MatchDetail : IComparable<MatchDetail>
		{
			public MatchDetail(decimal percentage, decimal numMatchingParts)
			{
				Percentage = percentage;
				NumMatchingParts = numMatchingParts;
			}

			public decimal Percentage { get; }
			public decimal NumMatchingParts { get; }

			public int CompareTo(MatchDetail other)
			{
				if (ReferenceEquals(this, other))
				{
					return 0;
				}

				if (other is null)
				{
					return 1;
				}

				var percentageComparison = Percentage.CompareTo(other.Percentage);
				if (percentageComparison != 0)
				{
					return percentageComparison;
				}

				return NumMatchingParts.CompareTo(other.NumMatchingParts);
			}
		}

		private static readonly HashSet<string> StopWords = new HashSet<string>(new []
			{ // alphabetical, UPPERCASE please
				"AND", 
				"OF", 
				"THE"
			});

		private static HashSet<string> FilterStopWords(IEnumerable<string> parts)
		{
			return parts.Except(StopWords).ToHashSet();
		}

		private static IEnumerable<string> JoinSplitWords(IList<string> namePartsInOrder, IEnumerable<string> otherNamePartsInOrder)
		{
			var otherName = " "+otherNamePartsInOrder.Join( " ")+" ";
			var toCombine = new List<int>();

			for (var i = 0; i < namePartsInOrder.LastIndex(); i++)
			{
				var str = " "+namePartsInOrder[i] + namePartsInOrder[i + 1]+" ";
				if (otherName.IndexOf(str, StringComparison.InvariantCulture) == -1)
				{
					continue;
				}

				toCombine.Insert(0, i);
			}

			foreach (var index in toCombine)
			{
				namePartsInOrder[index] += namePartsInOrder[index + 1];
				namePartsInOrder.RemoveAt(index+1);
			}

			return namePartsInOrder;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public static MatchDetail GetMatchDetail(CaseParticipant caseParticipant, string name)
		{
			var ourNamePartsInOrder = GetNameParts(GetExpandedName(name)).ToList();
			var theirNamePartsInOrder = GetNameParts(GetExpandedName(caseParticipant)).ToList();

			var ourNameParts = JoinSplitWords(ourNamePartsInOrder, theirNamePartsInOrder);
			var theirNameParts = JoinSplitWords(theirNamePartsInOrder, ourNamePartsInOrder);

			var ourWords = FilterStopWords(ourNameParts);
			var theirWords = FilterStopWords(theirNameParts);
			var matchingWords = theirWords.ToHashSet();
			matchingWords.IntersectWith(ourWords); // changes matchingWords

			if (ourWords.Count == theirWords.Count && matchingWords.Count < ourWords.Count)
			{
				// same number of words but some did not match, check for abbreviations

				var ourNonMatchingWordsInOrder = ourWords.Where(x => !matchingWords.Contains(x)).OrderBy(x => x).ToList();

				var theirNonMatchingWordsInOrder = theirWords.Where(x => !matchingWords.Contains(x)).OrderBy(x => x).ToList();

				foreach (var (ours, theirs) in ourNonMatchingWordsInOrder.Zip(theirNonMatchingWordsInOrder, (ours, theirs) => new Tuple<string, string>(ours, theirs)))
				{
					if (ours.Length < 2 || theirs.Length < 2)
					{
						continue; // too short
					}
					if (ours.Length == theirs.Length)
					{
						continue; // not an abbreviation
					}

					if (ours.Length < theirs.Length)
					{
						if (theirs.StartsWith(ours))
						{
							matchingWords.Add(ours); // abbreviation, call it good, add ours b/c we divide by sum of our lengths
						}

						continue;
					}
					if (ours.StartsWith(theirs))
					{
						matchingWords.Add(ours); // abbreviation, call it good, add ours b/c we divide by sum of our lengths
					}
				}
			}

			if (ourWords.Count == theirWords.Count && matchingWords.Count < ourWords.Count)
			{
				// same number of words but some did not match, check for single-letter typos

				var ourNonMatchingWordsInOrder = ourWords.Where(x => !matchingWords.Contains(x)).OrderBy(x => x).ToList();

				var theirNonMatchingWordsInOrder = theirWords.Where(x => !matchingWords.Contains(x)).OrderBy(x => x).ToList();

				foreach (var (ours, theirs) in ourNonMatchingWordsInOrder.Zip(theirNonMatchingWordsInOrder, (ours, theirs) => new Tuple<string, string>(ours, theirs)))
				{
					if (ours.Length < 2 || theirs.Length < 2)
					{
						continue; // too short
					}

					if (ours[0] != theirs[0])
					{
						continue; // don't consider differences in the first letter
					}

					
					var indexOfFirstDifference = ours.Zip(theirs, (c1, c2) => c1 == c2).TakeWhile(b => b).Count();

					if (ours.Length == theirs.Length)
					{
						var ourRemainder = ours.Substring(indexOfFirstDifference + 1); // skip the difference
						var theirRemainder = theirs.Substring(indexOfFirstDifference + 1); // skip the difference

						if (ourRemainder == theirRemainder)
						{
							matchingWords.Add(ours); // single letter changed, call it good, add ours b/c we divide by sum of our lengths
							continue;
						}

						var differenceCount = ours.Zip(theirs, (ourLetter, theirLetter) => new Tuple<char,char>(ourLetter, theirLetter)).Count(x => x.Item1 != x.Item2);

						if (differenceCount == 2 && ourRemainder.Length > 0 && theirRemainder.Length > 0)
						{
							// check for 2 adjacent letters swapped
							ourRemainder = ourRemainder.Substring(1);
							theirRemainder = theirRemainder.Substring(1);
							if (ourRemainder != theirRemainder)
							{
								// differences were not adjacent
								continue;
							}

							if (ours[indexOfFirstDifference] != theirs[indexOfFirstDifference + 1] || 
							    ours[indexOfFirstDifference + 1] != theirs[indexOfFirstDifference])
							{
								continue; // differences were adjacent but not a swap
							}
							matchingWords.Add(ours); // 2 adjacent letters were swapped, call it good, add ours b/c we divide by sum of our lengths
						}
						continue;
					}

					if (Math.Abs(ours.Length - theirs.Length) != 1)
					{
						continue; // only accept one addition or subtraction
					}


					if (ours.Length < theirs.Length)
					{
						var ourRemainder = ours.Substring(indexOfFirstDifference);
						var theirRemainder = theirs.Substring(indexOfFirstDifference + 1); // skip the difference

						if (ourRemainder == theirRemainder)
						{
							matchingWords.Add(ours); // single letter added, call it good, add ours b/c we divide by sum of our lengths
						}
					
						continue;
					}

					{
						var ourRemainder = ours.Substring(indexOfFirstDifference+1);  // skip the difference
						var theirRemainder = theirs.Substring(indexOfFirstDifference);

						if (ourRemainder == theirRemainder)
						{
							matchingWords.Add(ours); // single letter removed, call it good, add ours b/c we divide by sum of our lengths
						}
					}
				}
			}

			// return overall percentage of name matched, ignoring non-alpha numerics
			return new MatchDetail(matchingWords.Select(x=>x.Length).Sum() / (decimal)ourWords.Select(x=>x.Length).Sum(), matchingWords.Count);
		}

		public static string PrepareParticipantNameForCaseTitle([CanBeNull] this string name)
		{
			var cleaned = string.Join(" ", (name ?? "").Split(new[] { ' ', ',', '.' }, StringSplitOptions.RemoveEmptyEntries)).ToLower();
			if (cleaned.StartsWith("the "))
			{
				cleaned = cleaned.Substring("the ".Length);
			}
			cleaned = cleaned.Replace(" texas ", " ");
			if (cleaned.StartsWith("texas "))
			{
				cleaned = cleaned.Substring("texas ".Length);
			}
			if (cleaned.EndsWith(" texas") && !cleaned.EndsWith(" of texas"))
			{
				cleaned = cleaned.Substring(0, cleaned.Length - " texas".Length);
			}
			if (cleaned.EndsWith(" isd"))
			{
				cleaned = cleaned.Substring(0, cleaned.Length - " isd".Length) + " independent school district";
			}
			if (cleaned.EndsWith(" junior college"))
			{
				cleaned = cleaned.Replace("junior ","");
			}
			if (cleaned.EndsWith(" community college"))
			{
				cleaned = cleaned.Replace("community ","");
			}
			if (cleaned.EndsWith(" county"))
			{
				cleaned = "county of " + cleaned.Substring(0, cleaned.Length - " county".Length);
			}
			return cleaned;
		}
	}
}