using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class MarkUncertainAttorneyAsValidReact : RequestHandler<MarkUncertainAttorneyAsValidReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkUncertainAttorneyAsValidReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Mark(BankruptcyAttorney bankruptcyAttorney)
        {
            bankruptcyAttorney.ParticipantTypeIsUncertain = false;
            _mediator.SaveToSqlServer(bankruptcyAttorney);

            return Alert.Success("Attorney was marked as valid.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(request.BankruptcyAttorneyId); // checked

            return Mark(bankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyAttorney))]
            public string BankruptcyAttorneyId { get; }
        }
    }
}