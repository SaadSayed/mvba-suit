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
    public sealed class SetupSuitCoPlaintiffAngular : RequestHandler<SetupSuitCoPlaintiffAngular.Request, SuitCoPlaintiffModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCoPlaintiffModel Setup(Case @case)
        {
            return _mediator.Send(new ConvertToSuitCaseCoPlaintiffModel.Request(@case)).Result;
        }

        protected override SuitCoPlaintiffModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitCoPlaintiffModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Setup(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCoPlaintiffModel>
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