using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHavePurchasers
	{
		bool HasPurchaser { get; set; }
		IList<DefendantModelForTemplates> Purchasers { get; set; }
		IList<DefendantDescriptionModelForTaxWarrantTemplates> PurchasersDescriptionsWithCapacity { get; set; }
		IList<string> PurchasersNames { get; set; }
	}
}