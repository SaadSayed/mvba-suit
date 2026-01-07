using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapProSeAnswers : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map((IHaveProSeAnswers)t, selectedData);
		}

		private static void Map(IHaveProSeAnswers t, SelectedData selectedData)
		{
			t.HasProSeAnswers = selectedData.Case.ActiveDefendants.HasProSeAnswers();
			t.ProSeAnswers = selectedData.Case.ActiveDefendants.FormatProSeAnswers();
			if (t.Answers.Length == 0)
			{
				t.HasAnswers = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveProSeAnswers;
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