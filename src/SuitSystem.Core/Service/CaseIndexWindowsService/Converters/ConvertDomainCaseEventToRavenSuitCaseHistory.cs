using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainCaseEventToRavenSuitCaseHistory : RequestHandler<ConvertDomainCaseEventToRavenSuitCaseHistory.Request, RavenSuitCaseHistory>
    {
        private static RavenSuitCaseHistory Convert(CaseEvent source)
        {
            return new RavenSuitCaseHistory
            {
                CaseHistoryId = source.Id,
                EventType = source.Event.Key,
                CreatedByUserId = source.CreatedBy.Id,
                CreateDate = source.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Details = source.Details,
                ReferenceId = source.ReferenceId
            };
        }

        protected override RavenSuitCaseHistory Handle(Request request)
        {
            return Convert(request.Event);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitCaseHistory>
        {
            public Request(CaseEvent @event)
            {
                Event = @event;
            }

            public CaseEvent Event { get; }
        }
    }
}