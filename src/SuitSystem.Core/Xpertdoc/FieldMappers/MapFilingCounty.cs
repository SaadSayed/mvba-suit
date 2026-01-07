using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapFilingCounty : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveFilingCounty t, SelectedData selectedData)
		{
			var filingCounty = !(selectedData.Case is null) ? selectedData.Case.FilingCounty : selectedData.Sale.County;
			t.FilingCounty = filingCounty?.Name;
			t.CountySeat = filingCounty?.CountySeat;
			t.ExecutingOfficerName = (filingCounty?.ServiceOfficer).OrDefault().Description;
		}

		private static bool IsMatch(object target, SelectedData selectedData)
		{
			if (!(target is IHaveFilingCounty))
			{
				return false;
			}
			return !(selectedData.Case is null) || !(selectedData.Sale is null);
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target, notification.SelectedData))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}