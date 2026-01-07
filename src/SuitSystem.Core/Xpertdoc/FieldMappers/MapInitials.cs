using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapInitials : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveInitials t, TemplateData.TemplateData templateData)
		{
			var signingAttorney = templateData.SigningAttorney;
			t.AttorneyInitials = signingAttorney?.Initials.ToUpper() ?? "";
			t.UserInitials = templateData.CreatedBy.Initials?.ToLower() ?? "";
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveInitials;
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