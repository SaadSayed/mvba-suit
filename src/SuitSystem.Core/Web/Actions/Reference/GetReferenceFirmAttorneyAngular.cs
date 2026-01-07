using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetReferenceFirmAttorneyAngular : RequestHandler<GetReferenceFirmAttorneyAngular.Request, FirmAttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetReferenceFirmAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FirmAttorneyAngularModel Edit(string barNumber)
        {
            var firmAttorney = _mediator.TryGetReferenceFirmAttorney(barNumber);
            var model = _mediator.Send(new ConvertToFirmAttorneyModel.Request(firmAttorney)).Result;
            return model;
        }

        protected override FirmAttorneyAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new FirmAttorneyAngularModel
                {
                    Alert = alert
                };
            }
            return Edit(request.BarNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FirmAttorneyAngularModel>
        {
            public Request(string barNumber)
            {
                BarNumber = barNumber;
            }

            [TsNotNull, NotNull]
            public string BarNumber { get; }
        }
    }
}