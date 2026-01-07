using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Defendant = SuitSystem.Core.Domain.Defendant;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToRequestForDisclosureModelForTemplatesList : RequestHandler<ConvertToRequestForDisclosureModelForTemplatesList.Request, IList<RequestForDisclosureModelForTemplates>>
	{
		private readonly IMapMvbaParties _mapMvbaParties;
		private readonly IMapCoPlaintiffs _mapCoPlaintiffs;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToRequestForDisclosureModelForTemplatesList(
			IMapCoPlaintiffs mapCoPlaintiffs,
			IMediator mediator,
			IMapMvbaParties mapMvbaParties)
		{
			_mapCoPlaintiffs = mapCoPlaintiffs;
			_mediator = mediator;
			_mapMvbaParties = mapMvbaParties;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<RequestForDisclosureModelForTemplates>>
		{
			public IEnumerable<CaseAttorney> Attorneys { get; }
			public IEnumerable<Defendant> Defendants { get; }
			public Month TaxCalculationMonth { get; }
			public int TaxCalculationYear { get; }
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }
			public SelectedData SelectedData { get; }
			public Attorney SelectedSigningAttorney { get; }
			public Attorney SelectedSecondaryAttorney { get; }
			public bool CheckedIncludeSignature { get; }
			public IReadOnlyCollection<string> SelectedDefendantAttorneyBarNumbers { get; }
			public string DocumentSelectionType { get; }

			public Request([NotNull] IEnumerable<CaseAttorney> attorneys, [NotNull] IEnumerable<Defendant> defendants, [NotNull] Month taxCalculationMonth, int taxCalculationYear, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData, Attorney selectedSigningAttorney, Attorney selectedSecondaryAttorney, bool checkedIncludeSignature, IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType)
			{
				Attorneys = attorneys;
				Defendants = defendants;
				TaxCalculationMonth = taxCalculationMonth;
				TaxCalculationYear = taxCalculationYear;
				DocumentType = documentType;
				SelectedTracts = selectedTracts;
				SelectedData = selectedData;
				SelectedSigningAttorney = selectedSigningAttorney;
				SelectedSecondaryAttorney = selectedSecondaryAttorney;
				CheckedIncludeSignature = checkedIncludeSignature;
				SelectedDefendantAttorneyBarNumbers = selectedDefendantAttorneyBarNumbers;
				DocumentSelectionType = documentSelectionType;
			}
		}

		private IList<RequestForDisclosureModelForTemplates> Convert(IEnumerable<CaseAttorney> attorneys, IEnumerable<Defendant> defendants, Month taxCalculationMonth, int taxCalculationYear, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData, Attorney signingAttorney, Attorney secondaryAttorney, bool includeSignature, IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType)
		{
			var attorneyResponses = attorneys.Select(x => GetAttorney(x, taxCalculationMonth, taxCalculationYear, documentType, selectedTracts, selectedData, signingAttorney, secondaryAttorney, includeSignature, selectedDefendantAttorneyBarNumbers, documentSelectionType)).ToList();
			var defendantResponses = defendants.Select(x=>GetDefendant(x, taxCalculationMonth, taxCalculationYear, documentType, selectedTracts, selectedData, signingAttorney, secondaryAttorney, includeSignature, selectedDefendantAttorneyBarNumbers, documentSelectionType)).ToList();

			var result = attorneyResponses.Concat(defendantResponses).ToList();
			if (result.Any())
			{
				result.Last().AddPageBreak = false;
			}

			return result;
		}

		private static List<JurisdictionModelForTemplates> GetJurisdictions(Case @case)
		{
			var jurisdictions = @case.Parties
                .Where(x => !(x.ClientSubjurisdiction is null))
                .Select(x => x.ClientSubjurisdiction.Jurisdiction)
                .Distinct()
                .OrderBy(x => x.JurisdictionCode)
                .ToList();

			return jurisdictions
				.Select(GetJurisdictionModelForTemplates)
				.ToList();
		}

        private static JurisdictionModelForTemplates GetJurisdictionModelForTemplates(Jurisdiction x)
        {
            return new JurisdictionModelForTemplates
            {
                CollectionOfficerName = x.TaxCollectorName,
                CollectionOfficerTitle = x.TaxCollectorTitle,
                Name = x.ContractLongName,
                MailingAddress = x.MailingAddress is null ? "" : x.MailingAddress.FormatUsingCommaSeparator(),
                Phone = x.Phone is null ? "" : x.Phone.ToString()
            };
        }

        private static string GetPartiesAsEnglishSentence(Case @case, IReadOnlyCollection<Defendant> defendantPropertyOwners, IReadOnlyCollection<Defendant> defendantLienHolders)
		{
			var listOfParties = new List<string>
			{
				@case.Parties.Where(x => x.PartyType == SuitCaseEntityType.Plaintiff).ChooseSingularOrPlural("plaintiff", "plaintiffs")
			};
			var intervenors = @case.Parties.Where(x => x.PartyType == SuitCaseEntityType.Intervenor).ToList();

			if (intervenors.Any())
			{
				listOfParties.Add(intervenors.ChooseSingularOrPlural("intervenor", "intervenors"));
			}

			if (defendantPropertyOwners.Any())
			{
				listOfParties.Add(defendantPropertyOwners.ChooseSingularOrPlural("defendant property owner", "defendant property owners"));
			}

			if (defendantLienHolders.Any())
			{
				listOfParties.Add(defendantLienHolders.ChooseSingularOrPlural("defendant lienholder", "defendant lienholders"));
			}

			return listOfParties.CombineAsEnglishSentence();
		}
		private static string GetPartiesExcludingPotentialIntervenorsAsEnglishSentence(Case @case, IReadOnlyCollection<Defendant> defendantPropertyOwners, IReadOnlyCollection<Defendant> defendantLienHolders)
		{
			var listOfParties = new List<string>
			{
				@case.Parties.Where(x => x.PartyType == SuitCaseEntityType.Plaintiff).ChooseSingularOrPlural("plaintiff", "plaintiffs")
			};
			var intervenors = @case.Parties
				.Where(x => x.PartyType == SuitCaseEntityType.Intervenor)
				.Where(x=>x.InterventionWasFiled)
				.ToList();

			if (intervenors.Any())
			{
				listOfParties.Add(intervenors.ChooseSingularOrPlural("intervenor", "intervenors"));
			}

			if (defendantPropertyOwners.Any())
			{
				listOfParties.Add(defendantPropertyOwners.ChooseSingularOrPlural("defendant property owner", "defendant property owners"));
			}

			if (defendantLienHolders.Any())
			{
				listOfParties.Add(defendantLienHolders.ChooseSingularOrPlural("defendant lienholder", "defendant lienholders"));
			}

			return listOfParties.CombineAsEnglishSentence();
		}

		private RequestForDisclosureModelForTemplates GetAttorney(CaseAttorney caseAttorney, Month taxCalculationMonth, int taxCalculationYear, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData, Attorney signingAttorney, Attorney secondaryAttorney, bool includeSignature, IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType)
		{
			var @case = caseAttorney.Case;
			var response = new RequestForDisclosureModelForTemplates
			{
				DefendantsRepresented = caseAttorney.Defendants.Select(x => x.GetDescriptionWithoutCapacity().ToString()).ToList().CombineAsEnglishSentence(),
				AttorneyName = caseAttorney.Attorney.Name,
				AttorneyAddress = caseAttorney.Attorney.Address.FormatUsingCommaSeparator(),
				Defendants = _mediator.Send(new ConvertToDefendantModelForTemplatesList.Request(caseAttorney.Defendants, @case, selectedData, null, TaxRecordSource.TractTaxRecordsSourceOnly, documentType, selectedTracts)).Result,
				HasAttorney = true,
				Tracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(caseAttorney.Defendants.SelectMany(x => x.GetLinkedTracts()).Distinct().ToList(), TaxRecordSource.TractTaxRecordsSourceOnly, null, documentType)).Result
			};

			AddCommonFieldsFromCase(@case, response, taxCalculationMonth, taxCalculationYear, documentType, signingAttorney, secondaryAttorney, includeSignature, selectedDefendantAttorneyBarNumbers, documentSelectionType);
			return response;
		}

		private static string GetCurrentTaxCalculationMonthYear(Month taxCalculationMonth, int taxCalculationYear)
		{
			return $"{taxCalculationMonth.MonthName}, {taxCalculationYear}";
		}

		private RequestForDisclosureModelForTemplates GetDefendant(Defendant defendant, Month taxCalculationMonth, int taxCalculationYear, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData, Attorney signingAttorney, Attorney secondaryAttorney, bool includeSignature, IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType)
		{
			var @case = defendant.Case;
			var xpertdocDefendant = _mediator.Send(new ConvertToDefendantModelForTemplates.Request(defendant, @case, selectedData, null, TaxRecordSource.TractTaxRecordsSourceOnly, documentType, selectedTracts)).Result;
			var response = new RequestForDisclosureModelForTemplates
			{
				DefendantsRepresented = defendant.GetDescriptionWithoutCapacity().ToString(),
				DefendantAddress = defendant.GetMailingAddress()?.FormatUsingCommaSeparator(),
				Defendants = new List<DefendantModelForTemplates>
				{
					xpertdocDefendant
				},
				HasAttorney = false,
				Tracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(defendant.GetLinkedTracts().ToList(), TaxRecordSource.TractTaxRecordsSourceOnly, null, documentType)).Result
			};

			AddCommonFieldsFromCase(@case, response, taxCalculationMonth, taxCalculationYear, documentType, signingAttorney, secondaryAttorney, includeSignature, selectedDefendantAttorneyBarNumbers, documentSelectionType);

			return response;
		}

		private void AddCommonFieldsFromCase(Case @case, RequestForDisclosureModelForTemplates response, Month taxCalculationMonth, int taxCalculationYear, DocumentType documentType, Attorney signingAttorney, Attorney secondaryAttorney, bool includeSignature, IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType)
		{
			var defendantLienHolders = @case.Defendants.Where(x => !x.Inactive).Where(x => x.IsLienHolder() || x.IsGovernmentLienHolder()).ToList();
			var defendantPropertyOwners = @case.Defendants.Where(x => x.Capacity == Capacity.PersonalLiability || x.Capacity == Capacity.NoPersonalLiability).ToList();
			var titleResearchFee = @case.CaseFees.FirstOrDefault(x => x.Type == SuitCaseFeeType.TitleResearchFee);
			var jurisdictions = GetJurisdictions(@case);

			response.Plaintiffs = @case.Plaintiffs.OrderBy(x => x.DisplayOrderNumber).Select(x => _mediator.Send(new ConvertToPartyModelForTemplates.Request(x)).Result).ToList();
			response.HasNonMvbaClients = @case.Parties.Any(x => x.ClientType == ClientType.NonMvbaClient);
			response.TitleStylingTemplateData = _mediator.Send(new ConvertToTitleStylingTemplateData.Request(@case)).Result;
			response.ActiveTracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(@case.ActiveTracts.ToList(), TaxRecordSource.TractTaxRecordsSourceOnly, null, documentType)).Result;
			response.PartyListAsEnglishSentence = GetPartiesAsEnglishSentence(@case, defendantPropertyOwners, defendantLienHolders);
			response.PartyListExcludingPotentialIntervenorsAsEnglishSentence = GetPartiesExcludingPotentialIntervenorsAsEnglishSentence(@case, defendantPropertyOwners, defendantLienHolders);

			response.DefendantLienHolders = defendantLienHolders.Select(x => x.GetDescriptionWithoutCapacity().ToString()).ToList();
			response.HasDefendantLienHolders = defendantLienHolders.Any();
			response.DefendantPropertyOwners = defendantPropertyOwners.Select(x => x.GetDescriptionWithoutCapacity().ToString()).ToList();
			response.HasDefendantPropertyOwners = defendantPropertyOwners.Any();

			response.TitleResearchFee = titleResearchFee?.Amount.FormatAsDollarValue();
			response.Jurisdictions = jurisdictions;
			response.HasJurisdictions = jurisdictions.Any();
			response.HasTitleResearchFee = !(titleResearchFee is null) && titleResearchFee.Amount > 0 && !titleResearchFee.Paid;

			_mediator.Send(new SetTemplateDataPartyLists.Request(response, @case)).Wait();
			_mediator.Send(new SetTemplateDataIntervenors.Request(response, @case)).Wait();
			_mapMvbaParties.Map(response, @case);
			_mapCoPlaintiffs.Map(response, @case, documentType);

			response.CurrentTotalDue = response.Tracts.Sum(x => x.TotalDue).FormatAsDollarValue();
			response.CurrentTaxCalculationMonthYear = GetCurrentTaxCalculationMonthYear(taxCalculationMonth, taxCalculationYear);
			response.NextTotalDue = response.Tracts.Sum(x => x.TotalDueNext).FormatAsDollarValue();
			response.NextTaxCalculationMonthYear = GetNextTaxCalculationMonthYear(taxCalculationMonth, taxCalculationYear);

			var caseAttorneyLookup = new CaseAttorneyLookup(_mediator);
			caseAttorneyLookup.Populate(signingAttorney, secondaryAttorney, includeSignature, selectedDefendantAttorneyBarNumbers, documentSelectionType, @case, documentType);

			response.SigningAttorney = caseAttorneyLookup.Get(signingAttorney);
		}
		private string GetNextTaxCalculationMonthYear(Month taxCalculationMonth, int taxCalculationYear)
		{
			var nextMonth = taxCalculationMonth.MonthNumber + 1;
			if (nextMonth == 13)
			{
				nextMonth = 1;
				taxCalculationYear = taxCalculationYear + 1;
			}
			return $"{_mediator.Send(new GetMonth.Request(nextMonth)).Result.MonthName}, {taxCalculationYear}";
		}

		protected override IList<RequestForDisclosureModelForTemplates> Handle(Request request)
		{
			return Convert(request.Attorneys, request.Defendants, request.TaxCalculationMonth, request.TaxCalculationYear, request.DocumentType, request.SelectedTracts, request.SelectedData, request.SelectedSigningAttorney, request.SelectedSecondaryAttorney, request.CheckedIncludeSignature, request.SelectedDefendantAttorneyBarNumbers, request.DocumentSelectionType);
		}
	}
}