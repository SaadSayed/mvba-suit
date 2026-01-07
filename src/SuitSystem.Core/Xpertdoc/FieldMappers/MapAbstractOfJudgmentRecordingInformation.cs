using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAbstractOfJudgmentRecordingInformation :  MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveAbstractOfJudgmentRecordingInformation t, TemplateData.TemplateData templateData)
		{
			t.AbstractOfJudgmentRecordingInformation = templateData.AbstractOfJudgmentRecordingInformation;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAbstractOfJudgmentRecordingInformation;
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