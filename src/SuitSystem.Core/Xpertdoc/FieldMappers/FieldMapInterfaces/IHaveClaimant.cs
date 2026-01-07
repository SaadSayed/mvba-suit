using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveClaimant
	{
		ClaimantModelForTemplates Claimant { get; set; }
	}
}