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
    public sealed class SearchSuitsForBankruptcyCaseReact : RequestHandler<SearchSuitsForBankruptcyCaseReact.Request, ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchSuitsForBankruptcyCaseReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel> Search(BankruptcyCase bankruptcyCase, [CanBeNull] string requestDebtorSearchTerms)
        {
            var propertyAccounts = _mediator.Send(new GetSuitsForBankruptcy.Request(bankruptcyCase.Id, requestDebtorSearchTerms)).Result;
            var propertyAccountsMapped = propertyAccounts.Select(x => new PropertyAccountInSuitsForBankruptcyReactModel
                {
                    AlreadyInBankruptcy = x.AlreadyInBankruptcy,
                    CaseId = x.CaseId.ToString(),
                    CaseNumber = x.CaseNumber,
                    CaseStatus = x.CaseStatus,
                    Defendants = x.Defendants,
                    PropertyAccountDetails = x.PropertyAccountDetails
                })
                .ToList();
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
            return new ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel>(propertyAccountsMapped, alert);
        }

        protected override ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel>
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Search(bankruptcyCase, request.DebtorSearchTerms);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull]
            public string DebtorSearchTerms { get; set; }
        }
    }
}