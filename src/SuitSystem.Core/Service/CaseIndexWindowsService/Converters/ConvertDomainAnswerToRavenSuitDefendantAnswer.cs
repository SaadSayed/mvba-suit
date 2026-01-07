using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainAnswerToRavenSuitDefendantAnswer : RequestHandler<ConvertDomainAnswerToRavenSuitDefendantAnswer.Request, RavenSuitDefendantAnswer>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainAnswerToRavenSuitDefendantAnswer(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenSuitDefendantAnswer Convert(Answer source)
        {
            var result = new RavenSuitDefendantAnswer
            {
                AnswerId = source.Id,
                AnswerDate = source.AnswerDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                DefendantIds = source.Defendants.OrderBy(x => x.Id).Select(x => x.Id).ToArray(),
                AdLitemAppointmentDate = source.AdLitemAppointmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                AnswerType = source.AnswerType
            };
            if (!(source.Attorney is null))
            {
                result.Attorney = _mediator.Send(new TryConvertDomainNonMvbaAttorneyToRavenNonMvbaAttorney.Request(source.Attorney)).Result;
                if (!(result.Attorney is null))
                {
                    result.Attorney.EFileTexasServiceContactLastUpdated = result.Attorney.EFileTexasServiceContactLastUpdated.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                }
            }

            return result;
        }

        protected override RavenSuitDefendantAnswer Handle(Request request)
        {
            return Convert(request.Answer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitDefendantAnswer>
        {
            public Request(Answer answer)
            {
                Answer = answer;
            }

            public Answer Answer { get; }
        }
    }
}