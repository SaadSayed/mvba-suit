using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyTractsMergeViewReact : RequestHandler<GetBankruptcyTractsMergeViewReact.Request, Tuple<IList<TractPropertyAccountListItemReactModel>,Alert>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyTractsMergeViewReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static IList<TractPropertyAccountListItemReactModel> Edit(BankruptcyCase bankruptcyCase)
        {
            var items = bankruptcyCase.ActiveTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(GetTractListItemModel)
                .ToList();
            return items;
        }

        private static TractPropertyAccountListItemReactModel GetTractListItemModel(BankruptcyPropertyAccount x)
        {
            return new TractPropertyAccountListItemReactModel
            {
                Id = x.Id.ToString(),
                TractId = x.BankruptcyTract.Id.ToString(),
                TractDisplayOrderNumber = x.BankruptcyTract.DisplayOrderNumber.ToString(),
                AccountNumber = x.AccountNumber,
                PropertyDescription = x.LegalDescription ?? "",
                Jurisdiction = new KeyAndDescriptionReactModel(x.Jurisdiction)
            };
        }

        protected override Tuple<IList<TractPropertyAccountListItemReactModel>, Alert> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(Edit(bankruptcyCase), Alert.Empty());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}