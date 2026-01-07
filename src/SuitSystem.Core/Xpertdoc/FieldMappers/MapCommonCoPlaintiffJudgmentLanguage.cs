using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCommonCoPlaintiffJudgmentLanguage : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
        {
            Map(t, selectedData);
        }

        private static void Map(dynamic t, SelectedData selectedData)
        {
            var judgmentLanguage = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet()
                .SelectMany(x => x.TractCoPlaintiffs)
                .Where(x => selectedData.DocumentType.AddCoPlaintiffs(x.CommonCoPlaintiff))
                .Select(x => x.CommonCoPlaintiff.JudgmentLanguage)
                .Distinct()
                .ToList().Join(" ");
            t.JudgmentLanguage = judgmentLanguage;
            t.HasJudgmentLanguage = !string.IsNullOrEmpty(judgmentLanguage);
        }

        private static bool IsMatch(object target)
		{
			return target is IHaveCommonCoPlaintiffJudgmentLanguage;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}