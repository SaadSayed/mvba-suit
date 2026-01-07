using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveDebtors
	{
		string DebtorAddresses { set; }
		string DebtorNames { set; }
		string DebtorOtherNames { set; }
		List<ParticipantModelForTemplates> Debtors { set; get; }
	}
}