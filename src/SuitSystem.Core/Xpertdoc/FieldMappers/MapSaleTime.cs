using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleTime : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveSaleTime t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var saleTime = selectedData.Sale is null ? templateData.SaleTime : selectedData.Sale.SaleTime;
			t.SaleTime = saleTime;
			t.HasSaleTime = !(saleTime is null);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleTime;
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