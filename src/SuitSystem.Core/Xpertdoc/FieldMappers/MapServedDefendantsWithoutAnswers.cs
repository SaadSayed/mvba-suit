using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapServedDefendantsWithoutAnswers : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveServedDefendantsWithoutAnswers t, SelectedData selectedData)
		{
			t.HasServedDefendantsWithoutAnswers = selectedData.Case.ActiveDefendants.HasBeenServedWithoutAnswer();
			t.ServedDefendants = selectedData.Case.ActiveDefendants.FormatServedDefendants();
			if (t.ServedDefendants.Length == 0)
			{
				t.HasServedDefendantsWithoutAnswers = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveServedDefendantsWithoutAnswers;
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