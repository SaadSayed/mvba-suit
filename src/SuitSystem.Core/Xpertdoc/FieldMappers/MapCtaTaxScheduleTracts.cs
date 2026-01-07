using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCtaTaxScheduleTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapCtaTaxScheduleTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveCtaTaxScheduleTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet();
			t.CtaTaxScheduleTracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(requestedTracts.ToList(),
				templateData.TaxYearToBeExcluded,
				false,
				selectedData.DocumentType.TaxRecordSource,
				selectedData.DocumentType)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCtaTaxScheduleTracts;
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