using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAnswersWithoutProSe : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveAnswersWithoutProSe t, SelectedData selectedData)
		{
			t.HasAnswersWithoutProSe = selectedData.Case.ActiveDefendants.HasAnswersWithoutProSe();
			t.AnswersWithoutProSe = selectedData.Case.ActiveDefendants.FormatAnswerWithoutProSeAnswers();
			if (t.Answers.Length == 0)
			{
				t.HasAnswers = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAnswersWithoutProSe;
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