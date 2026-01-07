using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSigningAttorneyForMiscellaneousDocuments : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveSigningAttorneyForMiscellaneousDocuments t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.Defendants.Any())
			{
				selectedData.Case = selectedData.Defendants.First().Case;
			}
			else if (selectedData.CaseAttorneys.Any())
			{
				selectedData.Case = selectedData.CaseAttorneys.First().Case;
			}

			t.SigningAttorney = selectedData.CaseAttorneyLookup.Get(templateData.SigningAttorney);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSigningAttorneyForMiscellaneousDocuments;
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