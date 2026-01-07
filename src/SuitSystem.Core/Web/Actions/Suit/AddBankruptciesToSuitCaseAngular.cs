using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class AddBankruptciesToSuitCaseAngular : RequestHandler<AddBankruptciesToSuitCaseAngular.Request, Alert>
    {
        public const string AddedBankruptcyToTheCaseSuccessMessage = "Successfully added Bankruptcies to the Case";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddBankruptciesToSuitCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Add(Case @case, List<BankruptcyCase> bankruptcyCases)
        {
            var notification = Notification.Empty;
            foreach (var bankruptcyCase in bankruptcyCases)
            {
                _mediator.Send(new AddBankruptcyCaseToSuitCase.Request(@case, bankruptcyCase)).Wait();
                var result = _mediator.SaveToSqlServer(@case);
                if (!result.IsSuccess())
                {
                    notification.Add(result.ToNotification());
                }
            }

            return notification.ToAlert(AddedBankruptcyToTheCaseSuccessMessage);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var @case = _mediator.GetSuitCase(request.Id); // checked
            
            var bankruptcyCases = new List<BankruptcyCase>();
            foreach (var id in request.BankruptcyCaseIds)
            {
                var bankruptcyCase = _mediator.GetBankruptcyCase(id); // checked
                bankruptcyCases.Add(bankruptcyCase);
            }
            return Add(@case, bankruptcyCases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyCase)), ValidationFieldLabel("Bankruptcy Case")]
            public IList<string> BankruptcyCaseIds { get; set; } = new List<string>();
        }
    }
}