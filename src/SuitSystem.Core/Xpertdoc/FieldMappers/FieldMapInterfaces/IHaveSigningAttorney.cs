using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveSigningAttorney
	{
		AttorneyModelForTemplates SigningAttorney { get; set; }
	}

	public interface IHaveClerkOrAttorneySignatureSelection
	{
		bool HasClerkSignature { get; set; }
	}

	public interface IHaveSigningAttorneyForMiscellaneousDocuments
	{
		AttorneyModelForTemplates SigningAttorney { get; set; }
	}
}