using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Collections;
using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public class DataloadMappingCodeGroup
	{
		private readonly string _preCheckReplaceRegex;
		private readonly bool _ignoreCase;
		private readonly List<Func<string, IList<DataloadMappingCode>>> _rules;
		private readonly LruCache<string, DataloadMappingCode> _resultCache;
		private readonly bool _hasPreCheckReplaceRegex;

		public DataloadMappingCodeGroup(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, MappingCodeType mappingCodeType, ClientSharedFields clientSharedFields, string preCheckReplaceRegex = null, bool ignoreCase = true)
		: this(mappingCodeType.GetDataMappingCodes(jurisdictionDataloadMappingCodes), preCheckReplaceRegex, ignoreCase)
		{
			IsSharedField = clientSharedFields.CodeTypesThatComeFromTheSameClientField.Contains(mappingCodeType);
		}

		public DataloadMappingCodeGroup(IList<DataloadMappingCode> items, string preCheckReplaceRegex = null, bool ignoreCase = true)
		{
			_preCheckReplaceRegex = preCheckReplaceRegex;
			_ignoreCase = ignoreCase;
			_hasPreCheckReplaceRegex = !string.IsNullOrEmpty(preCheckReplaceRegex);
			_rules = items
				.GroupBy(x => x.MatchType)
				.Select(x=> GetFunc(x.ToList()))
				.ToList();
			IgnoredCodes = items.Where(x => x.Ignore).Select(x => x.TheirCode).ToHashSet();
			_resultCache = new LruCache<string, DataloadMappingCode>(100);
		}

		public bool IsSharedField { get; }

		public IReadOnlyCollection<string> IgnoredCodes { get; }

		private Func<string, IList<DataloadMappingCode>> GetFunc(IReadOnlyList<DataloadMappingCode> items)
		{
			var type = items.First().MatchType;
			
			if (type == StringMatchType.RegularExpression)
			{
				var regexItems = items.Where(y => y.MatchType == StringMatchType.RegularExpression)
					.Select(y => new { Regex = new Regex(y.TheirCode, RegexOptions.Compiled), Result = y })
					.ToList();
				return s =>
				{
					var matches = regexItems.Where(y => y.Regex.IsMatch(s)).ToList();
					if (!matches.Any())
					{
						return null;
					}

					return matches.Select(x=>x.Result).ToList();
				};
			}

			var trie = new Trie<DataloadMappingCode>(type == StringMatchType.EndsWith, _ignoreCase);
			foreach (var item in items)
			{
				trie.Add(item.TheirCode, item);
			}

			if (type == StringMatchType.Is)
			{
				return s => new[]{trie.MatchExact(s)};
			}

			if (type == StringMatchType.StartsWith)
			{
				return s => new[]{trie.MatchStartOf(s)};
			}

			if (type == StringMatchType.Contains)
			{
				return s =>
				{
					var matches = trie.MatchContains(s);
					return matches;
				};
			}

			if (type == StringMatchType.EndsWith)
			{
				return s => new[]{trie.MatchEndOf(s)};
			}


			throw new NotImplementedException("Mapping group does not support StringMatchType "+type.Description);
		}

		public bool MatchesAnyRule(string theirCodeOrString)
		{
			var preChecked = GetCheckedCode(theirCodeOrString);
			if (_resultCache.Contains(preChecked))
			{
				return true;
			}

			var matches = _rules
				.Select(func => func(preChecked))
				.Where(x => !(x is null))
				.SelectMany(x => x)
				.Where(x => !(x is null))
				.OrderBy(x => x.MatchType.MatchOrder)
				.ToList();
			return matches.Any();
		}

        [CanBeNull]
        public DataloadMappingCode TryGetMatch(string theirCodeOrString, int lineNumber, Notification notification, MappingCodeType codeType)
		{
			var preChecked = GetCheckedCode(theirCodeOrString);
			if (_resultCache.TryGetValue(preChecked, out var value))
			{
				return value;
			}

			var matches = _rules
				.Select(func => func(preChecked))
				.Where(x => !(x is null))
				.SelectMany(x => x)
				.Where(x => !(x is null))
				.OrderBy(x => x.MatchType.MatchOrder)
				.ToList();
			if (matches.Count > 0)
			{
				if (matches.Count > 1)
				{
					var nonIgnoredMatches = matches.Where(x => !x.Ignore).ToList();
					if (nonIgnoredMatches.Count == 1)
					{
						// only one, use it
						matches = nonIgnoredMatches;
					}
					else if (nonIgnoredMatches.Count == 0)
					{
						// all ignored, use any
					}
					else // if (nonIgnoredMatches.Count > 1)
					{
						var groupedByOurCode = nonIgnoredMatches.GroupBy(x => x.OurCode).OrderByDescending(x=>x.Count()).Select(x=>x.ToList()).ToList();
						if (groupedByOurCode.Count == 1)
						{
							// only one result code, use any
							matches = nonIgnoredMatches;
						}
						else if (groupedByOurCode.First().Count > groupedByOurCode.Skip(1).First().Count)
						{
							// one result is picked more often, use it
							matches = groupedByOurCode.First();
						}
						else // multiple non-ignored map-to codes with same number of matching rules i.e. 2 rules for R and 2 rules for P, can't choose
						{
							notification.Add(Notification.ErrorFor("Found multiple non-ignored " + codeType.ErrorDescription + " mappings for " 
							                                       + theirCodeOrString + " on line " + lineNumber
							                                       + ": "+nonIgnoredMatches.Select(x=>x.ToString()).ToArray().CombineAsEnglishSentence()));
							return null;
						}
					}
				}

				var match = matches.First();
				match.Used = true;
				_resultCache.Add(preChecked, match);
				return match;
			}

			_resultCache.Add(preChecked, null);
			return null;
		}

		private string GetCheckedCode(string theirCodeOrString)
		{
			var preChecked = !_hasPreCheckReplaceRegex ? theirCodeOrString : Regex.Replace(theirCodeOrString, _preCheckReplaceRegex, "");
			return preChecked;
		}
	}
}