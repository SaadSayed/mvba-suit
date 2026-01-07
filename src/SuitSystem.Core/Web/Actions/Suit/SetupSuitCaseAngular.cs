using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupSuitCaseAngular : RequestHandler<SetupSuitCaseAngular.Request, SuitCaseEditModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitCaseAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private SuitCaseEditModel Convert([CanBeNull] SuitType suitType)
        {
            var courtType = CourtType.GetDefault();
            var model = new SuitCaseEditModel
            {
                SuitType = _mediator.Send(new GetSuitTypesRadioButtonList.Request(suitType)).Result,
                County = _mediator.Send(new GetCountiesDropDownList.Request()).Result,
                CourtType = _mediator.Send(new GetCourtTypesDropDownList.Request(courtType)).Result,
                LegalAssistant = _mediator.Send(new GetActiveSuitLegalAssistantsDropDownList.Request()).Result
            };
            var validations = _validationService.For<Case, SuitCaseEditModel>().GetValidations(model);
            validations = validations.Where(x => x.Property != nameof(Case.ControlNumber)).ToList();
            model.Validation = new ValidationModel(validations);

            return model;
        }

        protected override SuitCaseEditModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseEditModel
                {
                    Alert = alert
                };
            }

            SuitType suitType = null;
            if (!string.IsNullOrEmpty(request.SuitType))
            {
                suitType = SuitType.GetFor(request.SuitType);
            }
            return Convert(suitType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseEditModel>
        {
            public Request(string suitType)
            {
                SuitType = suitType;
            }

            [TsNull, CanBeNull, ValidationType(typeof(SuitType))]
            public string SuitType { get; }
        }
    }
}