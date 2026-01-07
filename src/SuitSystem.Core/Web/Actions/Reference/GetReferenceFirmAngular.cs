using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetReferenceFirmAngular : RequestHandler<GetReferenceFirmAngular.Request, FirmModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetReferenceFirmAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FirmModel Edit(RavenControlNumber controlNumber)
        {
            var firm = _mediator.TryGetReferenceFirm(controlNumber);
            var model = _mediator.Send(new ConvertToReferenceFirmEditModel.Request(firm)).Result;
            return model;
        }

        protected override FirmModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new FirmModel
                {
                    Alert = alert
                };
            }
            return Edit(request.ControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FirmModel>
        {
            public Request(RavenControlNumber controlNumber)
            {
                ControlNumber = controlNumber;
            }

            [TsNotNull, NotNull]
            public RavenControlNumber ControlNumber { get; }
        }
    }
}