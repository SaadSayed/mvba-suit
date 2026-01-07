using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapActiveTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapActiveTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveActiveTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet();
			var activeTracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(requestedTracts.ToList(), templateData.TaxYearToBeExcluded, false, selectedData.DocumentType.TaxRecordSource, selectedData.DocumentType)).Result;
			t.ActiveTracts = activeTracts;
			var combinedTaxAssessorTitles = activeTracts
				.SelectMany(x => x.PropertyAccounts)
				.SelectMany(x => x.TaxRecordSummaries)
				.Select(x => x.TaxCollectorTitle)
				.Distinct()
				.ToArray()
				.Join(" and/or ");
			t.CombinedTaxAssessorTitles = combinedTaxAssessorTitles;
			t.TotalMarketValue = activeTracts.Sum(x => x.MarketValue);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveActiveTracts;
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