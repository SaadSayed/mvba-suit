using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleNewspaperDetails : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private static void Map(IHaveSaleNewspaperDetails t, TemplateData.TemplateData templateData)
		{
			t.NewspaperName = templateData.Sale.Newspaper?.Name;
			t.PublicationDate1 = templateData.Sale.PublicationDate1;
			t.PublicationDate2 = templateData.Sale.PublicationDate2;
			t.PublicationDate3 = templateData.Sale.PublicationDate3;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleNewspaperDetails;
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