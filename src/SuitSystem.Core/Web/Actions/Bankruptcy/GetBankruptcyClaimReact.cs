using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyClaimReact : RequestHandler<GetBankruptcyClaimReact.Request, ReactResponseModel<BankruptcyClaimReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyClaimReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyClaimReactModel> Get(BankruptcyClaim claim)
        {
            var model = _mediator.Send(new ConvertToBankruptcyClaimReactModel.Request(claim)).Result;
            return new ReactResponseModel<BankruptcyClaimReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<BankruptcyClaimReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyClaimReactModel>
                {
                    Alert = alert
                };
            }

            var claim = _mediator.GetClaim(request.ClaimId); // checked

            return Get(claim);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyClaimReactModel>>
        {
            public Request(string claimId)
            {
                ClaimId = claimId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyClaim))]
            public string ClaimId { get; }
        }
    }
}