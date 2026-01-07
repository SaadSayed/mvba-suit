using System;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveBankruptcyCaseInfo
	{
		string CaseNumber { set; }
		string CaseStatus { set; }
		DateTime? CaseStatusDate { set; }
		string ChapterType { set; }
		string CourtDescription { set; }
		string District { set; }
		string Division { set; }
		string State { set; }
	}
}