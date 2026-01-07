using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyClaimantReactModel : RequestHandler<ConvertToBankruptcyClaimantReactModel.Request, BankruptcyClaimantReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyClaimantReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyClaimantReactModel Convert(Claimant claimant)
        {
            var bankruptcyCase = claimant.BankruptcyCase;
            var model = new BankruptcyClaimantReactModel
            {
                Id = claimant.Id.ToString(),
                BankruptcyCaseId = bankruptcyCase.Id.ToString(),
                Jurisdiction = new KeyAndDescriptionReactModel(claimant.Jurisdiction),
                IsFullClaimant = claimant.IsFullClaimant,
                ClientNoticeStatus = new KeyAndDescriptionReactModel(claimant.ClientNoticeStatus),
                IsActive = !claimant.Inactive,
                CanBeDeleted = !claimant.BankruptcyClaims.Any(),
                BankruptcyClaimIds = claimant.BankruptcyClaims.Select(x=>x.Id.ToString()).ToList()
            };

            var noticeOfAppearanceEvent = bankruptcyCase.BankruptcyCaseHistory.Where(y => y.Document == DocumentType.NoticeOfAppearance).Where(y => y.ReferenceId == claimant.Id).OrderByDescending(y => y.EventDate).FirstOrDefault();
            if (!(noticeOfAppearanceEvent is null))
            {
                model.Summaries.Add(new LabelValueReactModel
                {
                    Label = "Notice of Appearance",
                    EventDate = noticeOfAppearanceEvent.EventDate.ToIso8601String()
                });
            }

            var proofOfClaimDetails = _mediator.Send(new GetRecentClaimDetailsForTypeReact.Request(claimant.BankruptcyClaims, DocumentType.ProofOfClaim)).Result;
            if (proofOfClaimDetails.HasClaims)
            {
                model.Summaries.Add(new LabelValueReactModel
                {
                    Label = "Proof of Claim",
                    EventDate = proofOfClaimDetails.EventDate.ToIso8601String(),
                    BaseTax = proofOfClaimDetails.BaseTax.ToString(),
                    TotalAmountClaimed = proofOfClaimDetails.TotalAmountClaimed.ToString(),
                    HasEstimatedTaxes = proofOfClaimDetails.HasEstimatedTaxes
                });
            }

            var adminExpenseClaimDetails = _mediator.Send(new GetRecentClaimDetailsForTypeReact.Request(claimant.BankruptcyClaims, DocumentType.AdminExpenseClaim)).Result;
            if (adminExpenseClaimDetails.HasClaims)
            {
                model.Summaries.Add(new LabelValueReactModel
                {
                    Label = "Admin Expense Claim",
                    EventDate = adminExpenseClaimDetails.EventDate.ToIso8601String(),
                    BaseTax = adminExpenseClaimDetails.BaseTax.ToString(),
                    TotalAmountClaimed = adminExpenseClaimDetails.TotalAmountClaimed.ToString(),
                    HasEstimatedTaxes = proofOfClaimDetails.HasEstimatedTaxes
                });
            }

            return model;
        }
        
        protected override BankruptcyClaimantReactModel Handle(Request request)
        {
            return Convert(request.Claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaimantReactModel>
        {
            public Request(Claimant claimant)
            {
                Claimant = claimant;
            }

            public Claimant Claimant { get; }
        }
    }
}