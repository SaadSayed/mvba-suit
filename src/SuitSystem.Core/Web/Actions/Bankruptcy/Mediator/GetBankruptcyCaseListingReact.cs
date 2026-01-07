using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseListingReact : RequestHandler<GetBankruptcyCaseListingReact.Request, BankruptcyCaseListingReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseListingReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseListingReactModel Get(RavenBankruptcyCase @case, SubjurisdictionCache subjurisdictionCache)
        {
            var ravenBankruptcyCaseTracts = @case.GetActiveTracts();
            var yearsDue = ravenBankruptcyCaseTracts.SelectMany(y => y.YearsDue).Distinct().ToList();
            var yearsDueDisplay = yearsDue.Any() ? $" ({yearsDue.GroupNumbersAsText()})" : "";

            yearsDue = ravenBankruptcyCaseTracts.SelectMany(y => y.ClaimYearsDue).Distinct().ToList();
            var claimYearsDueDisplay = yearsDue.Any() ? $" ({yearsDue.GroupNumbersAsText()})" : "";

            var claimants = @case.Claimants.Select(y => !y.IsFullClaimant ? $"{y.JurisdictionName}*" : y.JurisdictionName).ToList();
            var bankruptcyCaseListing = new BankruptcyCaseListingReactModel
            {
                Id = @case.BankruptcyCaseId.ToString(),
                CaseNumber = @case.CaseNumber,
                DateCreated = @case.CreateDate.ToIso8601String(),
                DateFiled = @case.DateFiled.ToIso8601String(),
                CaseStatus = new KeyAndDescriptionReactModel(BankruptcyStatusType.GetFor(@case.Status)),
                CaseStatusDate = @case.StatusDate.ToIso8601String(),
                ChapterType = ChapterType.GetFor(@case.ChapterType).Description,
                Claims = GetClaims(@case),
                Objections = GetObjections(@case),
                Claimants = claimants,
                Debtors = @case.GetDebtorNamesAndAliasesList(),
                TotalClaimed = $"{ravenBankruptcyCaseTracts.SelectMany(y => y.PropertyAccounts).SelectMany(y => y.BankruptcyClaimTaxRecords).Sum(y => y.TotalDue).FormatAsDollarValue()}{claimYearsDueDisplay}",
                BaseTax = ravenBankruptcyCaseTracts.Sum(y => y.BaseTax).ToString(),
                TotalDue = $"{_mediator.Send(new CalculateCurrentTotalDue.Request(@case, subjurisdictionCache)).Result.FormatAsDollarValue()}{yearsDueDisplay}",
                CaseAlert = @case.CaseAlert ?? ""
            };

            var court = _mediator.TryGetBankruptcyCourt(@case.CourtId);
            if (!(court is null))
            {
                bankruptcyCaseListing.Court = court.GetDescription();
            }

            return bankruptcyCaseListing;
        }

        private static IList<BankruptcyCaseListingObjectionDetailReact> GetObjections(RavenBankruptcyCase bankruptcyCase)
        {
            var objections = new List<BankruptcyCaseListingObjectionDetailReact>();
            if (!(bankruptcyCase.ObjectionToPlanChapter11 is null))
            {
                var detail = new BankruptcyCaseListingObjectionDetailReact
                {
                    Description = DocumentType.ObjectionToPlanChapter11.Description,
                    Date = bankruptcyCase.ObjectionToPlanChapter11.EventDate.ToIso8601String()
                };
                objections.Add(detail);
            }

            if (!(bankruptcyCase.ObjectionToPlanChapter12And13 is null))
            {
                var detail = new BankruptcyCaseListingObjectionDetailReact
                {
                    Description = DocumentType.ObjectionToPlanChapter12And13.Description,
                    Date = bankruptcyCase.ObjectionToPlanChapter12And13.EventDate.ToIso8601String()
                };
                objections.Add(detail);
            }

            if (!(bankruptcyCase.ResponseToObjectionToClaim is null))
            {
                var detail = new BankruptcyCaseListingObjectionDetailReact
                {
                    Description = DocumentType.ResponseToObjectionToClaim.Description,
                    Date = bankruptcyCase.ResponseToObjectionToClaim.EventDate.ToIso8601String()
                };
                objections.Add(detail);
            }

            return objections;
        }

        private static IList<BankruptcyCaseListingClaimDetailReact> GetClaims(RavenBankruptcyCase bankruptcyCase)
        {
            var claims = new List<BankruptcyCaseListingClaimDetailReact>();
            if (!(bankruptcyCase.AdminExpenseClaim is null))
            {
                var detail = new BankruptcyCaseListingClaimDetailReact
                {
                    Description = DocumentType.AdminExpenseClaim.Description,
                    Date = bankruptcyCase.AdminExpenseClaim.EventDate.ToIso8601String()
                };
                claims.Add(detail);
            }

            if (!(bankruptcyCase.ProofOfClaim is null))
            {
                var detail = new BankruptcyCaseListingClaimDetailReact
                {
                    Description = DocumentType.ProofOfClaim.Description,
                    Date = bankruptcyCase.ProofOfClaim.EventDate.ToIso8601String()
                };
                claims.Add(detail);
            }

            if (!(bankruptcyCase.NoticeOfAppearance is null))
            {
                var detail = new BankruptcyCaseListingClaimDetailReact
                {
                    Description = DocumentType.NoticeOfAppearance.Description,
                    Date = bankruptcyCase.NoticeOfAppearance.EventDate.ToIso8601String()
                };
                claims.Add(detail);
            }

            return claims;
        }

        protected override BankruptcyCaseListingReactModel Handle(Request request)
        {
            return Get(request.Case, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseListingReactModel>
        {
            public Request(RavenBankruptcyCase @case, SubjurisdictionCache subjurisdictionCache)
            {
                Case = @case;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public RavenBankruptcyCase Case { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}