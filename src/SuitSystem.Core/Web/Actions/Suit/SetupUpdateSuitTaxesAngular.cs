using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupUpdateSuitTaxesAngular : RequestHandler<SetupUpdateSuitTaxesAngular.Request, CasePropertyAccountTaxUpdateAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupUpdateSuitTaxesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CasePropertyAccountTaxUpdateAngularModel Edit(Case @case)
        {
            return _mediator.Send(new GetSuitCaseCurrentTaxes.Request(@case)).Result;
        }

        protected override CasePropertyAccountTaxUpdateAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CasePropertyAccountTaxUpdateAngularModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CasePropertyAccountTaxUpdateAngularModel>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}