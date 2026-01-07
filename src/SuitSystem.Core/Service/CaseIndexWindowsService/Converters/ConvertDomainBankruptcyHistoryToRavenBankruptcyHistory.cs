using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyHistoryToRavenBankruptcyHistory : RequestHandler<ConvertDomainBankruptcyHistoryToRavenBankruptcyHistory.Request, RavenBankruptcyCaseHistory>
    {
        private static RavenBankruptcyCaseHistory Convert(BankruptcyCaseEvent source)
        {
            return new RavenBankruptcyCaseHistory
            {
                CaseHistoryId = source.Id,
                EventType = source.Event.Key,
                EventDate = source.EventDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Document = source.Document.Key,
                CreatedByUser = source.CreatedBy.LoginName,
                CreateDate = source.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Details = source.Details,
                ReferenceId = source.ReferenceId
            };
        }

        protected override RavenBankruptcyCaseHistory Handle(Request request)
        {
            return Convert(request.Event);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyCaseHistory>
        {
            public Request(BankruptcyCaseEvent @event)
            {
                Event = @event;
            }

            public BankruptcyCaseEvent Event { get; }
        }
    }
}