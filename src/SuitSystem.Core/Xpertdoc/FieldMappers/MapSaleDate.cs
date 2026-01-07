using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleDate : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveSaleDate t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var day = selectedData.Sale?.SaleDate.Day ?? templateData.SaleDay;
			var month = selectedData.Sale is null ? templateData.SaleMonth : selectedData.Sale.SaleDate.GetMonth();
			var year = selectedData.Sale?.SaleDate.Year ?? templateData.SaleYear;
			t.SaleDate = ThreePartDateFormats.GetDate(day, month, year);
			if (!(selectedData.Sale is null))
			{
				t.ShortSaleDate = selectedData.Sale.SaleDate.DisplayAs_September_23_1976();
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleDate;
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