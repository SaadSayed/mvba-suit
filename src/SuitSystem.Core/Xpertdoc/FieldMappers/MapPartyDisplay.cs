using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapPartyDisplay : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPartyDisplay(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHavePartyDisplay t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet();
			var mvbaPartyTaxRecordSummaries = _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(
				requestedTracts.ToList(),
				selectedData.DocumentType.TaxRecordSource,
				templateData.TaxYearToBeExcluded)).Result;
			var partyAmounts = _mediator.Send(new ConvertToPartyAmountModelForTemplatesList.Request(mvbaPartyTaxRecordSummaries)).Result;

			t.MvbaPartyAmountsDue = partyAmounts;

			var parties = selectedData.Case.Parties;
			var plaintiffs = parties.Where(x => x.PartyType == SuitCaseEntityType.Plaintiff && x.ClientType == ClientType.MvbaClient).ToList();
			var intervenors = parties.Where(x => x.PartyType == SuitCaseEntityType.Intervenor && x.ClientType == ClientType.MvbaClient).ToList();
			var plaintiffString = plaintiffs.Count > 1 ? "PLAINTIFFS" : "PLAINTIFF";
			var intervenorString = intervenors.Count > 1 ? "INTERVENORS" : "INTERVENOR";
			if (plaintiffs.Any() && intervenors.Any())
			{
				t.PartyTypeDisplayPlural = $"{plaintiffString} and {intervenorString}";
				t.PartyTypeDisplaySingular = "PLAINTIFF and INTERVENOR";
				t.PartyTypeDisplayHeader = "PLAINTIFF/INTERVENOR";
			}
			else if (plaintiffs.Any())
			{
				t.PartyTypeDisplayPlural = plaintiffString;
				t.PartyTypeDisplaySingular = "PLAINTIFF";
				t.PartyTypeDisplayHeader = "PLAINTIFF";
			}
			else if (intervenors.Any())
			{
				t.PartyTypeDisplayPlural = intervenorString;
				t.PartyTypeDisplaySingular = "INTERVENOR";
				t.PartyTypeDisplayHeader = "INTERVENOR";
			}

			var actualIntervenors = intervenors.Where(x => x.InterventionWasFiled).ToList();
			intervenorString = actualIntervenors.Count > 1 ? "INTERVENORS" : "INTERVENOR";
			if (plaintiffs.Any() && actualIntervenors.Any())
			{
				t.PartyTypeWithActualIntervenorsDisplayPlural = $"{plaintiffString} and {intervenorString}";
				t.PartyTypeWithActualIntervenorsDisplaySingular = "PLAINTIFF and INTERVENOR";
				t.PartyTypeWithActualIntervenorsDisplayHeader = "PLAINTIFF/INTERVENOR";
			}
			else if (plaintiffs.Any())
			{
				t.PartyTypeWithActualIntervenorsDisplayPlural = plaintiffString;
				t.PartyTypeWithActualIntervenorsDisplaySingular = "PLAINTIFF";
				t.PartyTypeWithActualIntervenorsDisplayHeader = "PLAINTIFF";
			}
			else if (actualIntervenors.Any())
			{
				t.PartyTypeWithActualIntervenorsDisplayPlural = intervenorString;
				t.PartyTypeWithActualIntervenorsDisplaySingular = "INTERVENOR";
				t.PartyTypeWithActualIntervenorsDisplayHeader = "INTERVENOR";
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePartyDisplay;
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

	public interface IHavePartyDisplay
	{
		string PartyTypeDisplayPlural { get; set; }
		string PartyTypeWithActualIntervenorsDisplayPlural { get; set; }
		string PartyTypeDisplaySingular { get; set; }
		string PartyTypeWithActualIntervenorsDisplaySingular { get; set; }
		string PartyTypeDisplayHeader { get; set; }
		string PartyTypeWithActualIntervenorsDisplayHeader { get; set; }
		IList<PartyAmountModelForTemplates> MvbaPartyAmountsDue { get; set; }
	}
}