using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapNoticeOfSaleCoverLetterAttorneys : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapNoticeOfSaleCoverLetterAttorneys(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveNoticeOfSaleCoverLetterAttorneys t, SelectedData selectedData)
		{
			var attorneys = selectedData.CaseAttorneys.Select(x => _mediator.Send(new ConvertToAttorneyModelForNoticeOfSaleCoverLetter.Request(x)).Result).ToList();

			t.SelectedAttorneys = attorneys;
			if (attorneys.Any())
			{
				t.HasSelectedAnswers = true;
				attorneys.Last().AddPageBreak = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveNoticeOfSaleCoverLetterAttorneys;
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