using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveCivilCaseInfoSheetData
	{
		IList<string> ActiveDefendantNamesPageTwo { get; set; }
		bool NeedSecondPageOfDefendants { get; set; }
		bool NeedSecondPageOfPlaintiffs { get; set; }
		IList<string> PlaintiffNamesPageTwo { get; set; }
		bool CheckPart4Checkbox { get; set; }
	}
}