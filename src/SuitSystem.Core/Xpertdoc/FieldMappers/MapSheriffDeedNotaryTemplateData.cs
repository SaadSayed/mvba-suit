using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSheriffDeedNotaryTemplateData : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveSheriffDeedNotary t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var sale = selectedData.Sale;
			t.SheriffDeedNotary = new SheriffDeedNotaryTemplateData
			{
				DeputyName = sale.UseBlankDeputy ? MapDeputy.Blank : sale.DeputySaleOfficer,
				FilingCounty = sale.County.Name,
				SalesOfficer = sale.SaleOfficer.LawOfficerType.Description,
				SignDate = ThreePartDateFormats.GetDate(templateData.SignDay, templateData.SignMonth, templateData.SignYear)
			};
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSheriffDeedNotary;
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