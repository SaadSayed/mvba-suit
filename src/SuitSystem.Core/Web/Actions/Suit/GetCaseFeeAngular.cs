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
    public sealed class GetCaseFeeAngular : RequestHandler<GetCaseFeeAngular.Request, CaseFeeModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseFeeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseFeeModel Edit(CaseFee caseFee)
        {
            return _mediator.Send(new ConvertToSuitCaseFeeModel.Request(caseFee)).Result;
        }

        protected override CaseFeeModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CaseFeeModel
                {
                    Alert = alert
                };
            }

            var caseFee = _mediator.GetCaseFee(request.CaseFeeId); // checked

            return Edit(caseFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseFeeModel>
        {
            public Request([NotNull] string caseFeeId)
            {
                CaseFeeId = caseFeeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CaseFee))]
            public string CaseFeeId { get; }
        }
    }
}