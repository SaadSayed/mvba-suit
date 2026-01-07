using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReferenceFirmEditModel : RequestHandler<ConvertToReferenceFirmEditModel.Request, FirmModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToReferenceFirmEditModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private FirmModel Convert(RavenReferenceFirm source)
        {
            var model = GetBaseModel(source);

            if (!(source is null))
            {
                model.Name = source.Name;
                model.Inactive = source.Inactive;
                model.Locations = GetLocations(source.ControlNumber).ToList();
            }

            return model;
        }

        private IEnumerable<ReferenceFirmLocationListItemModel> GetLocations(string firmControlNumber)
        {
            var locations = _mediator.Send(new GetReferenceFirmLocations.Request(firmControlNumber)).Result;
            return locations.Select(x =>
            {
                var location = _mediator.Send(new ConvertToReferenceFirmLocationEditModel.Request(x)).Result;
                return new ReferenceFirmLocationListItemModel
                {
                    ControlNumber = x.ControlNumber,
                    ReferenceFirmControlNumber = firmControlNumber,
                    LocationName = location.LocationName,
                    Address = location.Address,
                    DisplayAddress = x.Address.ToInlineAddress(),
                    Phone = location.Phone,
                    DisplayPhone = x.MainPhoneNumber?.ToString(),
                    Fax = location.Fax,
                    DisplayFax = x.FaxNumber?.ToString()
                };
            });
        }

        private FirmModel Create()
        {
            var model = GetBaseModel(new RavenReferenceFirm());
            return model;
        }

        private FirmModel GetBaseModel(RavenReferenceFirm firm)
        {
            var model = new FirmModel
            {
                ControlNumber = firm.ControlNumber,
                Inactive = false,
                AddLocation = _mediator.Send(new ConvertToReferenceFirmLocationEditModel.Request(firm)).Result
            };

            var validations = _validationService.For<RavenReferenceFirm, FirmModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

            return model;
        }

        protected override FirmModel Handle(Request request)
        {
            return !(request.Firm is null)
                ? Convert(request.Firm)
                : Create();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FirmModel>
        {
            public Request()
            {
            }

            public Request(RavenReferenceFirm firm)
            {
                Firm = firm;
            }

            public RavenReferenceFirm Firm { get; }
        }
    }
}