using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateReferenceFirmAttorneyAngular : RequestHandler<CreateReferenceFirmAttorneyAngular.Request, AngularResponseModel<FirmAttorneyAngularModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public CreateReferenceFirmAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<FirmAttorneyAngularModel> Save(IHavePopulateRavenReferenceFirmAttorneyFields request)
        {
            if (string.IsNullOrEmpty(request.Name))
            {
                return new AngularResponseModel<FirmAttorneyAngularModel>
                {
                    Alert = Alert.Failure("Attorney Name cannot be empty.")
                };
            }

            if (string.IsNullOrEmpty(request.BarNumber))
            {
                return new AngularResponseModel<FirmAttorneyAngularModel>
                {
                    Alert = Alert.Failure("Bar Number cannot be empty.")
                };
            }

            var firmAttorney = new RavenReferenceFirmAttorney { Inactive = true };
            var populateAlert = _mediator.Send(new PopulateRavenReferenceFirmAttorney.Request(firmAttorney, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<FirmAttorneyAngularModel>(null, populateAlert);
            }

            if (string.IsNullOrEmpty(firmAttorney.BarNumber))
            {
                // can't change it once set b/c it is the key
                firmAttorney.BarNumber = request.BarNumber;
            }

            var notification = _mediator.Send(new SaveRavenReferenceFirmAttorney.Request(firmAttorney)).Result;
            var model = _mediator.Send(new ConvertToFirmAttorneyModel.Request(firmAttorney)).Result;
            return new AngularResponseModel<FirmAttorneyAngularModel>(model, notification.ToAlert());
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

    public interface IHavePopulateRavenReferenceFirmAttorneyFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string BarNumber { get; set; }
        [NotNull, ValidationType(FieldValidationType.Email)]
        string EmailAddress { get; set; }
        bool Inactive { get; set; }
        string SelectedFirmLocation { get; set; }
    }
}