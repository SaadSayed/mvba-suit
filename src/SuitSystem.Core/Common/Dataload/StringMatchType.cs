using System;
using System.Text.RegularExpressions;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public class StringMatchType : NamedConstant<StringMatchType>
	{
		public static readonly StringMatchType Contains = new StringMatchType("contains", "Contains", (key,line)=>line.IndexOf(key, StringComparison.CurrentCultureIgnoreCase) != -1, (key,line) => new Tuple<string, int>(key, line.IndexOf(key, StringComparison.CurrentCultureIgnoreCase)), 4);
		public static readonly StringMatchType Is = new StringMatchType("is", "Is", (key,line)=>line.Equals(key, StringComparison.CurrentCultureIgnoreCase), (key,line) => new Tuple<string, int>(key, 0), 1);
		public static readonly StringMatchType StartsWith = new StringMatchType("starts.with", "Starts With", (key,line)=>line.StartsWith(key, StringComparison.CurrentCultureIgnoreCase), (key,line)=> new Tuple<string, int>(key, 0), 2);
		public static readonly StringMatchType EndsWith = new StringMatchType("ends.with", "Ends With", (key,line)=>line.EndsWith(key, StringComparison.CurrentCultureIgnoreCase), (key, line) => new Tuple<string, int>(key, line.Length - key.Length), 3);
		public static readonly StringMatchType RegularExpression = new StringMatchType("regex", "Regular Expression", (pattern,line)=>Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase), (pattern,line)=>
		{
			var match = Regex.Matches(line, pattern, RegexOptions.IgnoreCase)[0];
			return new Tuple<string, int>(match.Value, match.Index);
		}, 5);

		private StringMatchType(string key, string description, Func<string, string, bool> isMatch, Func<string, string, Tuple<string, int>> getMatch, int matchOrder)
		{
			Add(key, this);
			Description = description;
			IsMatch = isMatch;
			GetMatch = getMatch;
			MatchOrder = matchOrder;
		}

		public string Description { get; }
		public Func<string, string, bool> IsMatch { get; }
		public Func<string, string, Tuple<string, int>> GetMatch { get; }
		public int MatchOrder { get; }
	}
}