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
    public sealed class GetBankruptcyTractsMergeViewAngular : RequestHandler<GetBankruptcyTractsMergeViewAngular.Request, MergeTractsListAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyTractsMergeViewAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static MergeTractsListAngularModel Edit(BankruptcyCase bankruptcyCase)
        {
            var items = bankruptcyCase.ActiveTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(GetTractListItemModel)
                .ToList();
            return new MergeTractsListAngularModel(items)
            {
                IsBankruptcy = true
            };
        }

        private static TractListItemAngularModel GetTractListItemModel(BankruptcyPropertyAccount x)
        {
            return new TractListItemAngularModel
            {
                Id = x.Id.ToString(),
                TractId = x.BankruptcyTract.Id,
                TractNumber = x.BankruptcyTract.DisplayOrderNumber,
                AccountNumber = x.AccountNumber,
                LegalDescription = x.LegalDescription,
                Jurisdiction = x.Jurisdiction.ContractSortName
            };
        }

        protected override MergeTractsListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MergeTractsListAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            return Edit(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MergeTractsListAngularModel>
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