using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveLiableDefendants
	{
		bool HasNonLiableDefendants { get; set; }
		IList<DefendantModelForTemplates> LiableDefendants { get; set; }
		IList<DefendantModelForTemplates> NonLiableDefendants { get; set; }
	}
}