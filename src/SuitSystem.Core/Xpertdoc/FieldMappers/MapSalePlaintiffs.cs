using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSalePlaintiffs : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveSalePlaintiffs t, SelectedData selectedData)
		{
			var casesOnSale = selectedData.Sale.Tracts.Select(x => x.Tract.Case).Distinct();
			t.Plaintiffs = casesOnSale.SelectMany(x => x.Plaintiffs).Select(x => x.Name.Trim()).Distinct().ToList().CombineAsEnglishSentence();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSalePlaintiffs;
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