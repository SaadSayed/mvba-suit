using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseListingAngular : RequestHandler<GetBankruptcyCaseListingAngular.Request, BankruptcyCaseListingAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseListingAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseListingAngularModel Get(RavenBankruptcyCase @case, SubjurisdictionCache subjurisdictionCache)
        {
            var ravenBankruptcyCaseTracts = @case.GetActiveTracts();
            var yearsDue = ravenBankruptcyCaseTracts.SelectMany(y => y.YearsDue).Distinct().ToList();
            var yearsDueDisplay = yearsDue.Any() ? $" ({yearsDue.GroupNumbersAsText()})" : "";

            yearsDue = ravenBankruptcyCaseTracts.SelectMany(y => y.ClaimYearsDue).Distinct().ToList();
            var claimYearsDueDisplay = yearsDue.Any() ? $" ({yearsDue.GroupNumbersAsText()})" : "";

            var claimants = @case.Claimants.Select(y => !y.IsFullClaimant ? $"{y.JurisdictionName}*" : y.JurisdictionName).ToList();
            var bankruptcyCaseListing = new BankruptcyCaseListingAngularModel
            {
                Id = @case.BankruptcyCaseId,
                CaseNumber = @case.CaseNumber,
                DateCreated = @case.CreateDate.DisplayAs_9_23_1976(),
                DateFiled = @case.DateFiled.DisplayAs_9_23_1976(),
                CaseStatus = $"{BankruptcyStatusType.GetFor(@case.Status).SearchDescription} {@case.StatusDate.DisplayAs_9_23_1976()}".Trim(),
                ChapterType = ChapterType.GetFor(@case.ChapterType).Description,
                Claims = GetClaims(@case),
                Objections = GetObjections(@case),
                Claimants = claimants.Count > 15 ? claimants.Take(15).ToList().CombineAsEnglishSentence() : claimants.CombineAsEnglishSentence(),
                ExtendedClaimants = claimants.Count > 15 ? claimants.Skip(15).ToList().CombineAsEnglishSentence() : "",
                Debtors = @case.DebtorNamesAndAliases.Length > 300 ? @case.DebtorNamesAndAliases.Substring(0, 300) : @case.DebtorNamesAndAliases,
                ExtendedDebtors = @case.DebtorNamesAndAliases.Length > 300 ? @case.DebtorNamesAndAliases.Substring(300) : "",
                TotalClaimed = $"{ravenBankruptcyCaseTracts.SelectMany(y => y.PropertyAccounts).SelectMany(y => y.BankruptcyClaimTaxRecords).Sum(y => y.TotalDue).FormatAsDollarValue()}{claimYearsDueDisplay}",
                BaseTax = ravenBankruptcyCaseTracts.Sum(y => y.BaseTax).FormatAsDollarValue(),
                TotalDue = $"{_mediator.Send(new CalculateCurrentTotalDue.Request(@case, subjurisdictionCache)).Result.FormatAsDollarValue()}{yearsDueDisplay}",
                CaseAlert = @case.CaseAlert
            };

            var court = _mediator.TryGetBankruptcyCourt(@case.CourtId);
            if (!(court is null))
            {
                bankruptcyCaseListing.Court = court.GetDescription();
            }

            return bankruptcyCaseListing;
        }

        private static string GetObjections(RavenBankruptcyCase bankruptcyCase)
        {
            var objectionsDisplay = new List<string>();
            if (!(bankruptcyCase.ObjectionToPlanChapter11 is null))
            {
                objectionsDisplay.Add($"{DocumentType.ObjectionToPlanChapter11.Description} ({bankruptcyCase.ObjectionToPlanChapter11.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976()})");
            }

            if (!(bankruptcyCase.ObjectionToPlanChapter12And13 is null))
            {
                objectionsDisplay.Add($"{DocumentType.ObjectionToPlanChapter12And13.Description} ({bankruptcyCase.ObjectionToPlanChapter12And13.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976()})");
            }

            if (!(bankruptcyCase.ResponseToObjectionToClaim is null))
            {
                objectionsDisplay.Add($"{DocumentType.ResponseToObjectionToClaim.Description} ({bankruptcyCase.ResponseToObjectionToClaim.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976()})");
            }

            return objectionsDisplay.CombineAsEnglishSentence();
        }

        private static string GetClaims(RavenBankruptcyCase bankruptcyCase)
        {
            var claimsDisplay = new List<string>();
            if (!(bankruptcyCase.AdminExpenseClaim is null))
            {
                claimsDisplay.Add($"{DocumentType.AdminExpenseClaim.Description} ({bankruptcyCase.AdminExpenseClaim.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976()})");
            }

            if (!(bankruptcyCase.ProofOfClaim is null))
            {
                claimsDisplay.Add($"{DocumentType.ProofOfClaim.Description} ({bankruptcyCase.ProofOfClaim.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976()})");
            }

            if (!(bankruptcyCase.NoticeOfAppearance is null))
            {
                claimsDisplay.Add($"{DocumentType.NoticeOfAppearance.Description} ({bankruptcyCase.NoticeOfAppearance.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976()})");
            }

            return claimsDisplay.CombineAsEnglishSentence();
        }

        protected override BankruptcyCaseListingAngularModel Handle(Request request)
        {
            return Get(request.Case, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseListingAngularModel>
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