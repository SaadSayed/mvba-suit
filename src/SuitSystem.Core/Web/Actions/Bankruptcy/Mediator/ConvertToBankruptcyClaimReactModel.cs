using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyClaimReactModel : RequestHandler<ConvertToBankruptcyClaimReactModel.Request, BankruptcyClaimReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyClaimReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyClaimReactModel Convert(BankruptcyClaim item)
        {
            var model = new BankruptcyClaimReactModel
            {
                Id = item.Id.ToString(),
                BankruptcyPropertyAccount = new KeyAndDescriptionReactModel(item.BankruptcyPropertyAccount),
                BaseTax = item.BaseTax.ToString(),
                TotalDue = item.TotalDue.ToString(),
                YearsDue = item.YearsDue,
                EstimatedYears = item.EstimatedYears,
                Event = GetBankruptcyClaimsEventHistoryModel(item.BankruptcyCaseEvent)
            };


            return model;
        }

        private BankruptcyClaimsEventHistoryReactModel GetBankruptcyClaimsEventHistoryModel(BankruptcyCaseEvent x)
        {
            return new BankruptcyClaimsEventHistoryReactModel
            {
                CreateDate = x.CreateDate.ToIso8601String(),
                EventDate = x.EventDate.ToIso8601String(),
                User = new KeyAndDescriptionReactModel(_mediator.Send(new ResolveUserAlias.Request(x.CreatedBy)).Result),
                CanEditEvent = CanEditEvent(x),
                EventDescription = x.Details ?? "",
                Id = x.Id.ToString(),
                Document = new KeyAndDescriptionReactModel(x.Document),
                ReferenceId = x.ReferenceId?.ToString() ?? ""
            };
        }

        private bool CanEditEvent(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            return _mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result;
        }

        protected override BankruptcyClaimReactModel Handle(Request request)
        {
            return Convert(request.Claim);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimReactModel>
        {
            public Request(BankruptcyClaim claim)
            {
                Claim = claim;
            }

            public BankruptcyClaim Claim { get; }
        }
    }
}