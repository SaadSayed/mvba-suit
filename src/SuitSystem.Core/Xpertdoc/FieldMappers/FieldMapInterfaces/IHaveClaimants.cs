using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveClaimants
	{
		ClaimantsModelForTemplates Claimants { get; set; }
		bool HasEstimatedTaxes { get; set; }
		string EstimatedTaxYear { get; set; }
		string EstimatedTaxTotal { get; set; }
		bool IncludeAdequateProtectionLanguage { get; set; }
	}
}