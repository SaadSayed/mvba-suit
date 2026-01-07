using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainCitationToRavenSuitDefendantCitation : RequestHandler<ConvertDomainCitationToRavenSuitDefendantCitation.Request, RavenSuitDefendantCitation>
    {
        private static RavenSuitDefendantCitation Convert(Citation source)
        {
            return new RavenSuitDefendantCitation
            {
                CitationId = source.Id,
                DefendantId = source.Defendant.Id,
                SuitCaseId = source.Defendant.Case.Id,
                NewspaperId = source.Newspaper?.Id ?? 0,
                CitationDate = source.CitationDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Comments = source.Comments,
                SecretaryOfStateType = source.SecretaryOfStateType,
                ServiceAddress = source.ServiceAddress,
                ServiceParty = source.ServiceParty,
                ServicePartyType = source.ServicePartyType,
                ServiceType = source.ServiceType,
                FirstPublicationDate = source.FirstPublicationDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                HasBeenServed = source.HasBeenServed,
                IssueDate = source.IssueDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Outcome = source.Outcome,
                OutcomeDate = source.OutcomeDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                ReturnDate = source.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                SecondPublicationDate = source.SecondPublicationDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC()
            };
        }

        protected override RavenSuitDefendantCitation Handle(Request request)
        {
            return Convert(request.Citation);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitDefendantCitation>
        {
            public Request(Citation citation)
            {
                Citation = citation;
            }

            public Citation Citation { get; }
        }
    }
}