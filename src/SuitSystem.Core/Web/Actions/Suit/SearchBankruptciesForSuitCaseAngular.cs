using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SearchBankruptciesForSuitCaseAngular : RequestHandler<SearchBankruptciesForSuitCaseAngular.Request, SuitBankruptcySearchResults>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchBankruptciesForSuitCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitBankruptcySearchResults Search(Case @case, string requestDefendantSearchTerms)
        {
            var results = new SuitBankruptcyPropertyAccounts
            {
                PropertyAccounts = _mediator.Send(new GetBankruptciesForSuitCase.Request(@case.Id, requestDefendantSearchTerms)).Result
            };

            results.ReturnResultsMessage = $"Search returned {results.PropertyAccounts.Count} results";
            results.HasBankruptciesToSelect = results.PropertyAccounts.Any(x => !x.AlreadyInSuit);
            var bankruptciesLastChecked = _mediator.CurrentDateTime();
            @case.BankruptciesLastChecked = bankruptciesLastChecked;

            var caseEvent = new CaseEvent
            {
                CreatedBy = _mediator.CurrentUser(),
                Case = @case,
                CreateDate = bankruptciesLastChecked,
                EventDate = bankruptciesLastChecked,
                Details = requestDefendantSearchTerms,
                Event = SuitCaseEventType.BankruptciesSearched
            };

            var notification = _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Result;

            return new SuitBankruptcySearchResults
            {
                SearchResults = results,
                BankruptciesLastChecked = ConvertToSuitCaseDetailsModel.GetBankruptciesLastCheckedValue(@case),
                Alert = notification.Item2.ToAlert()
            };
        }

        protected override SuitBankruptcySearchResults Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SuitBankruptcySearchResults
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Search(@case, request.DefendantSearchTerms);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitBankruptcySearchResults>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
            public string DefendantSearchTerms { get; set; }
        }
    }
}