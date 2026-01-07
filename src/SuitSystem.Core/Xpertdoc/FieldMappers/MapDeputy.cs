using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapDeputy : NotificationHandler<MapTemplateDataRequest>
	{
		public const string Blank = "___________________";

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveDeputy t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var deputy = templateData.DeputySaleOfficer ?? selectedData.Sale?.DeputySaleOfficer;

			if (deputy is null && (selectedData.Sale is null || !selectedData.Sale.UseBlankDeputy))
			{
				return;
			}

			t.HasDeputy = true;
			t.DeputyName = selectedData.Sale?.UseBlankDeputy??false ? Blank : deputy;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveDeputy;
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