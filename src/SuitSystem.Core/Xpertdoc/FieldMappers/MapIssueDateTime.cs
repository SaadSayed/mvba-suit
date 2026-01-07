using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapIssueDateTime : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveIssueDateTime t, TemplateData.TemplateData templateData)
		{
			t.IssueDate = ThreePartDateFormats.GetDate(templateData.IssueDay, templateData.IssueMonth, templateData.IssueYear);
			t.IssueTime = !string.IsNullOrEmpty(templateData.IssueTime) ? templateData.IssueTime : "____________ A.M./P.M.";
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveIssueDateTime;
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