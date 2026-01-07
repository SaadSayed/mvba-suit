using System;

namespace SuitSystem.Core.Domain.Converters
{
	public class PlaintiffNamingInfo : IEquatable<PlaintiffNamingInfo>
	{
		public PlaintiffNamingInfo()
		{
		}

		public PlaintiffNamingInfo(Subjurisdiction subjurisdiction)
		{
			IsSelfCollecting = subjurisdiction.SelfCollect;
			SubjurisdictionsArePlaintiffs = subjurisdiction.Jurisdiction.SubjurisdictionsArePlaintiffs;
			ProcessingSequence = SubjurisdictionsArePlaintiffs ? subjurisdiction.DisplayOrderNumber : subjurisdiction.Jurisdiction.DisplayOrderNumber;
			JurisdictionPlaintiffName = subjurisdiction.Jurisdiction.PlaintiffLongName;
			SubjurisdictionPlaintiffName = subjurisdiction.SuitName;
		}

		public bool IsSelfCollecting { get; set; }
		public string JurisdictionPlaintiffName { get; set; }
		public int ProcessingSequence { get; set; }
		public string SubjurisdictionPlaintiffName { get; set; }
		public bool SubjurisdictionsArePlaintiffs { get; set; }

		public bool Equals(PlaintiffNamingInfo other)
		{
			if (other is null)
			{
				return false;
			}
			if (ReferenceEquals(this, other))
			{
				return true;
			}
			return other.IsSelfCollecting.Equals(IsSelfCollecting) &&
				Equals(other.SubjurisdictionPlaintiffName, SubjurisdictionPlaintiffName) &&
				Equals(other.JurisdictionPlaintiffName, JurisdictionPlaintiffName) &&
				other.ProcessingSequence == ProcessingSequence &&
				other.SubjurisdictionsArePlaintiffs == SubjurisdictionsArePlaintiffs;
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
			if (obj.GetType() != typeof(PlaintiffNamingInfo))
			{
				return false;
			}
			return Equals((PlaintiffNamingInfo)obj);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(IsSelfCollecting, SubjurisdictionsArePlaintiffs, SubjurisdictionPlaintiffName, JurisdictionPlaintiffName, ProcessingSequence);
		}

		public string GetPlaintiffName()
		{
			if (SubjurisdictionsArePlaintiffs)
			{
				return SubjurisdictionPlaintiffName;
			}
			return JurisdictionPlaintiffName;
		}
	}
}