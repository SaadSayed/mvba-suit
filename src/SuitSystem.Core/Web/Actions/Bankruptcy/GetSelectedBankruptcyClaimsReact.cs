using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetSelectedBankruptcyClaimsReact : RequestHandler<GetSelectedBankruptcyClaimsReact.Request, ReactResponseListModel<BankruptcyClaimReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSelectedBankruptcyClaimsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyClaimReactModel> Get(IList<string> claimIds)
        {
            var models = claimIds
                .Select(x=> _mediator.Send(new GetBankruptcyClaimReact.Request(x)).Result)
                .Select(x=>x.Item)
                .ToList();
            return new ReactResponseListModel<BankruptcyClaimReactModel>(models, Alert.Empty());
        }

        protected override ReactResponseListModel<BankruptcyClaimReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyClaimReactModel>
                {
                    Alert = alert
                };
            }

            return Get(request.ClaimIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        [TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyClaimReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyClaim))]
            public IList<string> ClaimIds { get; } = new List<string>();
        }
    }
}