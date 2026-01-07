using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveTaxMaster
	{
		bool HasTaxMaster { get; set; }
		TaxMasterTemplateData TaxMasterTemplateData { get; set; }
	}
}