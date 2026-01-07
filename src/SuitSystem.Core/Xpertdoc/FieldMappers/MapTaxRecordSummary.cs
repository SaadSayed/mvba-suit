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
	public sealed class MapTaxRecordSummary : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapTaxRecordSummary(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveTaxRecordSummary t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var displayIntervenorTaxes = selectedData.DocumentType.IncludeIntervenorTaxes();

			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet();
			t.TaxRecordSummaryTemplateData = _mediator.Send(new ConvertToTaxRecordSummaryTemplateData.Request(templateData,
				selectedData.Case,
				selectedData.DocumentType,
				requestedTracts,
				displayIntervenorTaxes)).Result;
			t.TaxRecordSummaryTemplateData.HideMarketValue = selectedData.DocumentType.HideMarketValue();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveTaxRecordSummary;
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