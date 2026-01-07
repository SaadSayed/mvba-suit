using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSeizureDate : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveSeizureDate t, TemplateData.TemplateData templateData)
		{
			t.SeizureDate = ThreePartDateFormats.GetDate(templateData.SeizureDay, templateData.SeizureMonth, templateData.SeizureYear);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSeizureDate;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData);
		}
	}
}