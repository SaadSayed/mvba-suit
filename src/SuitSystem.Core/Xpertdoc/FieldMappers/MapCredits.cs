using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCredits : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveCredits t, SelectedData selectedData)
		{
			var credits = selectedData.Credits;

			t.Credits = credits > 0 ? credits.FormatAsDollarValue() : "";
			t.HasCredits = credits > 0;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCredits;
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