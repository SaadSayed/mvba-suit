using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainCaseToRavenSuitCase : RequestHandler<ConvertDomainCaseToRavenSuitCase.Request, RavenSuitCase>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainCaseToRavenSuitCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenSuitCase Convert(Case @case, IReadOnlyCollection<Party> requestParties, IEnumerable<Tract> requestTracts, IEnumerable<EFileTexasCaseFilingEnvelope> requestEFileEnvelopes, IEnumerable<Answer> requestAnswers, IList<Defendant> requestDefendants)
        {
            var result = new RavenSuitCase
            {
                CaseId = @case.Id,
                CreateDate = @case.DateCreated.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                DateFiled = @case.FileDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Inactive = @case.Inactive,
                FilingCountyId = @case.FilingCounty?.Id ?? 0,
                FilingCourtId = @case.FilingCourt?.Id ?? 0,
                LinkedBankruptcyCaseIds = @case.Bankruptcies.OrderBy(x => x.Id).Select(x => x.Id).ToArray(),
                LinkedBankruptcyCaseNumbers = @case.Bankruptcies.OrderBy(x => x.Id).Select(x => x.CaseNumber).ToArray(),
                CauseNumber = @case.CauseNumber,
                CauseListControlNumber = @case.CauseListControlNumber,
                ControlNumber = @case.ControlNumber,
                DefendantStyling = @case.DefendantStyling,
                PlaintiffStyling = @case.PlaintiffStyling,
                ShouldBeDeleted = GetShouldBeDeleted(@case),
                BankruptciesLastChecked = @case.BankruptciesLastChecked.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                TaxesLastChecked = @case.TaxesLastChecked.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                CaseAlert = @case.CaseAlert,
                CaseAlertDate = @case.CaseAlertDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                CaseAlertUserKey = @case.CaseAlertUser?.Key,
                LegalAssistantKey = @case.LegalAssistant?.Key
            };
            if (!(@case.SuitType is null))
            {
                result.SuitType = @case.SuitType.Key;
            }

            var caseStatus = @case.CaseStatus;
            result.CaseStatus = caseStatus.Key;
            if (!(@case.JudgmentType is null))
            {
                result.JudgmentType = @case.JudgmentType.Key;
            }

            result.Jurisdictions = requestParties
                .Where(x => !(x.ClientSubjurisdiction?.Jurisdiction is null))
                .Select(x => x.ClientSubjurisdiction.Jurisdiction.Key)
                .OrderBy(x => x)
                .ToArray();
            result.Parties = requestParties
                .OrderBy(x => x.Name).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainPartyToRavenSuitParty.Request(x)).Result)
                .ToArray();
            result.CaseHistory = @case.CaseHistory
                .OrderBy(x => x.CreateDate).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainCaseEventToRavenSuitCaseHistory.Request(x)).Result)
                .ToArray();

            result.EFileTexasCaseFilingEnvelopes = requestEFileEnvelopes
                .Where(x => x.EFileTexasDocumentFilings.Any())
                .OrderBy(x => x.CreateDate).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainEFileTexasCaseFilingEnvelopeToRavenSuitEFileTexasCaseFilingEnvelope.Request(x)).Result)
                .ToArray();

            result.Answers = requestAnswers
                .OrderBy(x => x.AnswerDate).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainAnswerToRavenSuitDefendantAnswer.Request(x)).Result)
                .ToArray();

            result.CaseFees = @case.CaseFees
                .OrderBy(x => x.Description).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainCaseFeeToRavenSuitCaseFee.Request(x)).Result)
                .ToArray();

            if (@case.JudgmentDate.HasValue)
            {
                result.JudgmentDate = @case.JudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                result.JudgmentTotalDue = requestTracts
                    .SelectMany(x => TractPropertyAccountFilter.All.GetFrom(x))
                    .Sum(x => x.JudgmentTotalDue);
            }

            result.AllOutcomes = GetAllOutcomes(requestDefendants);
            result.LastOutcomes = GetLastOutcomes(requestDefendants);
            result.CitationDates = requestDefendants.SelectMany(x => x.CitationHistory).Where(x => x.CitationDate.HasValue).Select(x => x.CitationDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC()).Distinct().ToArray();
            result.CitationServiceTypes = GetCitationServiceTypes(requestDefendants);
            return result;
        }

        private static string[] GetAllOutcomes(IEnumerable<Defendant> defendants)
        {
            return defendants
                .Where(x => !x.Inactive)
                .SelectMany(x => x.CitationHistory)
                .Select(x => x.Outcome is null || string.IsNullOrEmpty(x.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : x.Outcome.Key)
                .Distinct()
                .OrderBy(x => x)
                .ToArray();
        }

        private static string[] GetLastOutcomes(IEnumerable<Defendant> defendants)
        {
            var list = new List<string>();
            var citationList = defendants
                .Where(x => !x.Inactive)
                .SelectMany(x => x.CitationHistory)
                .GroupBy(x => x.Defendant.Id)
                .ToList();
            foreach (var citations in citationList)
            {
                var citation = citations.OrderByDescending(x => x.CitationDate).FirstOrDefault();
                if (!(citation is null))
                {
                    list.Add(citation.Outcome is null || string.IsNullOrEmpty(citation.Outcome.Key) ? ServiceOutcomeType.NoOutcome.Key : citation.Outcome.Key);
                }
            }

            return list.Distinct().OrderBy(x => x).ToArray();
        }

        private static string[] GetCitationServiceTypes(IList<Defendant> defendants)
        {
            var list = new List<string>();
            var citationList = defendants
                .Where(x => !x.Inactive)
                .SelectMany(x => x.CitationHistory)
                .GroupBy(x => x.Defendant.Id)
                .ToList();
            foreach (var citations in citationList)
            {
                var citation = citations.OrderByDescending(x => x.CitationDate).FirstOrDefault();
                if (!(citation?.ServiceType is null))
                {
                    list.Add(citation.ServiceType.Key);
                }
            }

            list.AddRange(defendants.Where(x => x.CitationHistory is null || x.CitationHistory.Count == 0).Select(x => x.ServiceType).Where(x => null != x).Select(x => x.Key));

            return list.Distinct().OrderBy(x => x).ToArray();
        }

        private static bool GetShouldBeDeleted(Case suit)
        {
            if (suit.ShouldBeDeleted)
            {
                return true;
            }

            var markerStrings = new[] { "Do not", "delete", "Duplicate", "Aeridy", "Purge", "xxxx" };
            if (!(suit.CauseNumber is null) && markerStrings.Any(x => suit.CauseNumber.IndexOf(x, StringComparison.CurrentCultureIgnoreCase) != -1))
            {
                return true;
            }

            if (!(suit.PlaintiffStyling is null))
            {
                if (markerStrings.Where(x => !x.Equals("Do not", StringComparison.CurrentCultureIgnoreCase)).Any(x => suit.PlaintiffStyling.IndexOf(x, StringComparison.CurrentCultureIgnoreCase) != -1))
                {
                    return true;
                }

                if (suit.PlaintiffStyling.IndexOf("Do not", StringComparison.CurrentCultureIgnoreCase) != -1 &&
                    suit.PlaintiffStyling.IndexOf("Do not sell", StringComparison.CurrentCultureIgnoreCase) == -1)
                {
                    return true;
                }
            }

            if (!(suit.DefendantStyling is null))
            {
                if (markerStrings.Where(x => !x.Equals("Purge", StringComparison.CurrentCultureIgnoreCase)).Any(x => suit.DefendantStyling.IndexOf(x, StringComparison.CurrentCultureIgnoreCase) != -1)
                    && markerStrings.Where(x => !x.Equals("Do not", StringComparison.CurrentCultureIgnoreCase)).Any(x => suit.DefendantStyling.IndexOf(x, StringComparison.CurrentCultureIgnoreCase) != -1))
                {
                    return true;
                }

                if (suit.DefendantStyling.IndexOf("Purge", StringComparison.CurrentCultureIgnoreCase) != -1 &&
                    suit.DefendantStyling.IndexOf("Spurge", StringComparison.CurrentCultureIgnoreCase) == -1)
                {
                    return true;
                }

                if (suit.DefendantStyling.IndexOf("Do not", StringComparison.CurrentCultureIgnoreCase) != -1 &&
                    suit.DefendantStyling.IndexOf("Do not sell", StringComparison.CurrentCultureIgnoreCase) == -1)
                {
                    return true;
                }
            }

            return false;
        }

        protected override RavenSuitCase Handle(Request request)
        {
            var requestParties = request.Parties ?? request.Case.Parties.ToList();

            var requestTracts = request.Tracts ?? request.Case.Tracts.ToList();

            var requestDefendants = request.Defendants ?? request.Case.Defendants.ToList();

            var requestEFileEnvelopes = request.EFileEnvelopes ?? request.Case.EFileTexasCaseFilingEnvelopes.ToList();

            var requestAnswers = request.Answers ?? request.Case.Answers.ToList();

            return Convert(request.Case, requestParties, requestTracts, requestEFileEnvelopes, requestAnswers, requestDefendants);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitCase>
        {
            public Request(Case @case,
                List<Party> parties = null,
                List<Tract> tracts = null,
                List<Defendant> defendants = null,
                List<EFileTexasCaseFilingEnvelope> eFileEnvelopes = null,
                List<Answer> answers = null)
            {
                Case = @case;
                Parties = parties;
                Tracts = tracts;
                Defendants = defendants;
                EFileEnvelopes = eFileEnvelopes;
                Answers = answers;
            }

            public Case Case { get; }
            public List<Party> Parties { get; }
            public List<Tract> Tracts { get; }
            public List<Defendant> Defendants { get; }
            public List<EFileTexasCaseFilingEnvelope> EFileEnvelopes { get; }
            public List<Answer> Answers { get; }
        }
    }
}