using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;

using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class CreateDeleteBankruptcyPropertyAccountLastAction : RequestHandler<CreateDeleteBankruptcyPropertyAccountLastAction.Request, BankruptcyLastAction>
    {
        public static readonly string TypeCode = PropertyAccountHistoryType.Bankruptcy.Description;

        // ReSharper disable SuggestBaseTypeForParameter
        private static BankruptcyLastAction Delete(BankruptcyPropertyAccount source, User user, DateTime currentDate, string @event)
            // ReSharper restore SuggestBaseTypeForParameter
        {
            if (!(source.EnterprisePropertyAccountId is null))
            {
                return new BankruptcyLastAction
                {
                    PropertyAccountHistory = new PropertyAccountHistory
                    {
                        CreateDate = currentDate,
                        EventDate = currentDate,
                        TypeCode = TypeCode,
                        Description = @event,
                        User = user.Key
                    },
                    EnterprisePropertyAccountId = source.EnterprisePropertyAccountId,
                    SendLastAction = true,
                    BankruptcyCaseNumber = null
                };
            }

            return new BankruptcyLastAction();
        }

        protected override BankruptcyLastAction Handle(Request request)
        {
            return Delete(request.Source, request.User, request.CurrentDate, request.Event);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyLastAction>
        {
            public Request(BankruptcyPropertyAccount source, User user, DateTime currentDate, string @event)
            {
                Source = source;
                User = user;
                CurrentDate = currentDate;
                Event = @event;
            }

            public BankruptcyPropertyAccount Source { get; }
            public User User { get; }
            public DateTime CurrentDate { get; }
            public string Event { get; }
        }
    }
}