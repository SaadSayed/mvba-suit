using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapClerkOrAttorneySignatureSelection : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveClerkOrAttorneySignatureSelection t, TemplateData.TemplateData templateData)
		{
			t.HasClerkSignature = templateData.ClerkOrAttorneySignatureSelection == ClerkOrAttorneySignatureType.Clerk.Key;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveClerkOrAttorneySignatureSelection;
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