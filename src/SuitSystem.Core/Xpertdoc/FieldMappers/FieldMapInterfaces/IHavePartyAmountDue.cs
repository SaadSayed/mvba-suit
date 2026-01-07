using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHavePartyAmountDue
	{
		bool AllIntervenorsHaveTaxesDue { get; set; }
		IList<PartyAmountModelForTemplates> CoPlaintiffAmountsDue { get; set; }
		bool HasCoPlaintiffs { get; }
		bool HasIntervenors { get; }
		IList<PartyAmountModelForTemplates> IntervenorAmountsDue { get; set; }
		IList<PartyAmountModelForTemplates> PlaintiffAmountsDue { get; set; }
		string TotalBalanceDue { get; set; }
		string TotalBalanceDueWithoutIntervenorAmounts { get; set; }
	}
}