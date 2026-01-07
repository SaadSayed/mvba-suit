using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListLocationsForFirmAngular : RequestHandler<ListLocationsForFirmAngular.Request, FirmAttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListLocationsForFirmAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FirmAttorneyAngularModel Edit(string firmControlNumber)
        {
            var locations = _mediator.Send(new GetReferenceFirmLocations.Request(firmControlNumber)).Result;
            return new FirmAttorneyAngularModel
            {
                FirmLocation = new DropDownListModel
                {
                    Values = locations.Select(x => new KeyValue(x.ControlNumber, x.LocationName)).ToList()
                }
            };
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
            return Edit(request.FirmControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FirmAttorneyAngularModel>
        {
            public Request(string firmControlNumber)
            {
                FirmControlNumber = firmControlNumber;
            }

            [TsNotNull, NotNull]
            public string FirmControlNumber { get; }
        }
    }
}