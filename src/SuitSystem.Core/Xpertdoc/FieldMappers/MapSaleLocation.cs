using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleLocation : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveSaleLocation t, SelectedData selectedData)
		{
			t.SaleLocation = selectedData.Sale.SaleLocation;
			t.HasSaleLocation = !string.IsNullOrEmpty(selectedData.Sale.SaleLocation);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleLocation;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}