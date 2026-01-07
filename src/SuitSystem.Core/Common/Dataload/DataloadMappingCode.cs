using System;
using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

using Newtonsoft.Json;

namespace SuitSystem.Core.Common.Dataload
{
	public class DataloadMappingCode : IEquatable<DataloadMappingCode>
	{
        [CanBeNull]
		private string _ourCode;
		public string Comment { get; set; }
		public string JurisdictionKey { get; set; }

		public DateTime? LastUsed { get; set; }
		[JsonIgnore] // prevent serialization to ravendb
		public bool Used { get; set; }
        [CanBeNull]
        public string OurCode
		{
			get => Ignore ? null : _ourCode;
			set => _ourCode = value;
		}
		public string TheirCode { get; set; }
		public string OurOtherCode { get; set; }
		public bool Ignore { get; set; }

		public static string GetDataloadMappingCodeId(string jurisdictionKey, string selectedMappingCode, string ourCode, string theirCode)
		{
			return $"{jurisdictionKey}_{selectedMappingCode}_{ourCode}_{theirCode}";
		}
		public StringMatchType MatchType { get; set; } = StringMatchType.Is;

		public bool IsMatch(string lookInThis)
		{
			return MatchType.IsMatch(TheirCode/*look for this*/, lookInThis);
		}

		public bool Equals(DataloadMappingCode other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return string.Equals(Comment, other.Comment) && 
			       string.Equals(JurisdictionKey, other.JurisdictionKey) && 
			       string.Equals(OurCode, other.OurCode) && 
			       string.Equals(OurOtherCode, other.OurOtherCode) && 
			       string.Equals(TheirCode, other.TheirCode) && 
			       Equals(MatchType, other.MatchType);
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

			return Equals((DataloadMappingCode)obj);
		}

		public override string ToString()
		{
			return MatchType.Description+"("+TheirCode+")";
		}

		[SuppressMessage("ReSharper", "NonReadonlyMemberInGetHashCode")]
        public override int GetHashCode()
		{
			unchecked
			{
				var hashCode = !(Comment is null) ? Comment.GetHashCode() : 0;
				hashCode = (hashCode * 397) ^ (!(JurisdictionKey is null) ? JurisdictionKey.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(OurCode is null) ? OurCode.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(OurOtherCode is null) ? OurOtherCode.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(TheirCode is null) ? TheirCode.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(MatchType is null) ? MatchType.GetHashCode() : 0);
				return hashCode;
			}
		}
	}
}