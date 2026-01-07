using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHavePropertyOwners
	{
		bool HasPropertyOwners { get; set; }
		IList<DefendantModelForTemplates> PropertyOwners { get; set; }
		IList<DefendantDescriptionModelForTaxWarrantTemplates> PropertyOwnersDescriptionsWithCapacity { get; set; }
		IList<string> PropertyOwnersNames { get; set; }
	}
}