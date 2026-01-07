using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NHibernate.Exceptions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.PostDocumentGenerationEvents
{
    [UsedImplicitly]
    public sealed class SaveStatisticsAsync : RequestHandler<SaveStatisticsAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveStatisticsAsync(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Notification<ResultType> Update(IEnumerable<SaveStatisticInfo> requests)
        {
            var userCache = _mediator.CreateUserCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            try
            {
                foreach (var requestGroup in requests
                             .GroupBy(x => x.CaseId)
                             .Select(x => x.ToList()))
                {
                    if (_repository.ExecuteScalar(new CountCasesWithIdScalarQuery(requestGroup[0].CaseId)) == 0)
                    {
                        continue;
                    }

                    foreach (var result in requestGroup
                                 .Select(request => Execute(request, userCache, subjurisdictionCache))
                                 .Where(result => result.HasErrors))
                    {
                        return new Notification<ResultType>(result)
                        {
                            Item = ResultType.Error
                        };
                    }
                }

                return new Notification<ResultType>
                {
                    Item = ResultType.Processed
                };
            }
            catch (GenericADOException exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);

                return new Notification<ResultType>
                {
                    Item = ResultType.ProcessAgain
                };
            }
        }

        private Notification Execute(SaveStatisticInfo info, UserCache userCache, SubjurisdictionCache subjurisdictionCache)
        {
            var @case = _mediator.GetSuitCase(info.CaseId);
            var caseAttorney = info.CaseAttorneyId > 0 ? _mediator.GetAttorney(info.CaseAttorneyId) : null;
            var caseLegalAssistant = _mediator.GetLegalAssistant(info.CaseLegalAssistantId);
            var defendant = info.DefendantId is null ? null : _mediator.TryGetDefendant(info.DefendantId.Value);
            var createdBy = userCache.Get(info.OperatorId);
            var propertyAccount = info.PropertyAccountId is null ? null : _mediator.TryGetTractPropertyAccount(info.PropertyAccountId.Value);
            var subjurisdiction = subjurisdictionCache.Get(info.SubjurisdictionId);

            var statistic = new Statistic
            {
                AccountNumber = info.AccountNumber,
                BaseTax = info.BaseTax,
                Case = @case,
                CaseAttorney = caseAttorney,
                CaseControlNumber = @case.ControlNumber,
                CaseEventType = SuitCaseEventType.GetFor(info.CaseEventType),
                CaseLegalAssistant = caseLegalAssistant,
                CauseNumber = info.CauseNumber,
                CreateDate = info.CreateDate,
                Defendant = defendant,
                DefendantName = defendant?.Name,
                DocumentType = info.DocumentType is null ? DocumentType.None : DocumentType.GetFor(info.DocumentType),
                EventDate = info.EventDate,
                JurisdictionCode = info.JurisdictionCode,
                LetterType = info.LetterType,
                Operator = createdBy,
                PropertyAccount = propertyAccount,
// ReSharper disable once AssignNullToNotNullAttribute
                StatisticType = StatisticType.GetFor(info.StatisticType),
                Subjurisdiction = subjurisdiction,
                SubjurisdictionCode = subjurisdiction.SubjurisdictionCode,
                SuitType = @case.SuitType,
                TotalDue = info.TotalDue
            };

            return _mediator.SaveToSqlServer(statistic).ToNotification();
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Update(request.Infos);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(IList<SaveStatisticInfo> infos)
            {
                Infos = infos;
            }

            public IList<SaveStatisticInfo> Infos { get; }

            public MessagePriority Priority => MessagePriority.SaveStatistic;
        }
    }
}