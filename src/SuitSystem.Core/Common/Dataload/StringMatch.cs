using System;

namespace SuitSystem.Core.Common.Dataload
{
	public class StringMatch : IEquatable<StringMatch>
	{
		public string Text { get;set; }
		public StringMatchType MatchType { get; set; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Comment { get; set; }
		public bool RemoveIt { get; set; }

		public bool IsMatch(string line)
		{
			return (MatchType??StringMatchType.Is).IsMatch(Text/*key*/, line);
		}

		public Tuple<string, int> GetMatch(string line)
		{
			return MatchType.GetMatch(Text, line);
		}

		public bool Equals(StringMatch other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return string.Equals(Text, other.Text) && Equals(MatchType, other.MatchType) && RemoveIt == other.RemoveIt;
		}

		public override bool Equals(object obj)
		{
			if (obj is null)
			{
				return false;
			}

			if (ReferenceEquals(this, obj))
			{
				return true;
			}

			if (obj.GetType() != GetType())
			{
				return false;
			}

			return Equals((StringMatch)obj);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Text, MatchType, RemoveIt);
		}
	}
}