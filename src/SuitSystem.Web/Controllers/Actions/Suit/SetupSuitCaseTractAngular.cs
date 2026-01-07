using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupSuitCaseTractAngular : RequestHandler<SetupSuitCaseTractAngular.Request, SuitCaseTractModel3>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitCaseTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseTractModel3 Setup(Case @case)
        {
            var result = _mediator.Send(new SetupSuitCaseTractModel2.Request(@case)).Result;
            var model = result.MapTo<SuitCaseTractModel3>();
            return model;
        }

        protected override SuitCaseTractModel3 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCaseTractModel3
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Setup(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel3>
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