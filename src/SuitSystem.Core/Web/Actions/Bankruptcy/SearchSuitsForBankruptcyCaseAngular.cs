using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SearchSuitsForBankruptcyCaseAngular : RequestHandler<SearchSuitsForBankruptcyCaseAngular.Request, BankruptcySuitSearchResults>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchSuitsForBankruptcyCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcySuitSearchResults Search(BankruptcyCase bankruptcyCase, string requestDebtorSearchTerms)
        {
            var results = new BankruptcySuitPropertyAccounts
            {
                PropertyAccounts = _mediator.Send(new GetSuitsForBankruptcy.Request(bankruptcyCase.Id, requestDebtorSearchTerms)).Result
            };
            results.ReturnResultsMessage = $"Search returned {results.PropertyAccounts.Count} results";
            results.HasSuitsToSelect = results.PropertyAccounts.Any(x => !x.AlreadyInBankruptcy);
            var suitsLastChecked = _mediator.CurrentDateTime();
            bankruptcyCase.SuitsLastChecked = suitsLastChecked;
            _mediator.SaveToSqlServer(bankruptcyCase);

            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreatedBy = _mediator.CurrentUser(),
                EventDate = suitsLastChecked,
                CreateDate = suitsLastChecked,
                BankruptcyCase = bankruptcyCase,
                Event = BankruptcyCaseEventType.SuitsSearched,
                Document = DocumentType.None,
                Details = requestDebtorSearchTerms,
                ReferenceId = null
            };
            bankruptcyCase.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            var alert = _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            return new BankruptcySuitSearchResults
            {
                SearchResults = results,
                SuitsLastChecked = ConvertToBankruptcyCaseReactModel.GetSuitsLastCheckedValue(bankruptcyCase),
                Alert = alert
            };
        }

        protected override BankruptcySuitSearchResults Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcySuitSearchResults
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Search(bankruptcyCase, request.DebtorSearchTerms);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcySuitSearchResults>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull]
            public string DebtorSearchTerms { get; set; }
        }
    }
}