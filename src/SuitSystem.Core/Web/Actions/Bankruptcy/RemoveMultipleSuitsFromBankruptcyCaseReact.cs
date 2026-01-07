using System.Collections.Generic;
using System.Linq;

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
    public sealed class RemoveMultipleSuitsFromBankruptcyCaseReact : RequestHandler<RemoveMultipleSuitsFromBankruptcyCaseReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveMultipleSuitsFromBankruptcyCaseReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(BankruptcyCase bankruptcyCase, IList<Case> cases)
        {
            for (var index = 0; index < cases.Count; index++)
            {
                var @case = cases[index];
                _mediator.Send(new RemoveSuitCaseFromBankruptcyCase.Request(@case, bankruptcyCase)).Wait();
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            return notification.ToAlert("Successfully removed Suits from the Bankruptcy Case.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            var cases = request.CaseIds.Select(x=> _mediator.GetSuitCase(x)).ToList(); // checked

            return Remove(bankruptcyCase, cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";

            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case))]
            public IList<string> CaseIds { get; set; } = new List<string>();
        }
    }
}