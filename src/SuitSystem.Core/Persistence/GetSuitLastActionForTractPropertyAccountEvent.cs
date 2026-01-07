using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetSuitLastActionForTractPropertyAccountEvent : RequestHandler<GetSuitLastActionForTractPropertyAccountEvent.Request, SuitLastAction>
    {
        public static readonly string TypeCode = PropertyAccountHistoryType.Suit.Description;

        private static SuitLastAction Get(TractPropertyAccount source, CaseEvent caseEvent)
        {
            if (!(source.EnterprisePropertyAccountId is null))
            {
                var suitLastAction = new SuitLastAction
                {
                    CaseCauseNumberForChangeDetection = source.Tract.Case.CauseNumber,
                    CauseNumber = source.GetLastActionCauseNumber(),
                    JudgmentDate = source.GetLastActionJudgmentDate(),
                    JudgmentFromYear = source.JudgmentFromYear(),
                    JudgmentToYear = source.JudgmentToYear(),
                    EnterprisePropertyAccountId = source.EnterprisePropertyAccountId,
                    SendLastAction = true,
                    PropertyAccountHistory = !(caseEvent is null)
                        ? new PropertyAccountHistory
                        {
                            CreateDate = caseEvent.CreateDate,
                            EventDate = caseEvent.EventDate,
                            TypeCode = TypeCode,
                            Description = caseEvent.LastActionMessage,
                            User = caseEvent.CreatedBy.Key
                        }
                        : new PropertyAccountHistory()
                };

                return suitLastAction;
            }

            return new SuitLastAction();
        }

        protected override SuitLastAction Handle(Request request)
        {
            return Get(request.Source, request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitLastAction>
        {
            public Request(TractPropertyAccount source, CaseEvent caseEvent)
            {
                Source = source;
                CaseEvent = caseEvent;
            }

            public TractPropertyAccount Source { get; }
            public CaseEvent CaseEvent { get; }
        }
    }
}