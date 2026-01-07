using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBatchAccountsNotOnBankruptcyReact : RequestHandler<GetBatchAccountsNotOnBankruptcyReact.Request, ReactResponseListModel<KeyAndDescriptionReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBatchAccountsNotOnBankruptcyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<KeyAndDescriptionReactModel> Get(BankruptcyCase @case)
        {
            var user = _mediator.CurrentUser();
            var enterprisePropertyAccounts = _mediator.Send(new GetDistinctBatchPropertyAccountsNotAlreadyInCase.Request(user, @case)).Result.ToList();
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var values = enterprisePropertyAccounts
                .Select(x => new KeyAndDescriptionReactModel(x.EnterprisePropertyAccountId, $"{jurisdictionCache.Get(x.JurisdictionKey).ContractSortName} - {x.OwnerName} - {x.AccountNumber}"))
                .ToList();

            return new ReactResponseListModel<KeyAndDescriptionReactModel>(values, Alert.Empty());
        }

        protected override ReactResponseListModel<KeyAndDescriptionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<KeyAndDescriptionReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked

            return Get(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<KeyAndDescriptionReactModel>>
        {
            public Request([NotNull] string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; }
        }
    }
}