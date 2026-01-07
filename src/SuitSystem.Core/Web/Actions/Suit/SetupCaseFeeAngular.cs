using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupCaseFeeAngular : RequestHandler<SetupCaseFeeAngular.Request, CaseFeeModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupCaseFeeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseFeeModel New(Case @case)
        {
            return _mediator.Send(new ConvertToSuitCaseFeeModel.Request(@case)).Result;
        }

        protected override CaseFeeModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CaseFeeModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return New(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseFeeModel>
        {
            public Request(string caseId)
            {
                CaseId = caseId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; }
        }
    }
}