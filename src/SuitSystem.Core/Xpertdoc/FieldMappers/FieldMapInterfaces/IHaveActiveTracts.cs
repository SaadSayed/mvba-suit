using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces
{
	public interface IHaveActiveTracts
	{
		IReadOnlyList<TractModelForTemplates> ActiveTracts { get; set; }
		string CombinedTaxAssessorTitles { get; set; }
		decimal TotalMarketValue { get; set; }
	}
}