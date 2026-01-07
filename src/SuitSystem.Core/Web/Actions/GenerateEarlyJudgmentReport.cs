using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateEarlyJudgmentReport : RequestHandler<GenerateEarlyJudgmentReport.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateHoldReportAngular);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateEarlyJudgmentReport(
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        private Alert Write()
        {
            var results = _mediator.Send(new GetPropertyAccountsWithEarlyJudgments.Request()).Result;

            var fields = new Dictionary<string, Func<AccountEarlyJudgmentInfo, string>>
            {
                { "JURISDICTION_CODE", r => r.JurisdictionKey },
                { "ACCOUNT_NUMBER", r => r.AccountNumber },
                { "CAUSE_NUMBER", r => r.CauseNumber },
                { "JUDGMENT_DATE", r => r.JudgmentDate.DisplayAs_09_23_1976() },
                { "EARLIEST_DELINQUENCY_DATE", r => r.EarliestDelinquencyDate.DisplayAs_09_23_1976() },
                { "YEARS_DUE", r => r.YearsDue },
                { "BASE_TAX", r => r.BaseTax.ToString() },
                { "ACCOUNT_LINK", r => $"http://impact/#/account/{r.JurisdictionKey}_{r.AccountNumber}/details" },
                { "CASE_LINK", r => $"http://impact/#/caseSearch/{r.CauseNumber}" }
            };

            var headingsInOrder = new[]
            {
                "JURISDICTION_CODE",
                "ACCOUNT_NUMBER",
                "CAUSE_NUMBER",
                "JUDGMENT_DATE",
                "EARLIEST_DELINQUENCY_DATE",
                "YEARS_DUE",
                "BASE_TAX",
                "ACCOUNT_LINK",
                "CASE_LINK",
            };

            var tempFileName = _mediator.Send(new GetTempFileName.Request()).Result;
            var tempFilePath = tempFileName + ".csv";
            try
            {
                using (var writer = _fileSystemService.CreateTextFile(tempFilePath))
                {
                    writer.WriteLine("\"" + string.Join("\",\"", headingsInOrder) + "\"");
                    foreach (var record in results)
                    {
                        var csvLine = "\"" + headingsInOrder.Select(x => fields[x](record).ToNonNull().Replace("\"", "\"\"")).Join("\",\"") + "\"";
                        writer.WriteLine(csvLine);
                    }
                }
            }
            catch (Exception e)
            {
                aeridyAndDevLogger.Error("Error exporting early judgments -- " + e.Message, e);

                return Alert.Failure(" failed creating csv load file -- " + e.Message, 500);
            }

            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Csv.MimeType, "Early Judgment Report.csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Early Judgment Report Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Write();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}