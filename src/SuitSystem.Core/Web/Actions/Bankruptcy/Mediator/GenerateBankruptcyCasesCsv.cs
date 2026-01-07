using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcyCasesCsv : RequestHandler<GenerateBankruptcyCasesCsv.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcyCasesCsv(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IEnumerable<RavenBankruptcyCase> cases)
        {
            var columnsInOrder = new[]
            {
                "Case Number",
                "Chapter",
                "Court",
                "Debtor(s)",
                "Date Filed",
                "Subject to Reorganization Date",
                "Dismissed Date",
                "Discharged Date",
                "Closed Date",
                "Claimant Codes",
                "Claimants",
                "Notice of Appearance Date",
                "Proof of Claim Date",
                "Proof of Claim Amount",
                "Admin Expense Claim Date",
                "Admin Expense Claim Amount",
                "Base Tax",
                "Total Due",
                "Years Due",
                "Account Number(s)",
                "Case Link"
            };
            var serverName = Core.Constants.ServerName;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            var converters = new Dictionary<string, Func<RavenBankruptcyCase, string>>
            {
                { "Account Number(s)", x => x.GetActiveTracts().Select(y => y.AccountNumber).ToList().CombineAsEnglishSentence() },
                { "Admin Expense Claim Amount", x => x.GetActiveTracts().SelectMany(y => y.PropertyAccounts).SelectMany(y => y.BankruptcyClaimTaxRecords).Where(y => y.ClaimType == DocumentType.AdminExpenseClaim.Key).Sum(y => y.TotalDue).FormatAsDollarValue() },
                { "Admin Expense Claim Date", x => !(x.AdminExpenseClaim is null) ? x.AdminExpenseClaim.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976() : "" },
                { "Base Tax", x => x.GetActiveTracts().Sum(y => y.BaseTax).FormatAsDollarValue() },
                { "Case Link", x => "http://" + serverName + Core.Constants.Routes.BankruptcyDetails(x.BankruptcyCaseId) },
                { "Case Number", x => x.CaseNumber },
                { "Chapter", x => x.ChapterType },
                { "Claimant Codes", x => x.ClaimantKeys.CombineAsEnglishSentence() },
                { "Claimants", x => x.Claimants.Where(y => y.IsFullClaimant).Select(y => y.JurisdictionName).ToList().CombineAsEnglishSentence() },
                { "Closed Date", x => x.Status == BankruptcyStatusType.Closed.Key ? x.StatusDate.DisplayAs_9_23_1976() : "" },
                { "Court", x => _mediator.TryGetBankruptcyCourt(x.CourtId)?.GetDescription() ?? "Unknown Court" },
                { "Date Filed", x => x.DateFiled.DisplayAs_9_23_1976() },
                { "Debtor(s)", x => x.DebtorNamesAndAliases },
                { "Discharged Date", x => x.Status == BankruptcyStatusType.Discharged.Key ? x.StatusDate.DisplayAs_9_23_1976() : "" },
                { "Dismissed Date", x => x.Status == BankruptcyStatusType.Dismissed.Key ? x.StatusDate.DisplayAs_9_23_1976() : "" },
                { "Notice of Appearance Date", x => !(x.NoticeOfAppearance is null) ? x.NoticeOfAppearance.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976() : "" },
                { "Proof of Claim Amount", x => x.GetActiveTracts().SelectMany(y => y.PropertyAccounts).SelectMany(y => y.BankruptcyClaimTaxRecords).Where(y => y.ClaimType == DocumentType.ProofOfClaim.Key).Sum(y => y.TotalDue).FormatAsDollarValue() },
                { "Proof of Claim Date", x => !(x.ProofOfClaim is null) ? x.ProofOfClaim.EventDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().DisplayAs_9_23_1976() : "" },
                { "Subject to Reorganization Date", x => x.Status == BankruptcyStatusType.PlanConfirmed.Key ? x.StatusDate.DisplayAs_9_23_1976() : "" },
                { "Total Due", x => _mediator.Send(new CalculateCurrentTotalDue.Request(x, subjurisdictionCache)).Result.FormatAsDollarValue() },
                { "Years Due", x => x.GetActiveTracts().SelectMany(y => y.YearsDue).ToList().GroupNumbersAsText() }
            };

            var convertersInOrder = columnsInOrder.Select(x => converters[x]).ToArray();
            var headingsDict = Enumerable.Range(0, columnsInOrder.Length)
                .ToDictionary(headingIndex => columnsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = cases
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;
            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Advanced Bankruptcy Case Search Export " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAdvancedBankruptcyCaseSearchCsvFileAngular.SessionKey, fileDownloadInfo, "Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.Cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IEnumerable<RavenBankruptcyCase> cases)
            {
                Cases = cases;
            }

            public IEnumerable<RavenBankruptcyCase> Cases { get; }
        }
    }
}