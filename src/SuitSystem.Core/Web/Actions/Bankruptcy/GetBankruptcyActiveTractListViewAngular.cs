using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyActiveTractListViewAngular : RequestHandler<GetBankruptcyActiveTractListViewAngular.Request, ListModel<TractListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyActiveTractListViewAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ListModel<TractListItemAngularModel> Edit(BankruptcyCase bankruptcyCase)
        {

            var items = bankruptcyCase.ActiveTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetTractListItemModel)
                .ToList();
            return new ListModel<TractListItemAngularModel>(items);
        }

        private static TractListItemAngularModel GetTractListItemModel(BankruptcyTract x)
        {
            return new TractListItemAngularModel
            {
                Id = x.Id.ToString(),
                CaseId = x.BankruptcyCase.Id,
                TractNumber = x.DisplayOrderNumber,
                AccountNumber = x.AccountNumber,
                LegalDescription = x.LegalDescription
            };
        }

        protected override ListModel<TractListItemAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<TractListItemAngularModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.CaseId);  // checked
            return Edit(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<TractListItemAngularModel>>
        {
            public Request(string caseId)
            {
                CaseId = caseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string CaseId { get; }
        }
    }
}