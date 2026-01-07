using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapPartyAmountDue : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPartyAmountDue(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHavePartyAmountDue t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet();
			var plaintiffTaxRecordSummaries = _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(
				requestedTracts.ToList(),
				selectedData.DocumentType.TaxRecordSource,
				templateData.TaxYearToBeExcluded,
				selectedData.DocumentType)).Result;

			var intervenorTaxRecordSummaries = _mediator.Send(new ConvertToIntervenorTaxRecordSummaryModelForTemplatesList.Request(requestedTracts)).Result;

			t.AllIntervenorsHaveTaxesDue = true; // default to true
			t.PlaintiffAmountsDue = _mediator.Send(new ConvertToPartyAmountModelForTemplatesList.Request(plaintiffTaxRecordSummaries)).Result;
			var intervenorAmountsDue = _mediator.Send(new ConvertToPartyAmountModelForTemplatesList.Request(intervenorTaxRecordSummaries)).Result;
			t.IntervenorAmountsDue = intervenorAmountsDue;
			if (intervenorAmountsDue.Any())
			{
				t.AllIntervenorsHaveTaxesDue = intervenorAmountsDue.All(x => x.TaxAmount != null); // *** do not replace != with is check here
			}

			var coPlaintiffTaxRecordSummaries = _mediator.Send(new ConvertToCoPlaintiffTaxRecordSummaryModelForTemplatesList.Request(requestedTracts, selectedData.DocumentType)).Result;
			t.CoPlaintiffAmountsDue = _mediator.Send(new ConvertToPartyAmountModelForTemplatesList.Request(coPlaintiffTaxRecordSummaries)).Result;

			var courtCosts = _mediator.Send(new SumCaseFees.Request(selectedData.Case.CaseFees, SuitCaseFeeType.CourtCosts)).Result;
			var titleResearchExpense = _mediator.Send(new SumCaseFees.Request(selectedData.Case.CaseFees, SuitCaseFeeType.TitleResearchFee)).Result;

			var totalBalanceDueWithoutIntervenorAmounts = plaintiffTaxRecordSummaries.Sum(x => x.TotalAmountDue)?.RoundUpToNearestPenny()
			                                              + coPlaintiffTaxRecordSummaries.Sum(x => x.TotalAmountDue).RoundUpToNearestPenny()
			                                              + courtCosts
			                                              + titleResearchExpense;
			t.TotalBalanceDueWithoutIntervenorAmounts = totalBalanceDueWithoutIntervenorAmounts > 0 ? totalBalanceDueWithoutIntervenorAmounts.FormatAsDollarValue() : "$\t\t";

			var totalDue = intervenorTaxRecordSummaries.Sum(x => x.TotalAmountDue)?.RoundUpToNearestPenny()
			               + totalBalanceDueWithoutIntervenorAmounts;
			t.TotalBalanceDue = totalDue > 0 ? totalDue.FormatAsDollarValue() : "$\t\t";
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePartyAmountDue;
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