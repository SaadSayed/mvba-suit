using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GenerateCommonDefendantAddressLabelAngular : RequestHandler<GenerateCommonDefendantAddressLabelAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateCommonDefendantAddressLabelAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(string id)
        {
            var request = new GenerateMultipleCommonDefendantAddressLabelsInOneFileAngular.Request
            {
                ItemIds = new List<string>
                {
                    id
                }
            };
            return _mediator.Send(request).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Generate(request.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string Id { get; set; } = "";
        }
    }
}