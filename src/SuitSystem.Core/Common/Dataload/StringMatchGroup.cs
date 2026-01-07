using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Collections;

namespace SuitSystem.Core.Common.Dataload
{
	public class StringMatchGroup
	{
		private readonly List<Func<string, int, Notification, string, StringMatch>> _keysToLookForByTypeInOrder;
		private readonly LruCache<string, StringMatch> _resultCache;

		public StringMatchGroup(IEnumerable<StringMatch> items)
		{
			_keysToLookForByTypeInOrder = items
				.GroupBy(x => x.MatchType)
				.OrderBy(x=>x.Key.MatchOrder)
				.Select(x=> GetFunc(x.ToList()))
				.ToList();
			_resultCache = new LruCache<string, StringMatch>(100);
		}

		private static Func<string, int, Notification, string, StringMatch> GetFunc(IReadOnlyList<StringMatch> items)
		{
			var type = items.First().MatchType;
			
			if (type == StringMatchType.RegularExpression)
			{
				var regexItems = items
					.Select(y => new { Regex = new Regex(y.Text, RegexOptions.Compiled|RegexOptions.IgnoreCase), Result = y })
					.ToList();
				return (s, ln, n, d) =>
				{
					var matches = regexItems.Where(y => y.Regex.IsMatch(s)).ToList();
					if (!matches.Any())
					{
						return null;
					}

					if (matches.Count > 1)
					{
						if (matches.Any(x => x.Result.RemoveIt) && !matches.All(x => x.Result.RemoveIt))
						{
							// note, collisions between codes should be resolved when they are created.
							n.Add(Notification.ErrorFor("Found multiple " + d + " mappings for " + s + " on line " + ln));
							return null;
						}
					}

					return matches.First().Result;
				};
			}

			var trie = new Trie<StringMatch>(type == StringMatchType.EndsWith, true);
			foreach (var item in items)
			{
				trie.Add(item.Text, item);
			}

			if (type == StringMatchType.Is)
			{
				return (s, ln, n, d) => trie.MatchExact(s);
			}

			if (type == StringMatchType.StartsWith)
			{
				return (s, ln, n, d) => trie.MatchStartOf(s);
			}

			if (type == StringMatchType.Contains)
			{
				return (s, ln, n, d) =>
				{
					var matches = trie.MatchContains(s);
					if (!matches.Any())
					{
						return null;
					}

					if (matches.Count > 1)
					{
						if (matches.Any(x => x.RemoveIt) && !matches.All(x => x.RemoveIt))
						{
							// note, collisions between codes should be resolved when they are created.
							n.Add(Notification.ErrorFor("Found multiple " + d + " mappings for " + s + " on line " + ln));
							return null;
						}
					}

					return matches.First();
				};
			}

			if (type == StringMatchType.EndsWith)
			{
				return (s, ln, n, d) => trie.MatchEndOf(s);
			}


			throw new NotImplementedException("Mapping group does not support StringMatchType "+type.Description);
		}

        [CanBeNull]
        public StringMatch TryGetMatch(string theirCodeOrString, int lineNumber, Notification notification, string description)
		{
			if (_resultCache.TryGetValue(theirCodeOrString, out var value))
			{
				return value;
			}
			foreach(var func in _keysToLookForByTypeInOrder)
			{
				var match = func(theirCodeOrString, lineNumber, notification, description);
				if (!(match is null))
				{
					_resultCache.Add(theirCodeOrString, match);
					return match;
				}
			}

			_resultCache.Add(theirCodeOrString, null);
			return null;
		}
	}
}