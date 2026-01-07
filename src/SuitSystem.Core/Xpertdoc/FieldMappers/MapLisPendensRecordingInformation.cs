using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapLisPendensRecordingInformation : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveLisPendensRecordingInformation t, TemplateData.TemplateData templateData)
		{
			t.LisPendensRecordingInformation = templateData.LisPendensRecordingInformation;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveLisPendensRecordingInformation;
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