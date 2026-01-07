using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAmendedProofOfClaim : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveAmendedProofOfClaim t, TemplateData.TemplateData templateData)
		{
			t.IsAmendedProofOfClaim = templateData.IsAmendedProofOfClaim;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAmendedProofOfClaim;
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