using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveAttorneys
	{
		IList<AttorneyModelForTemplates> Attorneys { get; set; }
	}
}