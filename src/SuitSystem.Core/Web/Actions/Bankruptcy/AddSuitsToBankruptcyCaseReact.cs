using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class AddSuitsToBankruptcyCaseReact : RequestHandler<AddSuitsToBankruptcyCaseReact.Request, Alert>
    {
        private const string AddedSuitsToTheBankruptcyMessage = "Successfully added Suits to the Bankruptcy";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSuitsToBankruptcyCaseReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Add(BankruptcyCase bankruptcyCase, IList<Case> cases)
        {
            cases.ForEach(x => _mediator.Send(new AddSuitToBankruptcy.Request(x, bankruptcyCase)).Wait());
            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            return notification.ToAlert(AddedSuitsToTheBankruptcyMessage);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            var cases = new List<Case>();
            foreach (var id in request.CaseIds)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                cases.Add(@case);
            }
            return Add(bankruptcyCase, cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Case))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> CaseIds { get; set; } = new List<string>();
        }
    }
}