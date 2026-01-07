using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeactivateSuitCaseTractAngular : RequestHandler<DeactivateSuitCaseTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateSuitCaseTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(int tractId)
        {
            return _mediator.Send(new DeactivateMultipleSuitCaseTracts.Request(new List<int> { tractId })).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tract = _mediator.GetTract(request.Id); // checked

            return Deactivate(tract.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string Id { get; set; } = "";
        }
    }
}