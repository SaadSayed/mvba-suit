using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveBankruptcyAttorneys
	{
		IList<BankruptcyAttorneyModelForTemplates> Attorneys { get; set; }
		bool HasDebtorAttorney { get; set; }
	}
}