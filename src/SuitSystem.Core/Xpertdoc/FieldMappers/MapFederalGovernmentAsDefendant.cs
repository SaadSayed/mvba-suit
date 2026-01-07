using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapFederalGovernmentAsDefendant : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveFederalGovernmentAsDefendant t, SelectedData selectedData)
		{
			t.HasFederalGovernmentAsDefendant = selectedData.Case.ActiveDefendants.HasFederalDefendant();
			t.HasNonFederalDefendant = selectedData.Case.ActiveDefendants.HasNonFederalDefendant();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveFederalGovernmentAsDefendant;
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