using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapIssueMonthAndYear : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveIssueMonthAndYear t, TemplateData.TemplateData templateData)
		{
			t.IssueMonthAndYear = ThreePartDateFormats.GetDate(null, templateData.IssueMonth, templateData.IssueYear);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveIssueMonthAndYear;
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