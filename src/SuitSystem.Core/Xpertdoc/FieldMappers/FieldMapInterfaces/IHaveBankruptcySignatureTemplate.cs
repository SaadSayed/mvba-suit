using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveBankruptcySignatureTemplate
	{
		BankruptcySignatureModelForTemplates SignatureTemplate { get; set; }
	}
}