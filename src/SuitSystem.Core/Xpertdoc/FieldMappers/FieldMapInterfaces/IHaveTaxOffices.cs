using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveTaxOffices
	{
		IList<TaxOfficeModelForTemplates> TaxOffices { get; set; }
	}
}