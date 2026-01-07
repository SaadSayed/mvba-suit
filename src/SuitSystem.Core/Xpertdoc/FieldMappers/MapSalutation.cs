using System;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSalutation : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveSalutation t, SelectedData selectedData)
		{
			if (!(selectedData.Claimant is null))
			{
				var nonNullJurisdiction = selectedData.Claimant.Jurisdiction.ToNonNull();
				if (nonNullJurisdiction.TaxCollectorSurname is null)
				{
					t.TaxCollectorSalutation = "";
				}
				else
				{
					t.TaxCollectorSalutation = (nonNullJurisdiction.TaxCollectorCourtesyTitle is null ? "" : nonNullJurisdiction.TaxCollectorCourtesyTitle.Description + " ") + nonNullJurisdiction.TaxCollectorSurname;
				}
			}
			else
			{
				t.TaxCollectorSalutation = "";
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSalutation;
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