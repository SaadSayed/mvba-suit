using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;

using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetSuitLastActionForCaseTractPropertyAccountDeleteEvent : RequestHandler<GetSuitLastActionForCaseTractPropertyAccountDeleteEvent.Request, SuitLastAction>
    {
        // ReSharper disable SuggestBaseTypeForParameter
        private static SuitLastAction Get(TractPropertyAccount source, User user, DateTime currentDate, string @event)
            // ReSharper restore SuggestBaseTypeForParameter
        {
            if (!(source.EnterprisePropertyAccountId is null))
            {
                return new SuitLastAction
                {
                    CaseCauseNumberForChangeDetection = source.Tract.Case.CauseNumber,
                    PropertyAccountHistory = new PropertyAccountHistory
                    {
                        CreateDate = currentDate,
                        EventDate = currentDate,
                        TypeCode = GetSuitLastActionForTractPropertyAccountEvent.TypeCode,
                        Description = @event,
                        User = user.Key
                    },
                    EnterprisePropertyAccountId = source.EnterprisePropertyAccountId,
                    SendLastAction = true,
                    CauseNumber = null,
                    JudgmentDate = null,
                    JudgmentToYear = null,
                    JudgmentFromYear = null
                };
            }

            return new SuitLastAction();
        }

        protected override SuitLastAction Handle(Request request)
        {
            return Get(request.Source, request.User, request.CurrentDate, request.Event);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitLastAction>
        {
            public Request(TractPropertyAccount source, User user, DateTime currentDate, string @event)
            {
                Source = source;
                User = user;
                CurrentDate = currentDate;
                Event = @event;
            }

            public TractPropertyAccount Source { get; }
            public User User { get; }
            public DateTime CurrentDate { get; }
            public string Event { get; }
        }
    }
}