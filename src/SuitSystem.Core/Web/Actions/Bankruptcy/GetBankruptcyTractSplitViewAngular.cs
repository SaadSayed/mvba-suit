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
    public sealed class GetBankruptcyTractSplitViewAngular : RequestHandler<GetBankruptcyTractSplitViewAngular.Request, SplitTractListAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyTractSplitViewAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SplitTractListAngularModel Edit(BankruptcyTract bankruptcyTract)
        {
            var items = bankruptcyTract.BankruptcyPropertyAccounts
                .Select(GetTractPropertyAccountListItemModel)
                .ToList();
            var splitTractListModel = new SplitTractListAngularModel(items)
            {
                TractNumber = bankruptcyTract.DisplayOrderNumber,
                AccountNumber = bankruptcyTract.AccountNumber,
                IsBankruptcy = true,
                IsDeactivated = bankruptcyTract.Inactive
            };
            return splitTractListModel;
        }

        private static TractPropertyAccountListItemAngularModel GetTractPropertyAccountListItemModel(BankruptcyPropertyAccount x)
        {
            return new TractPropertyAccountListItemAngularModel
            {
                Id = x.Id,
                TractId = x.BankruptcyTract.Id,
                AccountNumber = x.AccountNumber,
                GeoNumber = x.GeoNumber,
                JurisdictionName = x.Jurisdiction.ContractSortName
            };
        }

        protected override SplitTractListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SplitTractListAngularModel
                {
                    Alert = alert
                };
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.TractId); // checked

            return Edit(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SplitTractListAngularModel>
        {
            public Request(string tractId)
            {
                TractId = tractId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string TractId { get; }
        }
    }
}