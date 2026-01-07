using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class RemoveSuitFromBankruptcyCaseAngular : RequestHandler<RemoveSuitFromBankruptcyCaseAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveSuitFromBankruptcyCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(BankruptcyCase bankruptcyCase, Case @case)
        {

            _mediator.Send(new RemoveSuitCaseFromBankruptcyCase.Request(@case, bankruptcyCase)).Wait();
            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            return notification.ToAlert("Successfully removed Suit from the Bankruptcy Case.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Remove(bankruptcyCase, @case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";

            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
        }
    }
}