using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetCoPlaintiffTypeAngular : RequestHandler<GetCoPlaintiffTypeAngular.Request, CoPlaintiffTypeAngularModel>
    {
        private readonly IMediator _mediator;

        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCoPlaintiffTypeAngular(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private CoPlaintiffTypeAngularModel Edit(CoPlaintiffType coPlaintiffType)
        {
            var coPlaintiffTypeModel = new CoPlaintiffTypeAngularModel
            {
                Id = coPlaintiffType.Id.ToString(),
                Name = coPlaintiffType.Name
            };
            var validations = _validationService.For<CoPlaintiffType, CoPlaintiffTypeAngularModel>().GetValidations(coPlaintiffTypeModel);
            coPlaintiffTypeModel.Validation = new ValidationModel(validations);

            return coPlaintiffTypeModel;
        }

        protected override CoPlaintiffTypeAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CoPlaintiffTypeAngularModel
                {
                    Alert = alert
                };
            }

            var coPlaintiffType = _mediator.GetCoPlaintiffType(request.CoPlaintiffTypeId); // checked

            return Edit(coPlaintiffType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffTypeAngularModel>
        {
            public Request([NotNull] string coPlaintiffTypeId)
            {
                CoPlaintiffTypeId = coPlaintiffTypeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CoPlaintiffType))]
            public string CoPlaintiffTypeId { get; }
        }
    }
}