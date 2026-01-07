using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapFileDate : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveFileDate t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (!templateData.UseBlankForFileDate)
			{
				t.FileDate = new[]
					{
						selectedData.Case.LatestInterventionAmendFileDate,
						selectedData.Case.LatestPetitionAmendFileDate,
						selectedData.Case.FileDate
					}
					.Where(x => !(x is null))
					.OrderByDescending(x => x)
					.FirstOrDefault();
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveFileDate;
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