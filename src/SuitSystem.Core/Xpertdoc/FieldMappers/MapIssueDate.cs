using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapIssueDate : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveIssueDate t, TemplateData.TemplateData templateData)
		{
			t.IssueDate = ThreePartDateFormats.GetDate(templateData.IssueDay, templateData.IssueMonth, templateData.IssueYear);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveIssueDate;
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