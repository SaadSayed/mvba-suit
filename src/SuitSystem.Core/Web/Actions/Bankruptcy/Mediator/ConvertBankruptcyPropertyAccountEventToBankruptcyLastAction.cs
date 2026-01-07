using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertBankruptcyPropertyAccountEventToBankruptcyLastAction : RequestHandler<ConvertBankruptcyPropertyAccountEventToBankruptcyLastAction.Request, BankruptcyLastAction>
    {
        private static readonly string TypeCode = PropertyAccountHistoryType.Bankruptcy.Description;

        private static BankruptcyLastAction Convert(BankruptcyPropertyAccount source, BankruptcyCaseEvent caseEvent)
        {
            if (!(source.EnterprisePropertyAccountId is null))
            {
                return new BankruptcyLastAction
                {
                    EnterprisePropertyAccountId = source.EnterprisePropertyAccountId,
                    BankruptcyCaseNumber = source.GetLastActionCaseNumber(),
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
            }

            return new BankruptcyLastAction();
        }

        protected override BankruptcyLastAction Handle(Request request)
        {
            return Convert(request.Source, request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyLastAction>
        {
            public Request(BankruptcyPropertyAccount source, BankruptcyCaseEvent caseEvent)
            {
                Source = source;
                CaseEvent = caseEvent;
            }

            public BankruptcyPropertyAccount Source { get; }
            public BankruptcyCaseEvent CaseEvent { get; }
        }
    }
}