using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public class CaseAttorneyLookup
	{
		private readonly IMediator _mediator;
		private Dictionary<Attorney, AttorneyWithMetadata> _mvbaAttorneys;
		private Dictionary<NonMvbaAttorney, AttorneyWithMetadata> _nonMvbaAttorneys;

		[System.Diagnostics.DebuggerStepThrough]
		public CaseAttorneyLookup(
			IMediator mediator)
		{
			_mediator = mediator;
			_mvbaAttorneys = new Dictionary<Attorney, AttorneyWithMetadata>();
			_nonMvbaAttorneys = new Dictionary<NonMvbaAttorney, AttorneyWithMetadata>();
		}

		public void Populate(Attorney signingAttorney, Attorney secondaryAttorney, bool includeSignature, IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType, Case @case, DocumentType documentType)
		{
			if (@case is null)
			{
				return;
			}
			AddInfoForOurAttorneys(signingAttorney, secondaryAttorney, includeSignature, @case, documentType);
			AddInfoForTheirAttorneys(selectedDefendantAttorneyBarNumbers, documentSelectionType, @case, documentType);
		}

		private void AddInfoForOurAttorneys(Attorney signingAttorney, Attorney secondaryAttorney, bool includeSignature, Case @case, DocumentType documentType)
		{
			_mvbaAttorneys = new Dictionary<Attorney, AttorneyWithMetadata>();

			var activeClientParties = @case.Parties
				.Where(x => x.ClientType == ClientType.MvbaClient)
				.Where(x => !x.Inactive)
				.ToList();
			var convertedActiveClientParties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(activeClientParties)).Result;
			var convertedActiveClientPlaintiffs = convertedActiveClientParties.Where(x => x.IsPlaintiff).ToList();
			var convertedActiveClientIntervenors = convertedActiveClientParties.Where(x => x.IsIntervenor).ToList();
			if (@case.SuitType == SuitType.Suit && documentType != DocumentType.PleaOfIntervention)
			{
				convertedActiveClientIntervenors = convertedActiveClientIntervenors.Where(x => x.IsActualIntervenor).ToList();
			}

			// make sure attorneys exist even if there are no parties
			if (!(signingAttorney is null))
			{
				GetOrCreateAttorneyWithMetadata(signingAttorney, AttorneyDisplayOrder.MvbaAttorney, includeSignature, @case, documentType);
			}
			if (!(secondaryAttorney is null) && documentType.TemplateDataMappingSteps.Any(y => typeof(INeedSecondaryAttorney) == y))
			{
				GetOrCreateAttorneyWithMetadata(secondaryAttorney, AttorneyDisplayOrder.MvbaAttorney, includeSignature, @case, documentType);
			}

			// per Aeridy: only Suit and Tax Warrant cases use the representation category
			// First check the case type. If it's Intervention, only show MVBA Intervenors.
			// If it's suit or tax warrant, check the category.
			// Plaintiffs first, then Intervenors.
			if (@case.SuitType != SuitType.Intervention &&
			    documentType.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs)
			{
				foreach (var plaintiff in convertedActiveClientPlaintiffs)
				{
					AddAttorneyIfNotExists(plaintiff.Name, signingAttorney, RepresentationType.Plaintiff, AttorneyDisplayOrder.MvbaAttorney, plaintiff.DisplayOrder, includeSignature, @case, documentType);
				}
			}

			if (@case.SuitType == SuitType.Intervention ||
			    documentType.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors)
			{
				foreach (var intervenor in convertedActiveClientIntervenors)
				{
					AddAttorneyIfNotExists(intervenor.Name, signingAttorney, intervenor.IsActualIntervenor || intervenor.IsClient ? RepresentationType.ActualIntervenor : RepresentationType.PotentialIntervenor, AttorneyDisplayOrder.MvbaAttorney, intervenor.DisplayOrder, includeSignature, @case, documentType);
				}
			}

			foreach (var attorneyWithMetadata in _mvbaAttorneys.Values.OrderBy(x => x.DisplayOrderNumber))
			{
				var attorneyModelForTemplates = attorneyWithMetadata.Attorney;
				if (!documentType.ShowPartiesInSignatureBlock)
				{
					attorneyModelForTemplates.AttorneysForText = "";
					attorneyModelForTemplates.PartiesRepresentedAsSentence = "";
					attorneyModelForTemplates.PartiesRepresentedWithIntervenorsAsSentence = "";
					continue;
				}
				attorneyModelForTemplates.PartiesRepresentedAsSentence = attorneyModelForTemplates.PartiesRepresented.GetNamesOfPartiesRepresented(false, false);
				attorneyModelForTemplates.PartiesRepresentedWithIntervenorsAsSentence = attorneyModelForTemplates.PartiesRepresented.GetNamesOfPartiesRepresented(true, true);
				attorneyModelForTemplates.PartiesRepresentedWithIntervenorsExcludingPotentialIntervenorsAsSentence = attorneyModelForTemplates.PartiesRepresented.GetNamesOfPartiesRepresented(true, false);

				var attorneysForWithPartyTypes = "";
				var signaturePartyType = GetPlaintiffsAndOrIntervenorsTextForOurAttorneySignature(convertedActiveClientPlaintiffs, convertedActiveClientIntervenors, documentType, @case.SuitType);
				if (signaturePartyType.Length > 0)
				{
					var matchingAttorney = _mvbaAttorneys.First(kv => ReferenceEquals(kv.Value, attorneyWithMetadata)).Key;
					attorneysForWithPartyTypes = matchingAttorney.AttorneysForText + " " + signaturePartyType;
				}

				attorneyModelForTemplates.AttorneysForText = attorneysForWithPartyTypes;
			}
		}

		private static string GetPlaintiffsAndOrIntervenorsTextForOurAttorneySignature(ICollection<PartyModelForTemplates> convertedActiveClientPlaintiffs, ICollection<PartyModelForTemplates> convertedActiveClientIntervenors, DocumentType documentType, SuitType suitType)
		{
			// per Aeridy: only Suit and Tax Warrant cases use the representation category
			// First check the case type. If it's Intervention, only show MVBA Intervenors.
			// If it's suit or tax warrant, check the category.
			// Plaintiffs first, then Intervenors.
			var signaturePartyType = "";
			if (suitType != SuitType.Intervention &&
			    documentType.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs)
			{
				if (convertedActiveClientPlaintiffs.Any())
				{
					if (suitType == SuitType.TaxWarrant)
					{
						signaturePartyType = convertedActiveClientPlaintiffs.Count > 1 ? "Applicants" : "Applicant";
					}
					else
					{
						signaturePartyType = convertedActiveClientPlaintiffs.Count > 1 ? "Plaintiffs" : "Plaintiff";
					}
				}
			}

			if (suitType == SuitType.Intervention || documentType.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors)
			{
				if (convertedActiveClientIntervenors.Any())
				{
					if (signaturePartyType.Length > 0)
					{
						signaturePartyType += " and ";
					}

					signaturePartyType += convertedActiveClientIntervenors.Count > 1 ? "Intervenors" : "Intervenor";
				}
			}

			return signaturePartyType;
		}

		private void AddInfoForTheirAttorneys(IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType, Case @case, DocumentType documentType)
		{
			var theirActiveParties = @case.Parties
				.Where(x => !(x.ExternalAttorney is null))
				.Where(x => !x.Inactive)
				.ToList();

			PopulateTheirAttorneys(selectedDefendantAttorneyBarNumbers, documentSelectionType, @case, documentType, theirActiveParties);

			foreach (var attorneyWithMetadata in _nonMvbaAttorneys.Values.OrderBy(x => x.DisplayOrderNumber))
			{
				var attorneyModelForTemplates = attorneyWithMetadata.Attorney;
				attorneyModelForTemplates.PartiesRepresentedAsSentence = attorneyModelForTemplates.PartiesRepresented.GetNamesOfPartiesRepresented(false, false);
				attorneyModelForTemplates.PartiesRepresentedWithIntervenorsAsSentence = attorneyModelForTemplates.PartiesRepresented.GetNamesOfPartiesRepresented(true, true);
				attorneyModelForTemplates.PartiesRepresentedWithIntervenorsExcludingPotentialIntervenorsAsSentence = attorneyModelForTemplates.PartiesRepresented.GetNamesOfPartiesRepresented(true, false);
				var matchingAttorney = _nonMvbaAttorneys.First(kv => ReferenceEquals(kv.Value, attorneyWithMetadata)).Key;
				var attorneysForWithPartyTypes = attorneyModelForTemplates.PartiesRepresented.GetPartyTypesRepresented(matchingAttorney);
				attorneyModelForTemplates.AttorneysForText = attorneysForWithPartyTypes;
			}
		}

		private void PopulateTheirAttorneys(IReadOnlyCollection<string> selectedDefendantAttorneyBarNumbers, string documentSelectionType, Case @case, DocumentType documentType, List<Party> theirActiveParties)
		{
			_nonMvbaAttorneys = new Dictionary<NonMvbaAttorney, AttorneyWithMetadata>();

			var activeDefendants = @case.ActiveDefendants.ToList();

			if (documentType.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludePartyAttorneys)
			{
				if (@case.SuitType == SuitType.Suit && documentType != DocumentType.PleaOfIntervention)
				{
					theirActiveParties = theirActiveParties
						.Where(x => x.PartyType != SuitCaseEntityType.Intervenor ||
                                         x.PartyType == SuitCaseEntityType.Intervenor && x.InterventionWasFiled)
						.ToList();
				}

				foreach (var party in theirActiveParties)
				{
					var attorney = party.ExternalAttorney;

					var representationType = RepresentationType.GetFor(party.PartyType.Key);
					if (party.PartyType == SuitCaseEntityType.Intervenor)
					{
						representationType = party.InterventionWasFiled ? RepresentationType.ActualIntervenor : RepresentationType.PotentialIntervenor;
					}
					AddAttorneyIfNotExists(party.Name, attorney, representationType, AttorneyDisplayOrder.NonMvbaPartyAttorney, party.DisplayOrderNumber, @case, documentType);
				}
			}

			if (documentType.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAttorneys)
			{ 
				foreach (var defendant in activeDefendants)
				{
					var mostRecentAnswer = defendant.Answers
						.OrderByDescending(x => x.AnswerDate).FirstOrDefault();
					if (mostRecentAnswer is null)
					{
						continue;
					}

					if (mostRecentAnswer.Attorney?.IsValid() != true ||
					    mostRecentAnswer.AnswerType == AnswerType.AdLitem ||
					    mostRecentAnswer.AnswerType == AnswerType.Disclaimer)
					{
						continue;
					}

					if (!selectedDefendantAttorneyBarNumbers.Contains(mostRecentAnswer.Attorney.BarNumber) &&
					    documentSelectionType == DocumentSelectionType.Case.Key)
					{
						continue;
					}

					var defendantName = GetDefendantName(documentType, defendant);
					AddAttorneyIfNotExists(defendantName, mostRecentAnswer.Attorney, RepresentationType.Defendant, AttorneyDisplayOrder.DefendantAttorney, defendant.DisplayOrderNumber, @case, documentType);
				}
			}

			if (documentType.SignatureRepresentationCategoryForNonMvbaAttorneys.IncludeDefendantAdLitemAttorneys)
			{
				AddTheirAdLitemAttorney(@case, documentType, activeDefendants);
			}
		}

		private void AddTheirAdLitemAttorney(Case @case, DocumentType documentType, ICollection<Defendant> activeDefendants)
		{
			var adLitemAnswer = @case.Answers
				.Where(x => x.AnswerType == AnswerType.AdLitem)
				.Where(x => x.Defendants.Any(defendant => activeDefendants.Contains(defendant) && (defendant.ServiceType == ServiceType.CitationByPosting || defendant.ServiceType == ServiceType.CitationByPublication)))
				.OrderByDescending(x => x.AnswerDate)
				.FirstOrDefault();
			var adLitemAttorney = adLitemAnswer?.Attorney;
			if (!(adLitemAttorney is null))
			{
				if (adLitemAttorney.IsValid())
				{
					var defendantsServedByCitation = @case.Answers
						.Where(x => ReferenceEquals(x.Attorney, adLitemAttorney))
						.SelectMany(x => x.Defendants)
						.Distinct()
						.Where(x => x.ServiceType == ServiceType.CitationByPosting || x.ServiceType == ServiceType.CitationByPublication)
						.ToArray();
					AddAttorneyIfNotExists("", adLitemAttorney, RepresentationType.AdLitem, AttorneyDisplayOrder.AdLitemAttorney, 0, @case, documentType, defendantsServedByCitation);
				}
			}
		}

		public List<AttorneyModelForTemplates> GetAllAttorneysInOrder()
		{
			var attorneyModelForTemplatesList = _mvbaAttorneys.Values
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.Attorney)
				.Concat(_nonMvbaAttorneys.Values.OrderBy(x => x.DisplayOrderNumber).Select(x => x.Attorney))
				.ToList();
			return attorneyModelForTemplatesList;
		}

		public static string GetDefendantName(DocumentType documentType, Defendant defendant)
		{
			var defendantName = defendant.Name;
			if (documentType.Category == DocumentCategory.Judgments)
			{
				defendantName = defendant.GetNameWithAlias(defendant.DefendantType == SuitDefendantType.FederalGovernment);
			}

			return defendantName;
		}

		private void AddAttorneyIfNotExists(string name, Attorney attorney, RepresentationType representationType, AttorneyDisplayOrder attorneyDisplayOrder, int partyDisplayOrderNumber, bool includeSignature, Case @case, DocumentType documentType)
		{
			if (attorney is null)
			{
				return;
			}

			var attorneyWithMetadata = GetOrCreateAttorneyWithMetadata(attorney, attorneyDisplayOrder, includeSignature, @case, documentType);
			attorneyWithMetadata.Attorney.PartiesRepresented.Add(representationType, name, partyDisplayOrderNumber);
		}

		private AttorneyWithMetadata GetOrCreateAttorneyWithMetadata(Attorney attorney, AttorneyDisplayOrder attorneyDisplayOrder, bool includeSignature, Case @case, DocumentType documentType)
		{
			if (!_mvbaAttorneys.TryGetValue(attorney, out var attorneyWithMetadata))
			{
				attorneyWithMetadata = new AttorneyWithMetadata
				{
					Attorney = _mediator.Send(new ConvertToAttorneyModelForTemplates.Request(attorney, @case, documentType, includeSignature)).Result,
					DisplayOrderNumber = attorneyDisplayOrder
				};
				_mvbaAttorneys.Add(attorney, attorneyWithMetadata);
			}

			return attorneyWithMetadata;
		}

		private void AddAttorneyIfNotExists(string name, NonMvbaAttorney attorney, RepresentationType representationType, AttorneyDisplayOrder attorneyDisplayOrder, int partyDisplayOrderNumber, Case @case, DocumentType documentType, Defendant[] defendantsServedByCitation = null)
		{
			if (attorney is null || !attorney.IsValid())
			{
				return;
			}

			if (!_nonMvbaAttorneys.TryGetValue(attorney, out var attorneyWithMetadata))
			{
				attorneyWithMetadata = new AttorneyWithMetadata
				                       {
					                       Attorney = _mediator.Send(new ConvertToAttorneyModelForTemplates.Request(attorney, @case, representationType, documentType, defendantsServedByCitation, name)).Result,
					                       DisplayOrderNumber = attorneyDisplayOrder
										};
				_nonMvbaAttorneys.Add(attorney, attorneyWithMetadata);
			}
			attorneyWithMetadata.Attorney.PartiesRepresented.Add(representationType, name, partyDisplayOrderNumber, defendantsServedByCitation);
		}

		private class AttorneyWithMetadata
		{
			public AttorneyModelForTemplates Attorney { get; set; }
			public AttorneyDisplayOrder DisplayOrderNumber { get; set; }
		}

        [CanBeNull]
        public AttorneyModelForTemplates Get(NonMvbaAttorney nonMvbaAttorney)
		{
			if (nonMvbaAttorney is null)
			{
				return null;
			}
			_nonMvbaAttorneys.TryGetValue(nonMvbaAttorney, out var converted);
			return converted?.Attorney;
		}

        [CanBeNull]
        public AttorneyModelForTemplates Get(Attorney attorney)
		{
			if (attorney is null)
			{
				return null;
			}

			_mvbaAttorneys.TryGetValue(attorney, out var converted);
			return converted?.Attorney;
		}
	}
}