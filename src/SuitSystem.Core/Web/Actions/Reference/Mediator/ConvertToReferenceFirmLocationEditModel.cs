using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReferenceFirmLocationEditModel : RequestHandler<ConvertToReferenceFirmLocationEditModel.Request, ReferenceFirmLocationEditModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToReferenceFirmLocationEditModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private ReferenceFirmLocationEditModel Convert(RavenReferenceFirmLocation source)
        {
            var model = GetBaseModel(source, source.ReferenceFirmControlNumber);
            model.LocationName = source.LocationName;
            model.Inactive = source.Inactive;
            model.Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(source.Address)).Result;
            model.Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.MainPhoneNumber)).Result;
            model.Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.FaxNumber)).Result;

            return model;
        }

        private ReferenceFirmLocationEditModel Create(RavenReferenceFirm firm)
        {
            var model = GetBaseModel(new RavenReferenceFirmLocation(), firm.ControlNumber);
            return model;
        }

        private ReferenceFirmLocationEditModel GetBaseModel(RavenReferenceFirmLocation firmLocation, string firmControlNumber)
        {
            var model = new ReferenceFirmLocationEditModel
            {
                ControlNumber = firmLocation.ControlNumber,
                ReferenceFirmControlNumber = firmControlNumber,
                Inactive = false,
                Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(new RavenUsAddress())).Result
            };

            var validations = _validationService.For<RavenReferenceFirmLocation, ReferenceFirmLocationEditModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

            return model;
        }

        protected override ReferenceFirmLocationEditModel Handle(Request request)
        {
            return !(request.FirmLocation is null)
                ? Convert(request.FirmLocation)
                : Create(request.Firm);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReferenceFirmLocationEditModel>
        {
            public Request(RavenReferenceFirmLocation firmLocation)
            {
                FirmLocation = firmLocation;
            }

            public Request(RavenReferenceFirm firm)
            {
                Firm = firm;
            }

            public RavenReferenceFirmLocation FirmLocation { get; }
            public RavenReferenceFirm Firm { get; set; }
        }
    }
}