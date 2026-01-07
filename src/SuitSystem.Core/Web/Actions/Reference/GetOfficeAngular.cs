using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetOfficeAngular : RequestHandler<GetOfficeAngular.Request, OfficeAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetOfficeAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private OfficeAngularModel Edit(Office office)
        {
            var officeModel = _mediator.Send(new ConvertToOfficeAngularModel.Request(office)).Result;

            var validations = _validationService.For<Office, OfficeAngularModel>().GetValidations(officeModel);
            officeModel.Validation = new ValidationModel(validations);
            return officeModel;
        }

        protected override OfficeAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new OfficeAngularModel
                {
                    Alert = alert
                };
            }

            var office = _mediator.GetOffice(request.OfficeId); // checked

            return Edit(office);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<OfficeAngularModel>
        {
            public Request([NotNull] string officeId)
            {
                OfficeId = officeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeId)]
            public string OfficeId { get; }
        }
    }
}