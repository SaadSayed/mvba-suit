using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveCtaTaxScheduleTracts
	{
		IReadOnlyList<TractModelForTemplates> CtaTaxScheduleTracts { get; set; }
	}
}