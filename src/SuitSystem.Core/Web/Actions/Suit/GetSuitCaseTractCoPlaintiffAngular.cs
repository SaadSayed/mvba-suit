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
    public sealed class GetSuitCaseTractCoPlaintiffAngular : RequestHandler<GetSuitCaseTractCoPlaintiffAngular.Request, TractCoPlaintiffModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseTractCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TractCoPlaintiffModel2 Edit(TractCoPlaintiff tractCoPlaintiff)
        {
            var model = _mediator.Send(new ConvertToSuitCaseTractCoPlaintiffModel.Request(tractCoPlaintiff)).Result;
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

            var tractCoPlaintiff = _mediator.GetTractCoPlaintiff(request.TractCoPlaintiffId); // checked

            return Edit(tractCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiffModel2>
        {
            public Request(string tractCoPlaintiffId)
            {
                TractCoPlaintiffId = tractCoPlaintiffId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiff))]
            public string TractCoPlaintiffId { get; }
        }
    }
}