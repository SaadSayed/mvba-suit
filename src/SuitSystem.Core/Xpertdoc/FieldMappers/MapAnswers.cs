using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAnswers : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map((IHaveAnswers)t, selectedData);
		}

		private static void Map(IHaveAnswers t, SelectedData selectedData)
		{
			t.HasAnswers = selectedData.Case.ActiveDefendants.HasAnswers();
			t.Answers = selectedData.Case.ActiveDefendants.FormatAnswers();
			if (t.Answers.Length == 0)
			{
				t.HasAnswers = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAnswers;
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