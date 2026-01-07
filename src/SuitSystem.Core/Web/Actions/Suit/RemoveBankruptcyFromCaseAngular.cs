using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class RemoveBankruptcyFromCaseAngular : RequestHandler<RemoveBankruptcyFromCaseAngular.Request, Alert>
    {
        public const string RemovedBankruptcyFromTheCaseSuccessMessage = "Successfully removed Bankruptcy from the Suit Case.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveBankruptcyFromCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(Case @case, BankruptcyCase bankruptcyCase)
        {
            _mediator.Send(new RemoveSuitCaseFromBankruptcyCase.Request(@case, bankruptcyCase)).Wait();
            var notification = _mediator.SaveToSqlServer(@case);
            return notification.ToAlert(RemovedBankruptcyFromTheCaseSuccessMessage);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            return Remove(@case, bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
        }
    }
}