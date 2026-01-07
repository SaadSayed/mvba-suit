using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHavePropertyLienholders
	{
		bool HasPropertyLienholders { get; set; }
		IList<DefendantModelForTemplates> PropertyLienholders { get; set; }
		IList<DefendantDescriptionModelForTaxWarrantTemplates> PropertyLienholdersDescriptionsWithCapacity { get; set; }
		IList<string> PropertyLienholdersNames { get; set; }
	}
}