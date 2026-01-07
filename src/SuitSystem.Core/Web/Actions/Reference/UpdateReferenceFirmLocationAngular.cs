using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateReferenceFirmLocationAngular : RequestHandler<UpdateReferenceFirmLocationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateReferenceFirmLocationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(IHavePopulateReferenceFirmLocationFields request, RavenReferenceFirmLocation referenceFirmLocation)
        {
            var populateAlert = _mediator.Send(new PopulateRavenReferenceFirmLocation.Request(request, referenceFirmLocation)).Result;
            if (!populateAlert.IsSuccess())
            {
                return populateAlert;
            }

            var notification = _mediator.Send(new SaveRavenReferenceFirmLocation.Request(referenceFirmLocation)).Result;
            return notification.ToAlert();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var referenceFirmLocation = _mediator.TryGetReferenceFirmLocation(request.ControlNumber);
            if (referenceFirmLocation is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenReferenceFirmLocation>(request.ControlNumber);
            }
            return Save(request, referenceFirmLocation);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHavePopulateReferenceFirmLocationFields
        {
            [TsNotNull]
            public RequestUsAddressModel Address { get; set; } = new RequestUsAddressModel();
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            public string ControlNumber { get; set; }
            public bool Inactive { get; set; }
            [TsNotNull]
            public string LocationName { get; set; } = "";
            [TsNotNull]
            public string ReferenceFirmControlNumber { get; set; } = "";
        }
    }
}