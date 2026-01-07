using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetSuitCaseCoPlaintiffAngular : RequestHandler<GetSuitCaseCoPlaintiffAngular.Request, SuitCoPlaintiffModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCoPlaintiffModel Edit(Party suitCoPlaintiff)
        {
            var model = _mediator.Send(new ConvertToSuitCaseCoPlaintiffModel.Request(suitCoPlaintiff)).Result;
            return model;
        }

        protected override SuitCoPlaintiffModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCoPlaintiffModel
                {
                    Alert = alert
                };
            }

            var suitCoPlaintiff = _mediator.GetParty(request.SuitCoPlaintiffId); // checked
            if (suitCoPlaintiff.PartyType != SuitCaseEntityType.CoPlaintiff)
            {
                return new SuitCoPlaintiffModel
                {
                    Alert = Alert.Failure("Party " + request.SuitCoPlaintiffId + " is not a " + SuitCaseEntityType.CoPlaintiff.Description)
                };
            }

            return Edit(suitCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCoPlaintiffModel>
        {
            public Request(string suitCoPlaintiffId)
            {
                SuitCoPlaintiffId = suitCoPlaintiffId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Party))]
            public string SuitCoPlaintiffId { get; }
        }
    }
}