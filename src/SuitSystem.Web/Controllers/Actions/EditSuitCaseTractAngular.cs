using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Web.Controllers.Actions.Suit;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class EditSuitCaseTractAngular : RequestHandler<EditSuitCaseTractAngular.Request, SuitCaseTractModel3>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EditSuitCaseTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseTractModel3 Edit(Tract tract)
        {
            var model = _mediator.Send(new ConvertToSuitCaseTractModel3.Request(tract)).Result;
            return model;
        }

        protected override SuitCaseTractModel3 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseTractModel3
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Edit(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel3>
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