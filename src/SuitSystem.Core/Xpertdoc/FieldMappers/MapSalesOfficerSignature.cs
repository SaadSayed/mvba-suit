using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSalesOfficerSignature : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveSalesOfficerSignature t, SelectedData selectedData)
		{
			var sale = selectedData.Sale;
			var saleOfficer = sale.SaleOfficer;

			t.SalesOfficerSignature = new SalesOfficerSignatureTemplateData
			{
				SalesOfficerName = saleOfficer.Name,
				SalesOfficer = saleOfficer.LawOfficerType.Description,
				FilingCounty = sale.County.Name,
				DeputyName = sale.UseBlankDeputy ? MapDeputy.Blank : sale.DeputySaleOfficer,
				HasDeputy = !sale.DeputySaleOfficer.IsNullOrEmpty()
			};
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSalesOfficerSignature;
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