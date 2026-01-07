using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveMvbaPartyNames
	{
		IList<string> MvbaIntervenorNames { get; set; }
		IList<string> MvbaPartyNames { get; set; }
		IList<string> MvbaCollectingForList { get; set; }
		IList<string> MvbaPlaintiffNames { get; set; }
	}
}