using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Service.EnterpriseData
{
	public class SubjurisdictionKey
	{
		public string JurisdictionKey { get; }
		public string SubjurisdictionCode { get; }

		public SubjurisdictionKey(string jurisdictionKey, string subjurisdictionCode)
		{
			JurisdictionKey = jurisdictionKey;
			SubjurisdictionCode = subjurisdictionCode;
		}
		public SubjurisdictionKey(string full)
		{
			var parts = full.Split('_');
			JurisdictionKey = parts[0];
			SubjurisdictionCode = parts[1];
		}

		public override string ToString()
		{
			return Subjurisdiction.CreateKey(JurisdictionKey, SubjurisdictionCode);
		}
	}
}