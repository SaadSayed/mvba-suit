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
    public sealed class GetSuitCaseAngular : RequestHandler<GetSuitCaseAngular.Request, SuitCaseEditModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseEditModel Edit(Case @case)
        {
            return _mediator.Send(new ConvertToSuitCaseEditModel.Request(@case)).Result;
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

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseEditModel>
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