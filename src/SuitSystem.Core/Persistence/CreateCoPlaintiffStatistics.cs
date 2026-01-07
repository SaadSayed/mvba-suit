using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class CreateCoPlaintiffStatistics : RequestHandler<CreateCoPlaintiffStatistics.Request, IList<CoPlaintiffStatistic>>
    {
        private static IList<CoPlaintiffStatistic> CreateStatistics(Case @case, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, DateTime createDate, User createdBy, DateTime? eventDate, string letterType, params SuitCaseEventType[] caseEventTypes)
        {
            var requestedDefendants = (documentType.DefendantSource.GetDefendants(selectedDefendants, @case) ?? new List<Defendant>()).ToHashSet();
            var requestedTracts = documentType.TractSource.GetTracts(selectedTracts, @case).ToHashSet();
            var statisticType = documentType == DocumentType.None ? StatisticType.CaseStatusChanged : StatisticType.DocumentGenerated;

            var tractCoPlaintiffs = requestedTracts.SelectMany(x => x.TractCoPlaintiffs);

            if (documentType != DocumentType.None)
            {
                tractCoPlaintiffs = tractCoPlaintiffs.Where(x => documentType.AddCoPlaintiffAmountSummary(x.CommonCoPlaintiff));
            }

            var coPlaintiffStatistics = tractCoPlaintiffs
                .SelectMany(x => x.TractCoPlaintiffAmounts)
                .GroupBy(x => x.CommonCoPlaintiffAmountType)
                .Select(x =>
                {
                    var tractCoPlaintiff = x.First().TractCoPlaintiff;
                    return new CoPlaintiffStatistic
                    {
                        TractCoPlaintiff = tractCoPlaintiff,
                        BaseAmount = x.Sum(y => y.BaseAmount),
                        TotalDue = x.Sum(y => y.CurrentTotalDue),
                        CoPlaintiffTypeName = tractCoPlaintiff.CommonCoPlaintiff.CoPlaintiffType.Name,
                        CoPlaintiffName = tractCoPlaintiff.CommonCoPlaintiff.Name,
                        AccountNumber = tractCoPlaintiff.AccountNumber,
                        CoPlaintiffAmountTypeName = x.Key.Description,
                        Case = @case,
                        // ReSharper disable once AssignNullToNotNullAttribute
                        FilingCounty = @case.FilingCounty,
                        CaseControlNumber = @case.ControlNumber,
                        // ReSharper disable once AssignNullToNotNullAttribute
                        CaseLegalAssistant = @case.LegalAssistant,
                        // ReSharper disable once AssignNullToNotNullAttribute
                        CaseAttorney = @case.SigningAttorney,
                        SuitType = @case.SuitType,
                        LetterType = letterType,
                        DocumentType = documentType,
                        CauseNumber = @case.CauseNumber,
                        CreateDate = createDate,
                        EventDate = eventDate,
                        Operator = createdBy,
                        StatisticType = statisticType
                    };
                });

            var plaintiffStatistics = coPlaintiffStatistics as CoPlaintiffStatistic[] ?? coPlaintiffStatistics.ToArray();
            return (from caseEventType in caseEventTypes
                from coPlaintiffStatistic in plaintiffStatistics
                let statisticDefendants = coPlaintiffStatistic.TractCoPlaintiff.Tract.Defendants.Intersect(requestedDefendants).ToArray()
                let defendants = statisticDefendants.Any()
                    ? statisticDefendants
                    : requestedDefendants.Any()
                        ? requestedDefendants.ToArray()
                        : new Defendant[] { null }
                from defendant in defendants
                select CreateStatistic(defendant, caseEventType, coPlaintiffStatistic)).ToList();
        }

        private static CoPlaintiffStatistic CreateStatistic(Defendant defendant, SuitCaseEventType caseEventType, CoPlaintiffStatistic coPlaintiffStatistic)
        {
            var statistic = coPlaintiffStatistic.MapTo<CoPlaintiffStatistic>();
            statistic.Defendant = defendant;
            statistic.DefendantName = defendant.Name;
            statistic.CaseEventType = caseEventType;
            return statistic;
        }

        protected override IList<CoPlaintiffStatistic> Handle(Request request)
        {
            return CreateStatistics(request.Case, request.DocumentType, request.SelectedTracts, request.SelectedDefendants, request.CreateDate, request.CreatedBy, request.EventDate, request.LetterType ?? "", request.CaseEventTypes);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IList<CoPlaintiffStatistic>>
        {
            public Request(Case @case, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, DateTime createDate, User createdBy, DateTime? eventDate, params SuitCaseEventType[] caseEventTypes)
            {
                Case = @case;
                DocumentType = documentType;
                SelectedTracts = selectedTracts;
                SelectedDefendants = selectedDefendants;
                CreateDate = createDate;
                CreatedBy = createdBy;
                EventDate = eventDate;
                CaseEventTypes = caseEventTypes;
            }

            public Request(Case @case, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, IReadOnlyList<Defendant> selectedDefendants, DateTime createDate, User createdBy, DateTime? eventDate, string letterType, params SuitCaseEventType[] caseEventTypes)
            {
                Case = @case;
                DocumentType = documentType;
                SelectedTracts = selectedTracts;
                SelectedDefendants = selectedDefendants;
                CreateDate = createDate;
                CreatedBy = createdBy;
                EventDate = eventDate;
                LetterType = letterType;
                CaseEventTypes = caseEventTypes;
            }

            public Case Case { get; }
            public DocumentType DocumentType { get; }
            public IReadOnlyList<Tract> SelectedTracts { get; }
            public IReadOnlyList<Defendant> SelectedDefendants { get; }
            public DateTime CreateDate { get; }
            public User CreatedBy { get; }
            public DateTime? EventDate { get; }
            public string LetterType { get; }
            public SuitCaseEventType[] CaseEventTypes { get; }
        }
    }
}