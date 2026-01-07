using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveActiveDefendants
	{
		IList<string> ActiveDefendantDescriptionsWithCapacity { get; set; }
		IList<string> ActiveDefendantNames { get; set; }
		IList<DefendantModelForTemplates> ActiveDefendants { get; set; }
	}
}