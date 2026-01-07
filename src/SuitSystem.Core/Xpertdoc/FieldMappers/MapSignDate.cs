using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSignDate : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveSignDate t, TemplateData.TemplateData templateData)
		{
			t.SignDate = ThreePartDateFormats.GetDate(templateData.SignDay, templateData.SignMonth, templateData.SignYear);
			t.SignYear = templateData.SignYear.HasValue ? templateData.SignYear.ToString() : "________";
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSignDate;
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