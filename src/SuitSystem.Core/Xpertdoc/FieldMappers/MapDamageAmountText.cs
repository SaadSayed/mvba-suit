using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapDamageAmountText : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveDamageAmountText t, SelectedData selectedData)
		{
			if (selectedData.Case.FilingCounty is null)
			{
				t.HasDamageAmountText = false;
				t.DamageAmountText = "";
				return;
			}

			var possibleDamageCodes = selectedData.Case.FilingCounty.EFileTexasDamageAmountTypeConfigurations.OrderByDescending(x => x.DamageAmountType.MinAmount).ToArray();

			var totalDue = selectedData.Case.Tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).Sum(x => x.CurrentTotalDue);
			var damageCode = possibleDamageCodes.FirstOrDefault(x => x.DamageAmountType.MinAmount <= totalDue);
			if (damageCode is null)
			{
				t.DamageAmountText = "";
				t.HasDamageAmountText = false;
				return;
			}

			t.DamageAmountText = damageCode.DamageAmountType.DisplayDescription;
			t.HasDamageAmountText = true;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveDamageAmountText;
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