using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
    public class Case : DomainEntity<Case>, ICanBeDismissed
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
    {
#pragma warning disable 0649
        [UsedImplicitly]
        [CanBeNull]
        private IList<CaseFee> _caseFees;
        [UsedImplicitly]
        [CanBeNull]
        private IList<EFileTexasCaseFilingEnvelope> _eFileTexasCaseFilingEnvelopes;
        [UsedImplicitly]
        [CanBeNull]
        private IList<CaseEvent> _caseHistory;
        [UsedImplicitly]
        [CanBeNull]
        private IList<Defendant> _defendants;
        [UsedImplicitly]
        [CanBeNull]
        private IList<Party> _parties;
        [UsedImplicitly]
        [CanBeNull]
        private IList<Tract> _tracts;
        [CanBeNull]
        private IList<BankruptcyCase> _bankruptcies;
        [CanBeNull]
        private IPersistentList<BankruptcyCase> _wrappedBankruptcies;

        [CanBeNull]
        private IList<Answer> _answers;
#pragma warning restore 0649

        [CanBeNull]
        private IPersistentList<CaseFee> _wrappedCaseFees;
        [CanBeNull]
        private IPersistentList<EFileTexasCaseFilingEnvelope> _wrappedEFileTexasCaseFilingEnvelopes;
        [CanBeNull]
        private IPersistentList<CaseEvent> _wrappedCaseHistory;
        [CanBeNull]
        private IPersistentList<Defendant> _wrappedDefendants;
        [CanBeNull]
        private IPersistentList<Party> _wrappedParties;
        [CanBeNull]
        private IPersistentList<Tract> _wrappedTracts;
        [CanBeNull]
        private IPersistentList<Answer> _wrappedAnswers;
        [NotNull]
        private IList<SaleCase> _saleCases = new List<SaleCase>();
        [NotNull]
        private IList<SettingCase> _settingCases = new List<SettingCase>();
        [CanBeNull]
        private JudgmentType _judgmentType;
	    
		[NotNull]
		public virtual IList<BankruptcyCase> Bankruptcies => (_wrappedBankruptcies ?? (_wrappedBankruptcies = _bankruptcies.SetupManyToManyBeforeAndAfterActions()))
		    .SetInternalList(_bankruptcies = _bankruptcies ?? new List<BankruptcyCase>());

		[NotNull]
		public virtual IList<Answer> Answers => (_wrappedAnswers ?? (_wrappedAnswers = SetupBeforeAndAfterActions(_answers)))
	        .SetInternalList(_answers = _answers ?? new List<Answer>());

	    [NotNull]
	    public virtual IEnumerable<Defendant> ActiveDefendants
        {
            get
            {
                var defendants = Defendants.Where(x => !x.Inactive).Memoize();
                return defendants;
            }
        }

        [NotNull]
        public virtual IEnumerable<Tract> ActiveTracts
        {
            get
            {
                var tracts = Tracts.Where(x => !x.Inactive).Memoize();
                return tracts;
            }
        }

        public virtual int PetitionAmendNumber { get; set; }
        public virtual int InterventionAmendNumber { get; set; }

        public virtual bool ArePlaintiffsLocked => FileDate.HasValue && !string.IsNullOrEmpty(CauseNumber);

	    [NotNull]
	    public virtual IList<CaseFee> CaseFees
        { 
            get
            {
                return (_wrappedCaseFees ?? (_wrappedCaseFees = SetupBeforeAndAfterActions(_caseFees)))
                    .SetInternalList(_caseFees = _caseFees ?? new List<CaseFee>())
                    .Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
            }
        }

        [NotNull]
        public virtual IList<CaseEvent> CaseHistory => (_wrappedCaseHistory ?? (_wrappedCaseHistory = SetupBeforeAndAfterActions(_caseHistory)))
	        .SetInternalList(_caseHistory = _caseHistory ?? new List<CaseEvent>());

	    [NotNull]
        public virtual IList<EFileTexasCaseFilingEnvelope> EFileTexasCaseFilingEnvelopes => (_wrappedEFileTexasCaseFilingEnvelopes ?? (_wrappedEFileTexasCaseFilingEnvelopes = SetupBeforeAndAfterActions(_eFileTexasCaseFilingEnvelopes)))
		    .SetInternalList(_eFileTexasCaseFilingEnvelopes = _eFileTexasCaseFilingEnvelopes ?? new List<EFileTexasCaseFilingEnvelope>());


        [TrimmedValueMaxLength(CaseMap.CauseListControlNumberMaxLength)]
        [CanBeNull]
        public virtual string CauseListControlNumber { get; set; }

	    [TrimmedValueMaxLength(CaseMap.CauseNumberMaxLength)]
        [CanBeNull]
        public virtual string CauseNumber { get; set; }

        [TrimmedValueMaxLength(CaseMap.ControlNumberMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ControlNumber { get; set; } = null; // not null in the db
        public virtual DateTime DateCreated { get; set; }
		[TrimmedValueMaxLength(CaseMap.DefendantStylingMaxLength)]
        [CanBeNull]
        public virtual string DefendantStyling { get; set; }

        public virtual bool IsInitialFiling => !FileDate.HasValue || string.IsNullOrEmpty(CauseNumber);
        public virtual bool IsSubsequentFiling => !IsInitialFiling;
        public virtual bool IsIndexedCase => !(CaseTrackingId is null);

        [NotNull]
	    public virtual string CauseNumberWithFallBackControlNumber => CauseNumber ?? ControlNumber;
	    public virtual DateTime DateFiledWithFallBackDateCreated => FileDate ?? DateCreated;

	    [NotNull]
	    public virtual IList<Defendant> Defendants
        {
            get
            {
                return (_wrappedDefendants ?? (_wrappedDefendants = SetupBeforeAndAfterActions(_defendants)))
                    .SetInternalList(_defendants = _defendants ?? new List<Defendant>())
                    .Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
            }
        }

        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Defendant> InactiveDefendants
        {
            get { return new ReadOnlyList<Defendant>(Defendants.Where(x => x.Inactive).ToList()); }
        }

        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Tract> InactiveTracts
        {
            get { return new ReadOnlyList<Tract>(Tracts.Where(x => x.Inactive).ToList()); }
        }

        public virtual DateTime? FileDate { get; set; }

        [CanBeNull]
        public virtual County FilingCounty { get; set; }

        [CanBeNull]
        public virtual StateCourt FilingCourt { get; set; }
        [CanBeNull]
        public virtual CourtType FilingCourtType { get; set; }

        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Party> Intervenors
        {
            get { return new ReadOnlyList<Party>(Parties.Where(x => x.PartyType == SuitCaseEntityType.Intervenor).OrderBy(x => x.DisplayOrderNumber).ToList()); }
        }

        [CanBeNull]
        public virtual DateTime? JudgmentDate { get; set; }

        [CanBeNull]
        public virtual DateTime? LatestPetitionAmendFileDate { get; set; }
        [CanBeNull]
        public virtual DateTime? LatestInterventionAmendFileDate { get; set; }

        [CanBeNull]
        public virtual LegalAssistant LegalAssistant { get; set; }

        [NotNull]
        public virtual string GetCaseNumber()
        {
            return string.IsNullOrEmpty(CauseNumber) ? ControlNumber : CauseNumber;
        }

        [NotNull]
        public virtual IList<Party> Parties => (_wrappedParties ?? (_wrappedParties = SetupBeforeAndAfterActions(_parties)))
	        .SetInternalList(_parties = _parties ?? new List<Party>());


        [TrimmedValueMaxLength(CaseMap.CaseTrackingIdMaxLength)]
        [CanBeNull]
        public virtual string CaseTrackingId { get; set; }
	    [TrimmedValueMaxLength(CaseMap.PlaintiffStylingMaxLength)]
        [CanBeNull]
        public virtual string PlaintiffStyling { get; set; }

        [NotNull]
        public virtual string GetCaseDetails()
        {
            return $"{GetCaseNumber()}: {Styling}";
        }

        [NotNull]
        public virtual string Styling => $"{PlaintiffStyling} vs. {DefendantStyling}";

	    [NotNull]
	    public virtual MvbaCore.Collections.IReadOnlyList<Party> Plaintiffs
        {
            get { return new ReadOnlyList<Party>(Parties.Where(x => x.PartyType == SuitCaseEntityType.Plaintiff).OrderBy(x => x.DisplayOrderNumber).ToList()); }
        }

        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Party> CoPlaintiffs
        {
            get { return new ReadOnlyList<Party>(Parties.Where(x => x.PartyType == SuitCaseEntityType.CoPlaintiff).OrderBy(x => x.DisplayOrderNumber).ToList()); }
        }

        [CanBeNull]
        public virtual Attorney SecondaryAttorney => GetSecondaryAttorney(); // not stored

        [CanBeNull]
        public virtual Attorney SigningAttorney => TryGetSigningAttorney(); // not stored

	    [NotNull]
        public virtual string SecondaryAttorneyDisplay
	    {
		    get
		    {
			    return GetAttorneys(x => x.SecondaryAttorney);
			}
	    }

        [NotNull]
	    public virtual string SigningAttorneyDisplay
	    {
		    get { return GetAttorneys(x => x.SigningAttorney); }
	    }

        [NotNull]
	    private string GetAttorneys([NotNull] Func<Jurisdiction, Attorney> condition)
	    {
		    var mvbaParties = Parties.Where(x => x.ClientType == ClientType.MvbaClient && !(x.ClientSubjurisdiction is null)).ToList();
		    var attorneys = new List<Attorney>();
		    if (mvbaParties.Any())
		    {
			    attorneys = mvbaParties.OrderBy(x => x.DisplayOrderNumber)
                    // ReSharper disable once PossibleNullReferenceException
                    .Select(x => x.ClientSubjurisdiction.Jurisdiction)
                    .Select(condition)
                    .Where(x => !(x is null))
                    .Distinct()
                    .ToList();
		    }
		    else
		    {
			    if (!(FilingCounty is null))
			    {
				    attorneys = FilingCounty.CollectableJurisdictions.Where(x => x.County.Id == FilingCounty.Id).Select(condition).Where(x => !(x is null)).Distinct().ToList();
			    }
		    }
		    return attorneys.Any() ? attorneys.Select(x => x.Name).ToList().CombineAsEnglishSentence() : "";
		}

        [CanBeNull]
        private Attorney TryGetSigningAttorney()
	    {
			//If the all of mvba client parties are in jurisdictions represented by the same Signing AND Secondary Attorneys, choose those attorneys for the default values.
			var mvbaParties = Parties.Where(x => x.ClientType == ClientType.MvbaClient).OrderBy(x => x.DisplayOrderNumber).ToList();
		    var mvbaPartyJurisdictionAttorneys = mvbaParties
                .Select(x => x.ClientSubjurisdiction?.Jurisdiction)
                .Select(x => x?.SigningAttorney)
                .Distinct();

		    return mvbaPartyJurisdictionAttorneys.Count() == 1 
			    ? mvbaParties.First().ClientSubjurisdiction?.Jurisdiction.SigningAttorney 
			    : GetAttorney(mvbaParties, x => x.SigningAttorney);
	    }

        [CanBeNull]
        private Attorney GetSecondaryAttorney()
	    {
		    // If the all of mvba client parties are in jurisdictions represented by the same Signing AND Secondary Attorneys, choose those attorneys for the default values.
		    var mvbaParties = Parties.Where(x => x.ClientType == ClientType.MvbaClient).OrderBy(x => x.DisplayOrderNumber).ToList();
		    var mvbaPartyJurisdictionAttorneys = mvbaParties.Select(x => x.ClientSubjurisdiction?.Jurisdiction.SecondaryAttorney).Distinct();

		    return mvbaPartyJurisdictionAttorneys.Count() == 1
			    ? mvbaParties.First().ClientSubjurisdiction?.Jurisdiction.SecondaryAttorney
			    : GetAttorney(mvbaParties, x => x.SecondaryAttorney);
	    }

        [CanBeNull]
        private Attorney GetAttorney(IReadOnlyCollection<Party> mvbaParties, Func<Jurisdiction, Attorney> requestedAttorneyType)
	    {
		    if (FilingCounty is null)
		    {
			    return null;
		    }

		    if (mvbaParties.Any())
		    {
			    //If the mvba client parties are in jurisdictions represented by multiple Signing OR Secondary Attorneys,
			    //get the jurisdictions with a County_id that matches the filing county.
			    var jurisdictions = mvbaParties
                    .Select(x => x.ClientSubjurisdiction?.Jurisdiction)
                    .Where(x => x?.County.Id == FilingCounty.Id)
                    .Select(x=>x) // not null if we get here
                    .ToList();

			    //If all of those jurisdictions have the same Signing and Secondary Attorneys, then choose those attorneys for the defaults.
			    var attorneys = jurisdictions.Select(requestedAttorneyType).Distinct().Where(x => null != x).Where(x => x.Active && x.CanFileCases).ToList();
			    if (attorneys.Count == 1)
			    {
				    return attorneys.First();
			    }

			    //If there are multiple Signing OR Secondary attorneys, then do not provide a default for either the Signing or Secondary Attorney
			    //If there is not an mvba client party in a jurisdiction which has a County_id that matches the filing county,
			    //then do not provide a default for either the Signing or Secondary Attorney.
			    return null;
		    }
		    else
		    {
			    //If there are no mvba client parties or no parties on the case, get all of the jurisdictions that have the same county as the filing county.
			    var jurisdictions = FilingCounty.CollectableJurisdictions.Where(x => x.County.Id == FilingCounty.Id).ToList();
			    //If all of those jurisdictions have the same Signing and Secondary Attorneys, then choose those attorneys for the defaults.
			    var attorneys = jurisdictions.Select(requestedAttorneyType).Distinct().Where(x => null != x).Where(x=> x.Active && x.CanFileCases).ToList();
			    if (attorneys.Count == 1)
			    {
				    return attorneys.First();
			    }

			    //If there are multiple Signing OR Secondary attorneys, then do not provide a default for either the Signing or Secondary Attorney.
			    return null;
		    }
	    }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitType SuitType { get; set; } = null; // not null in the db

        [NotNull]
        public virtual IList<Tract> Tracts => (_wrappedTracts ?? (_wrappedTracts = SetupBeforeAndAfterActions(_tracts)))
	        .SetInternalList(_tracts = _tracts ?? new List<Tract>());

	    public virtual bool Inactive { get; set; }

        [CanBeNull]
        public virtual Jurisdiction TryGetAttorneyJurisdiction()
        {
            var tractPropertyAccount = ActiveTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .FirstOrDefault();
            return tractPropertyAccount?.Jurisdiction;
        }

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
            where T : class, ICanHaveNaturalKeys, ICanSetCase
        {
            return value.SetupBeforeAndAfterActions(AddItem, x => x.Case = null);
        }

        private bool AddItem<T>(T item)
            where T : class, ICanHaveNaturalKeys, ICanSetCase
        {
            if (item is CaseEvent @event)
            {
                if (UpdateCaseEventRecordAsync.IsDuplicate(@event.Event, @event.Document, @event.ReferenceId, @event.CreateDate, @event.Details, CaseHistory))
                {
                    return false;
                }
            }

            item.Case = this;
            return true;
        }

        [NotNull]
        public virtual IEnumerable<SaleCase> SaleCases => new List<SaleCase>(_saleCases).AsReadOnly();

        [NotNull]
        public virtual IEnumerable<SettingCase> SettingCases => new List<SettingCase>(_settingCases).AsReadOnly();

        [CanBeNull]
        public virtual Setting GetActiveJudgment()
        {
            var activeJudgmentCase = SettingCases.FirstOrDefault(x => !x.Withdrawn);
            return activeJudgmentCase?.Setting;
        }

        [NotNull]
        public virtual string FilingCourtDetails
        {
            get
            {
                var filingCourtDetails = "";
                if (!(FilingCourt is null) && !(FilingCourtType is null))
                {
	                filingCourtDetails = FilingCourtType.GetDescriptionForStyling(FilingCourt.CourtNumber)+", ";
	            }
                return FilingCounty is null ? "" : $"{filingCourtDetails}{FilingCounty.Name} County, Texas";
            }
        }

        public virtual bool HasBankruptcies => Bankruptcies.Any();

        [NotNull]
	    public virtual SuitCaseStatusType CaseStatus
	    {
		    get => SuitCaseStatusType.GetFor(this);
		    // ReSharper disable once ValueParameterNotUsed
			set { }
	    }

        [CanBeNull]
        public virtual CaseEvent LastCaseEvent // not stored
        {
            get
            {
                var sortedCaseHistory = CaseHistory
                    .Where(x => x.Event.Status == EventStatusType.Status)
                    .OrderByDescending(x => x.CreateDate)
                    .ThenByDescending(x => x.Event.DisplayOrderNumber)
                    .ToList();
                var lastCaseEvent = sortedCaseHistory.FirstOrDefault();
                if (lastCaseEvent?.Event is null)
                {
                    return null;
                }
                if (lastCaseEvent.Event == SuitCaseEventType.JudgmentRemoved)
                {
                    foreach (var @event in sortedCaseHistory.Where(@event => @event.Event == SuitCaseEventType.SuitFiled || @event.Event == SuitCaseEventType.SuitRemoved))
                    {
                        lastCaseEvent = @event;
                        break;
                    }
                }
                if (lastCaseEvent.Event == SuitCaseEventType.SuitRemoved)
                {
                    foreach (var @event in sortedCaseHistory.Where(@event => @event.Event == SuitCaseEventType.CaseCreated))
                    {
                        lastCaseEvent = @event;
                        break;
                    }
                }
                return lastCaseEvent;
            }
        }

        [CanBeNull]
        public virtual JudgmentType JudgmentType
        {
            get
            {
                if (_judgmentType is null)
                {
                    if (HasJudgment)
                    {
                        _judgmentType = JudgmentType.Judgment;
                    }
                }
                return _judgmentType;
            }
            set => _judgmentType = value;
        }

        public virtual bool HasJudgment => JudgmentDate.HasValue;

        [NotNull]
	    public virtual List<string> DefendantAnswers
        {
            get
            {
                var defendantAnswers = new HashSet<string>();

                var answers = ActiveDefendants
                    .Select(defendant => defendant.Answers.OrderByDescending(x => x.AnswerDate ?? x.AdLitemAppointmentDate).FirstOrDefault())
                    .Where(latestAnswer => !(latestAnswer is null))
                    .Distinct()
                    .GroupBy(x => x.AnswerType)
                    .Select(x => new
                    {
                        x.Key,
                        Answers = x.Select(y=> y).ToList()
                    })
                    .ToList();

                answers.Where(x => x.Key == AnswerType.AdLitem)
                    .SelectMany(x => x.Answers)
                    .ForEach(x => defendantAnswers.Add($"{x.Attorney?.Name ?? "Unknown Attorney"}, Attorney Ad Litem"));
                answers.Where(x => x.Key == AnswerType.Prose).SelectMany(x => x.Answers).ForEach(x => x.Defendants.ForEach(y => defendantAnswers.Add($"Pro se: {y.Name + GetServiceTypeDescription(y)}")));
                answers.Where(x => x.Key == AnswerType.Disclaimer).SelectMany(x => x.Answers).ForEach(x => x.Defendants.ForEach(y => defendantAnswers.Add($"Disclaimer: {y.Name + GetServiceTypeDescription(y)}")));
                answers.Where(x => x.Key == AnswerType.GeneralDenial)
                    .SelectMany(x => x.Answers)
                    .ForEach(x => defendantAnswers.Add($"{AnswerType.GeneralDenial.Description}: {x.Attorney?.Name ?? "Unknown Attorney"}, {x.Attorney?.AttorneysForText ?? ""} {x.Defendants.Select(defendant => defendant.Name + GetServiceTypeDescription(defendant)).ToList().CombineAsEnglishSentence()}"));
                answers.Where(x => x.Key == AnswerType.WaiverOfService)
                    .SelectMany(x => x.Answers)
                    .ForEach(x =>
                    {
	                    // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
	                    if (!(x.Attorney is null))
                        {
                            defendantAnswers.Add($"{AnswerType.WaiverOfService.Description}: {x.Attorney.Name}, {x.Attorney.AttorneysForText} {x.Defendants.Select(defendant => defendant.Name + GetServiceTypeDescription(defendant)).ToList().CombineAsEnglishSentence()}");
                        }
                        else
                        {
                            defendantAnswers.Add($"{AnswerType.WaiverOfService.Description}: {x.Defendants.Select(defendant => defendant.Name + GetServiceTypeDescription(defendant)).ToList().CombineAsEnglishSentence()}");
                        }
                    });
                return defendantAnswers.ToList();
            }
        }
        public virtual int? CauseListDisplayOrderNumber { get; set; }
	    public virtual DateTime? BankruptciesLastChecked { get; set; }
	    public virtual bool ShouldBeDeleted { get; set; }
		public virtual DateTime? TaxesLastChecked { get; set; }

	    private bool IsActive()
        {
            return !Inactive;
        }

        [CanBeNull]
        public virtual string GetLastActionCauseNumber()
        {
            return IsActive() && !HasJudgment && FileDate.HasValue || SendLastActionBasedOnJudgmentType() ? CauseNumber : null;
        }

        public virtual DateTime? GetLastActionJudgmentDate()
        {
            return SendLastActionBasedOnJudgmentType() ? JudgmentDate : null;
        }

        public virtual bool SendLastActionBasedOnJudgmentType()
        {
            return IsActive() && HasJudgment && JudgmentType == JudgmentType.Judgment;
        }

        [NotNull]
        private static string GetServiceTypeDescription(Defendant defendant)
        {
            if (defendant.ServiceType == ServiceType.CitationByPosting ||
                defendant.ServiceType == ServiceType.CitationByPublication)
            {
                return " (" + defendant.ServiceType.Description + ")";
            }
            return "";
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual int Hash { get; set; }
		
	    [TrimmedValueMaxLength(CaseMap.CaseAlertMaxLength)]
        [CanBeNull]
        public virtual string CaseAlert { get; set; }
	    public virtual DateTime? CaseAlertDate { get; set; }

        [CanBeNull]
        public virtual User CaseAlertUser { get; set; }
        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }

    }
}