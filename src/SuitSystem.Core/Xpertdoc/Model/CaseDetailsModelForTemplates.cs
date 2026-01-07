using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class CaseDetailsModelForTemplates
	{
		public string CauseNumber { get; set; }
		public string Court { get; set; }
		public string DefendantStyling { get; set; }
		public string FilingCounty { get; set; }
		public string PlaintiffStyling { get; set; }
		public string TrialCourt { get; set; }
		public bool OtherLocation { get; set; }

		public override bool Equals(object obj)
		{
            if (!(obj is CaseDetailsModelForTemplates other))
			{
				return false;
			}

			return Equals(other);
		}

		protected bool Equals(CaseDetailsModelForTemplates other)
		{
			return string.Equals(CauseNumber, other.CauseNumber) && string.Equals(Court, other.Court) && string.Equals(DefendantStyling, other.DefendantStyling) && string.Equals(FilingCounty, other.FilingCounty) && string.Equals(PlaintiffStyling, other.PlaintiffStyling) && string.Equals(TrialCourt, other.TrialCourt) && OtherLocation == other.OtherLocation;
		}

		public override int GetHashCode()
		{
			unchecked
			{
				var hashCode = !(CauseNumber is null) ? CauseNumber.GetHashCode() : 0;
				hashCode = (hashCode * 397) ^ (!(Court is null) ? Court.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(DefendantStyling is null) ? DefendantStyling.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(FilingCounty is null) ? FilingCounty.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PlaintiffStyling is null) ? PlaintiffStyling.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(TrialCourt is null) ? TrialCourt.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ OtherLocation.GetHashCode();
				return hashCode;
			}
		}
	}
}