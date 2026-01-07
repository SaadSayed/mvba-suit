using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateReferenceFirmAttorneyAngular : RequestHandler<UpdateReferenceFirmAttorneyAngular.Request, AngularResponseModel<FirmAttorneyAngularModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateReferenceFirmAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<FirmAttorneyAngularModel> Save(IHavePopulateRavenReferenceFirmAttorneyFields request)
        {
            if (string.IsNullOrEmpty(request.Name))
            {
                return new AngularResponseModel<FirmAttorneyAngularModel>(null, Alert.Failure("Attorney Name cannot be empty"));
            }

            var firmAttorney = _mediator.TryGetReferenceFirmAttorney(request.BarNumber);

            var populateAlert = _mediator.Send(new PopulateRavenReferenceFirmAttorney.Request(firmAttorney, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<FirmAttorneyAngularModel>(null, populateAlert);
            }

            var notification = _mediator.Send(new SaveRavenReferenceFirmAttorney.Request(firmAttorney)).Result;
            var model = _mediator.Send(new ConvertToFirmAttorneyModel.Request(firmAttorney)).Result;
            var alert = notification.ToAlert();
            return new AngularResponseModel<FirmAttorneyAngularModel>(model, alert);
        }

        protected override AngularResponseModel<FirmAttorneyAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<FirmAttorneyAngularModel>(null, alert);
            }
            return Save(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<FirmAttorneyAngularModel>>, IHavePopulateRavenReferenceFirmAttorneyFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNotNull]
            public string BarNumber { get; set; } = "";
            [TsNotNull]
            public string EmailAddress { get; set; } = "";
            public bool Inactive { get; set; }
            public string SelectedFirmLocation { get; set; }
        }
    }
}