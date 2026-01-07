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
    public sealed class SetupSuitCaseTractCoPlaintiffAngular : RequestHandler<SetupSuitCaseTractCoPlaintiffAngular.Request, TractCoPlaintiffModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitCaseTractCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TractCoPlaintiffModel2 New(Tract tract)
        {
            var model = _mediator.Send(new ConvertToSuitCaseTractCoPlaintiffModel.Request(tract)).Result;
            return model;
        }

        protected override TractCoPlaintiffModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new TractCoPlaintiffModel2
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return New(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiffModel2>
        {
            public Request(string tractId)
            {
                TractId = tractId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; }
        }
    }
}