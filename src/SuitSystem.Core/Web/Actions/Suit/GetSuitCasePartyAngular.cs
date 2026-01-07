using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetSuitCasePartyAngular : RequestHandler<GetSuitCasePartyAngular.Request, SuitCasePartyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCasePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCasePartyModel Edit(Party party)
        {
            _mediator.EnqueueRequestToUpdateServiceContactInfo(party.Case);

            return _mediator.Send(new ConvertToPartyModel.Request(party)).Result;
        }

        protected override SuitCasePartyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCasePartyModel
                {
                    Alert = alert
                };
            }

            var party = _mediator.GetParty(request.PartyId); // checked

            return Edit(party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCasePartyModel>
        {
            public Request(string partyId)
            {
                PartyId = partyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Party))]
            public string PartyId { get; }
        }
    }
}