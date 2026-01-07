using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateUSAttorneyAddressLabelAngular : RequestHandler<GenerateUSAttorneyAddressLabelAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateUSAttorneyAddressLabelAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return _mediator.Send(new GenerateMultipleUSAttorneyAddressLabelsInOneFileAngular.Request { ItemIds = new List<string> { request.Id } }).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(USAttorney))]
            public string Id { get; set; } = "";
        }
    }
}