using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAnyDefendantNeedsCertificateOfService : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveDefendantNeedsCertificateOfService t, SelectedData selectedData)
		{
			t.AnyDefendantNeedsCertificateOfService = selectedData.Case.ActiveDefendants.ToList().NeedsCertificateOfService();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveDefendantNeedsCertificateOfService;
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