using System.Linq;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	public sealed class MapSaleCourtTypes : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveSaleCourtTypes t, SelectedData selectedData)
		{
			var courtTypes = selectedData.Tracts
				.Select(x => x.Case)
				.Select(x => x.FilingCourtType)
				.Distinct()
				.ToList();
			if (courtTypes.Any(x => x is null))
			{
				throw new TemplateGenerationException($"Cannot create a {selectedData.DocumentType.Description} for cases that have not been filed");
			}

			t.CourtTypes = courtTypes
				.Select(x => x.Description)
				.ToList().CombineAsEnglishSentence();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleCourtTypes;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}