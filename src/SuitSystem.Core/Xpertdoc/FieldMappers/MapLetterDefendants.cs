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
	public sealed class MapLetterDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapLetterDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveLetterDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var numberOfInLineTracts = 1;
			if (templateData.DocumentTypes.Any(x => x.Category == DocumentCategory.PreSuitLetters))
			{
				numberOfInLineTracts = 2;
			}

			var selectedDefendants = _mediator.Send(new ConvertToLetterDefendantModelForTemplatesList.Request(selectedData.Defendants,
				templateData.SettingLocationType,
				templateData.TrialCourt,
				templateData.TrialCourtType,
				templateData.OtherLocation,
				templateData.TaxYearToBeExcluded,
				numberOfInLineTracts,
				selectedData.DocumentType)).Result;
			t.SelectedDefendants = selectedDefendants;
			t.HasSelectedDefendants = selectedDefendants.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveLetterDefendants;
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