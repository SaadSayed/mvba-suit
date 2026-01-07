using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapNoticeOfSaleCoverLetterDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapNoticeOfSaleCoverLetterDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveNoticeOfSaleCoverLetterDefendants t, SelectedData selectedData)
		{
			var defendants = selectedData.Defendants.Select(x => _mediator.Send(new ConvertToDefendantModelForNoticeOfSaleCoverLetter.Request(x)).Result).ToList();

			t.SelectedDefendants = defendants;
			if (defendants.Any())
			{
				t.HasSelectedDefendants = true;
				defendants.Last().AddPageBreak = selectedData.CaseAttorneys.Any();
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveNoticeOfSaleCoverLetterDefendants;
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