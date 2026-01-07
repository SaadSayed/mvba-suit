using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveSalesOfficerSignature
	{
		SalesOfficerSignatureTemplateData SalesOfficerSignature { get; set; }
	}

	public interface IHaveSheriffDeedNotary
	{
		SheriffDeedNotaryTemplateData SheriffDeedNotary { get; set; }
	}
}