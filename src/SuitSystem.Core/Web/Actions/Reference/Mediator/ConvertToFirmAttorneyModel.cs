using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToFirmAttorneyModel : RequestHandler<ConvertToFirmAttorneyModel.Request, FirmAttorneyAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToFirmAttorneyModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private FirmAttorneyAngularModel Convert(RavenReferenceFirmAttorney source)
        {
            var model = GetBaseModel();

            if (!(source is null))
            {
                model.Name = source.Name;
                model.BarNumber = source.BarNumber;
                model.EmailAddress = source.EmailAddress;
                // This implementation is based on the assumption that each attorney has one location
                var firmLocation = _mediator.TryGetReferenceFirmLocation(new RavenControlNumber(source.Locations[0]));
                if (!(firmLocation is null))
                {
                    model.SelectedFirm = firmLocation.ReferenceFirmControlNumber;
                    model.SelectedFirmLocation = firmLocation.ControlNumber;
                }

                model.Inactive = source.Inactive;
            }

            return model;
        }

        private FirmAttorneyAngularModel Create()
        {
            var model = GetBaseModel();
            return model;
        }

        private FirmAttorneyAngularModel GetBaseModel()
        {
            var firms = _mediator.GetAllReferenceFirms();
            var model = new FirmAttorneyAngularModel
            {
                Firm = new DropDownListModel
                {
                    Values = firms.Select(x => new KeyValue(x.ControlNumber, x.Name)).ToList()
                },
                Inactive = false,
            };

            var validations = _validationService.For<RavenReferenceFirmAttorney, FirmAttorneyAngularModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);

            return model;
        }

        protected override FirmAttorneyAngularModel Handle(Request request)
        {
            return !(request.FirmAttorney is null)
                ? Convert(request.FirmAttorney)
                : Create();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FirmAttorneyAngularModel>
        {
            public Request(RavenReferenceFirmAttorney firmAttorney)
            {
                FirmAttorney = firmAttorney;
            }

            public RavenReferenceFirmAttorney FirmAttorney { get; }
        }
    }
}