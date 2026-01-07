using System;
using System.Collections.Generic;
using System.Linq;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TitleStylingTemplateData
	{
        public string CauseNumber { get; set; }
		public string CountyName { get; set; }
		public string CourtNumber { get; set; }
		public string DefendantStyling { get; set; }
		public bool IsInCountyCourtAtLaw { get; set; }
		public bool IsInDistrictCourt { get; set; }
		public bool IsTaxWarrant { get; set; }
		public IList<string> PlaintiffNames { get; set; } = new List<string>();
        public string PlaintiffStyling { get; set; }

		public override bool Equals(object obj)
		{
            if (!(obj is TitleStylingTemplateData other))
			{
				return false;
			}

			return Equals(other);
		}

		protected bool Equals(TitleStylingTemplateData other)
		{
			if (!string.Equals(CauseNumber, other.CauseNumber))
				return false;
			if (!string.Equals(CountyName, other.CountyName))
				return false;
			if (!string.Equals(CourtNumber, other.CourtNumber))
				return false;
			if (!string.Equals(DefendantStyling, other.DefendantStyling))
				return false;
			if (IsInCountyCourtAtLaw != other.IsInCountyCourtAtLaw)
				return false;
			if (IsInDistrictCourt != other.IsInDistrictCourt)
				return false;
			if (IsTaxWarrant != other.IsTaxWarrant)
				return false;
			// ReSharper disable PossibleNullReferenceException
			if ((PlaintiffNames is null != other.PlaintiffNames is null || !(PlaintiffNames is null)) && (PlaintiffNames.Count != other.PlaintiffNames.Count || !PlaintiffNames.Zip(other.PlaintiffNames, (x,y)=>new Tuple<string,string>(x,y)).All(x=>string.Equals(x.Item1, x.Item2))))
				// ReSharper restore PossibleNullReferenceException
				return false;
			return string.Equals(PlaintiffStyling, other.PlaintiffStyling);
		}

		public override int GetHashCode()
		{
			unchecked
			{
				var hashCode = !(CauseNumber is null) ? CauseNumber.GetHashCode() : 0;
				hashCode = (hashCode * 397) ^ (!(CountyName is null) ? CountyName.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(CourtNumber is null) ? CourtNumber.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(DefendantStyling is null) ? DefendantStyling.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ IsInCountyCourtAtLaw.GetHashCode();
				hashCode = (hashCode * 397) ^ IsInDistrictCourt.GetHashCode();
				hashCode = (hashCode * 397) ^ IsTaxWarrant.GetHashCode();
				hashCode = (hashCode * 397) ^ (!(PlaintiffNames is null) ? PlaintiffNames.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PlaintiffStyling is null) ? PlaintiffStyling.GetHashCode() : 0);
				return hashCode;
			}
		}
	}

	[Serializable]
	public class SalesOfficerSignatureTemplateData
	{
		public string DeputyName { get; set; }
		public string FilingCounty { get; set; }
		public bool HasDeputy { get; set; }
		public string SalesOfficer { get; set; }
		public string SalesOfficerName { get; set; }
	}

	[Serializable]
	public class SheriffDeedNotaryTemplateData
	{
		public string DeputyName { get; set; }
		public string FilingCounty { get; set; }
		public string SalesOfficer { get; set; }
		public string SignDate { get; set; }
	}
}