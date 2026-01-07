using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapLetterAttorneys : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapLetterAttorneys(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveLetterAttorneys t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.CaseAttorneys is null || selectedData.CaseAttorneys.Count == 0)
			{
				return;
			}

			var numberOfInLineTracts = 1;
			if (templateData.DocumentTypes.Any(x => x.Category == DocumentCategory.PreSuitLetters))
			{
				numberOfInLineTracts = 2;
			}

			t.SelectedAttorneys = _mediator.Send(new ConvertToLetterAttorneyModelForTemplatesList.Request(
				selectedData.CaseAttorneys,
				templateData.TaxYearToBeExcluded,
				numberOfInLineTracts,
				selectedData.DocumentType,
				templateData.SettingLocationType,
				templateData.TrialCourt is null ? "" : templateData.TrialCourt.CourtNumber,
				templateData.TrialCourtType,
				templateData.OtherLocation)).Result;
			t.HasSelectedAttorneys = selectedData.CaseAttorneys.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveLetterAttorneys;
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