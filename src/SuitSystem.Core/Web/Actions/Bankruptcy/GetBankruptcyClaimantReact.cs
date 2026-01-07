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
    public sealed class GetBankruptcyClaimantReact : RequestHandler<GetBankruptcyClaimantReact.Request, ReactResponseModel<BankruptcyClaimantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyClaimantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyClaimantReactModel> Get(Claimant claimant)
        {
            var model = _mediator.Send(new ConvertToBankruptcyClaimantReactModel.Request(claimant)).Result;
            return new ReactResponseModel<BankruptcyClaimantReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<BankruptcyClaimantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyClaimantReactModel>
                {
                    Alert = alert
                };
            }

            var claimant = _mediator.GetClaimant(request.ClaimantId); // checked

            return Get(claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyClaimantReactModel>>
        {
            public Request(string claimantId)
            {
                ClaimantId = claimantId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            public string ClaimantId { get; }
        }
    }
}