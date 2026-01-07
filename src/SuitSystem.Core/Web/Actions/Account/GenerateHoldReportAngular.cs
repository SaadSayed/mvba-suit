using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateHoldReportAngular : RequestHandler<GenerateHoldReportAngular.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateHoldReportAngular);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateHoldReportAngular(
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        private Alert Write(Request request)
        {
            request.PageSize = int.MaxValue;
            request.PageNumber = 0;
            var searchRequest = request.MapTo<SearchPropertyAccountsWithHoldsAngular.Request>();
            var results = _mediator.Send(searchRequest).Result;
            if (results.Alert.IsError())
            {
                return results.Alert;
            }

            var fields = new Dictionary<string, Func<AccountHoldInfo, string>>
            {
                { "JURISDICTION_CODE", r => r.JurisdictionKey },
                { "ACCOUNT_NUMBER", r => r.AccountNumber },
                { "HOLD", r => r.HoldDescription },
                { "HOLD_DATE", r => r.HoldDateStr },
                { "HOLD_USER", r => r.HoldUser },
                { "YEARS_DUE", r => r.YearsDue },
                { "BASE_TAX", r => r.BaseTax.ToString() }
            };

            var headingsInOrder = new[]
            {
                "JURISDICTION_CODE",
                "ACCOUNT_NUMBER",
                "HOLD",
                "HOLD_DATE",
                "HOLD_USER",
                "YEARS_DUE",
                "BASE_TAX",
            };

            var tempFileName = _mediator.Send(new GetTempFileName.Request()).Result;
            var tempFilePath = tempFileName + "_" + request.Jurisdiction.SelectedValue.Key + ".csv";
            try
            {
                using (var writer = _fileSystemService.CreateTextFile(tempFilePath))
                {
                    writer.WriteLine("\"" + string.Join("\",\"", headingsInOrder) + "\"");
                    foreach (var record in results.List)
                    {
                        var csvLine = "\"" + headingsInOrder.Select(x => fields[x](record).ToNonNull().Replace("\"", "\"\"")).Join("\",\"") + "\"";
                        writer.WriteLine(csvLine);
                    }
                }
            }
            catch (Exception e)
            {
                aeridyAndDevLogger.Error("Error exporting holds " + request.Jurisdiction.SelectedValue.Key + " -- " + e.Message, e);

                return Alert.Failure(" failed creating csv load file -- " + e.Message, 500);
            }

            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Csv.MimeType, request.Jurisdiction.SelectedValue.Key + " Hold Report.csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Hold Report Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Write(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveHoldReportFields
        {
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> Holds { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithIdOrKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithIdOrKey();
            public bool NewSearch { get; set; }
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            public decimal? RangeFrom { get; set; }
            public decimal? RangeTo { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId Users { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SortBy1 { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public SelectedValueWithKey SortBy2 { get; set; } = new SelectedValueWithKey();
            [TsNull]
            public SelectedValueWithKey SortBy3 { get; set; } = new SelectedValueWithKey();
            [TsNull]
            public RadioButtonListRequestModelHavingSelectedKey OrderBy { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
        }
    }
}