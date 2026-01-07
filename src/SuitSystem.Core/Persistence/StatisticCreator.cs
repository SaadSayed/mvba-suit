using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Persistence
{
    public interface IStatisticCreator
    {
        void CreateStatistics(Case @case, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, Attorney selectedSigningAttorney, DateTime createDate, User createdBy, DateTime? eventDate, params SuitCaseEventType[] caseEventTypes);
        void CreateStatistics(Case @case, string letterType, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, Attorney selectedSigningAttorney, DateTime createDate, User createdBy, DateTime? eventDate, params SuitCaseEventType[] caseEventTypes);
    }

    [UsedImplicitly]
    public class StatisticCreator : IStatisticCreator
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _messageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public StatisticCreator(
            IRavenDbMessageRepository messageRepository,
            IMediator mediator)
        {
            _messageRepository = messageRepository;
            _mediator = mediator;
        }

        public void CreateStatistics(Case @case, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, Attorney selectedSigningAttorney, DateTime createDate, User createdBy, DateTime? eventDate, params SuitCaseEventType[] caseEventTypes)
        {
            CreateStatistics(@case, "", documentType, selectedTracts, selectedDefendants, selectedSigningAttorney, createDate, createdBy, eventDate, caseEventTypes);
        }

        public void CreateStatistics(Case @case, string letterType, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, Attorney selectedSigningAttorney, DateTime createDate, User createdBy, DateTime? eventDate, params SuitCaseEventType[] caseEventTypes)
        {
            var requestedDefendants = (documentType.DefendantSource.GetDefendants(selectedDefendants, @case) ?? new List<Defendant>()).ToHashSet();
            var requestedTracts = documentType.TractSource.GetTracts(selectedTracts, @case).ToHashSet();
            var taxRecordLookup = new Dictionary<TaxRecordSource, List<IGrouping<string, IConvertibleToTaxRecordDto>>>();

            var stats = (from caseEventType in caseEventTypes
                    let statisticTaxRecordType = GetStatisticTaxRecordType(documentType, caseEventType)
                    let propertyAccountSubjurisdictionTaxRecords = GetTaxRecords(taxRecordLookup, statisticTaxRecordType, requestedTracts)
                    from propertyAccountSubjurisdictionTaxRecordList in propertyAccountSubjurisdictionTaxRecords.Any()
                        ? propertyAccountSubjurisdictionTaxRecords
                        : new List<IConvertibleToTaxRecordDto>
                        {
                            new TractTaxRecord
                            {
                                TractPropertyAccount = new TractPropertyAccount
                                {
                                    Tract = new Tract()
                                }
                            }
                        }.GroupBy(x => "").ToList()
                    let firstTaxRecord = propertyAccountSubjurisdictionTaxRecordList.First()
                    let subjurisdiction = firstTaxRecord.Subjurisdiction
                    let propertyAccount = firstTaxRecord.TractPropertyAccount
                    let baseTax = propertyAccountSubjurisdictionTaxRecordList.Sum(x => x.BaseTax)
                    let totalDue = propertyAccountSubjurisdictionTaxRecordList.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue)
                    let statisticDefendants = propertyAccount.Tract.Defendants.Intersect(requestedDefendants).ToArray()
                    let defendants = statisticDefendants.Any()
                        ? statisticDefendants
                        : subjurisdiction is null && requestedDefendants.Any()
                            ? requestedDefendants.ToArray()
                            : new Defendant[] { null }
                    from defendant in defendants
                    select CreateStatistics(baseTax, @case, documentType, letterType, propertyAccount, selectedSigningAttorney, createDate, createdBy, defendant, subjurisdiction, totalDue, caseEventType, eventDate))
// ReSharper disable once PossibleMultipleEnumeration
                .SelectMany(x => x)
                .ToList();

            SaveAsync(stats);
        }

        private static Statistic CreateStatistic(decimal baseTax, Case @case, SuitCaseEventType caseEventType, Attorney signingAttorney, DocumentType documentType, string letterType, LegalAssistant caseLegalAssistant, DateTime createDate, [CanBeNull] Defendant defendant, DateTime? eventDate, User createdBy, [CanBeNull] TractPropertyAccount propertyAccount, StatisticType statisticType, Subjurisdiction subjurisdiction, decimal totalDue)
        {
            var statistic = new Statistic
            {
                AccountNumber = propertyAccount?.AccountNumber,
                BaseTax = baseTax,
                Case = @case,
                CaseAttorney = signingAttorney,
                CaseControlNumber = @case.ControlNumber,
                CaseEventType = caseEventType,
                CaseLegalAssistant = caseLegalAssistant,
                CauseNumber = @case.CauseNumber,
                CreateDate = createDate,
                Defendant = defendant,
                DefendantName = defendant?.Name,
                DocumentType = documentType,
                JurisdictionCode = subjurisdiction.Jurisdiction.JurisdictionCode,
                LetterType = letterType,
                EventDate = eventDate,
                Operator = createdBy,
                PropertyAccount = propertyAccount,
                StatisticType = statisticType,
                Subjurisdiction = subjurisdiction,
                SubjurisdictionCode = subjurisdiction.SubjurisdictionCode,
                TotalDue = totalDue,
                SuitType = @case.SuitType
            };
            return statistic;
        }

        private static IEnumerable<Statistic> CreateStatistics(decimal baseTax, Case @case, DocumentType documentType, string letterType, TractPropertyAccount propertyAccount, Attorney selectedSigningAttorney, DateTime createDate, User createdBy, Defendant defendant, Subjurisdiction subjurisdiction, decimal totalDue, SuitCaseEventType caseEventType, DateTime? eventDate)
        {
            var signingAttorney = selectedSigningAttorney ?? @case.SigningAttorney;
            var caseLegalAssistant = @case.LegalAssistant;
            var statisticType = documentType == DocumentType.None ? StatisticType.CaseStatusChanged : StatisticType.DocumentGenerated;
            if (!(subjurisdiction is null) && !(defendant is null))
            {
                var statistic = CreateStatistic(baseTax, @case, caseEventType, signingAttorney, documentType, letterType, caseLegalAssistant, createDate, defendant, eventDate, createdBy, propertyAccount, statisticType, subjurisdiction, totalDue);
                yield return statistic;
                yield break;
            }

            // dismissed tract - gets no defendants so defendant is null
            if (defendant is null)
            {
                foreach (var statistic1 in CreateTractStatistics(baseTax, @case, documentType, letterType, propertyAccount, createDate, createdBy, totalDue, caseEventType, eventDate, statisticType, caseLegalAssistant, signingAttorney))
                {
                    yield return statistic1;
                }

                yield break;
            }

            // dismissed defendant - gets no selected tracts, so subjurisdiction is null
            // use defendant's linked tracts
            var defendantTractSubjurisdictions = defendant.GetLinkedTracts()
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .Distinct()
                .ToList();

            if (defendantTractSubjurisdictions.Any())
            {
                var selectedTaxRecords = defendant.GetLinkedTracts()
                    .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                    .SelectMany(x => documentType.TaxRecordSource.GetTaxRecords(x));
                var taxRecords = selectedTaxRecords
                    .GroupBy(x => x.TractPropertyAccount.Id + "," + x.Subjurisdiction.Id)
                    .ToList();

                foreach (var propertyAccountSubjurisdictionTaxRecordList in taxRecords)
                {
                    var firstTaxRecord = propertyAccountSubjurisdictionTaxRecordList.First();
                    subjurisdiction = firstTaxRecord.Subjurisdiction;
                    propertyAccount = firstTaxRecord.TractPropertyAccount;
                    baseTax = propertyAccountSubjurisdictionTaxRecordList.Sum(x => x.BaseTax);
                    totalDue = propertyAccountSubjurisdictionTaxRecordList.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue);

                    yield return CreateStatistic(baseTax, @case, caseEventType, signingAttorney, documentType, letterType, caseLegalAssistant, createDate, defendant, eventDate, createdBy, propertyAccount, statisticType, subjurisdiction, totalDue);
                }

                yield break;
            }

            // no associated tracts, use subjurisdictions from all tracts in the case
            var subjurisdictions = @case.Tracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .Distinct()
                .ToList();

            if (subjurisdictions.Any())
            {
                foreach (var statistic in subjurisdictions.Select(subjurisdiction1 => CreateStatistic(baseTax, @case, caseEventType, signingAttorney, documentType, letterType, caseLegalAssistant, createDate, defendant, eventDate, createdBy, null, statisticType, subjurisdiction1, totalDue)))
                {
                    yield return statistic;
                }

                yield break;
            }

            // no subjurisdictions, use the 'default' subjurisdiction of each plaintiff

            var plaintiffSubjurisdictions = @case.Plaintiffs
                .Select(x => x.ClientSubjurisdiction)
                .Where(x => !(x is null))
                .Distinct()
                .ToList();

            if (plaintiffSubjurisdictions.Any())
            {
                foreach (var statistic in plaintiffSubjurisdictions.Select(subjurisdiction1 => CreateStatistic(baseTax, @case, caseEventType, signingAttorney, documentType, letterType, caseLegalAssistant, createDate, defendant, eventDate, createdBy, null, statisticType, subjurisdiction1, totalDue)))
                {
                    yield return statistic;
                }
            }

            // otherwise forget about it
        }

        private static IEnumerable<Statistic> CreateTractStatistics(decimal baseTax, Case @case, DocumentType documentType, string letterType, TractPropertyAccount propertyAccount, DateTime createDate, User createdBy, decimal totalDue, SuitCaseEventType caseEventType, DateTime? eventDate, StatisticType statisticType, LegalAssistant caseLegalAssistant, Attorney signingAttorney)
        {
            var tractSubjurisdictions = TractPropertyAccountFilter.Active.GetFrom(propertyAccount.Tract)
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .Distinct()
                .ToList();
            if (tractSubjurisdictions.Any())
            {
                // use tract's linked defendants
                foreach (var tractSubjurisdiction in tractSubjurisdictions)
                {
                    yield return CreateStatistic(baseTax, @case, caseEventType, signingAttorney, documentType, letterType, caseLegalAssistant, createDate, null, eventDate, createdBy, propertyAccount, statisticType, tractSubjurisdiction, totalDue);
                }

                yield break;
            }

            // no linked subjurisdictions, use plaintiff default subjurisdictions
            var plaintiffSubjurisdictions = @case.Plaintiffs
                .Select(x => x.ClientSubjurisdiction)
                .Where(x => !(x is null))
                .Distinct()
                .ToList();

            if (plaintiffSubjurisdictions.Any())
            {
                foreach (var statistic in plaintiffSubjurisdictions.Select(subjurisdiction1 => CreateStatistic(baseTax, @case, caseEventType, signingAttorney, documentType, letterType, caseLegalAssistant, createDate, null, eventDate, createdBy, null, statisticType, subjurisdiction1, totalDue)))
                {
                    yield return statistic;
                }
            }

            // no plaintiffs either, forget about it
        }

        private static TaxRecordSource GetStatisticTaxRecordType(DocumentType documentType, SuitCaseEventType caseEventType)
        {
            return documentType == DocumentType.None ? caseEventType.TaxRecordSource : documentType.TaxRecordSource;
        }

// ReSharper disable ParameterTypeCanBeEnumerable.Local
        private static List<IGrouping<string, IConvertibleToTaxRecordDto>> GetTaxRecords(IDictionary<TaxRecordSource, List<IGrouping<string, IConvertibleToTaxRecordDto>>> taxRecordLookup, TaxRecordSource taxRecordSource, HashSet<Tract> requestedTracts)
        {
// ReSharper restore ParameterTypeCanBeEnumerable.Local
            if (taxRecordLookup.TryGetValue(taxRecordSource, out var taxRecords))
            {
                return taxRecords;
            }

            var selectedTaxRecords = requestedTracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .SelectMany(propertyAccount => taxRecordSource.GetTaxRecords(propertyAccount));
            taxRecords = selectedTaxRecords
                .GroupBy(x => x.TractPropertyAccount.Id + "," + x.Subjurisdiction.Id)
                .ToList();

            taxRecordLookup.Add(taxRecordSource, taxRecords);

            return taxRecords;
        }

        private void SaveAsync(IEnumerable<Statistic> statistics)
        {
            string user = null;
            var infos = statistics.Select(statistic => GetSaveStatisticRequest(statistic, ref user))
                .ToArray();

            var message = new SaveStatisticsAsync.Request(infos);

            _messageRepository.Save(message, user ?? "System", _mediator.CurrentDateTime().AddMinutes(3));
        }

        private static SaveStatisticInfo GetSaveStatisticRequest(Statistic statistic, ref string user)
        {
            if (user is null)
            {
                user = statistic.Operator.LoginName;
            }

            // ReSharper disable UseObjectOrCollectionInitializer
            var saveStatisticRequest = new SaveStatisticInfo();
            saveStatisticRequest.AccountNumber = statistic.AccountNumber;
            saveStatisticRequest.BaseTax = statistic.BaseTax;
            saveStatisticRequest.CaseId = statistic.Case.Id;
            saveStatisticRequest.CaseAttorneyId = statistic.CaseAttorney?.Id ?? 0;
            saveStatisticRequest.CaseEventType = statistic.CaseEventType.Key;
            saveStatisticRequest.CaseLegalAssistantId = statistic.CaseLegalAssistant?.Id ?? 0;
            saveStatisticRequest.CauseNumber = statistic.CauseNumber;
            saveStatisticRequest.CreateDate = statistic.CreateDate;
            saveStatisticRequest.DefendantId = statistic.Defendant?.Id;
            saveStatisticRequest.DocumentType = statistic.DocumentType.Key;
            saveStatisticRequest.JurisdictionCode = statistic.JurisdictionCode;
            saveStatisticRequest.LetterType = statistic.LetterType;
            saveStatisticRequest.EventDate = statistic.EventDate;
            saveStatisticRequest.OperatorId = statistic.Operator.Id;
            saveStatisticRequest.PropertyAccountId = statistic.PropertyAccount?.Id;
            saveStatisticRequest.StatisticType = statistic.StatisticType.Key;
            saveStatisticRequest.SubjurisdictionId = statistic.Subjurisdiction.Id;
            saveStatisticRequest.TotalDue = statistic.TotalDue;
            // ReSharper restore UseObjectOrCollectionInitializer
            return saveStatisticRequest;
        }
    }
}