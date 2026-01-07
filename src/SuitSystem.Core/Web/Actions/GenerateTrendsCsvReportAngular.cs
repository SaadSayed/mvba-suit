using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateTrendsCsvReportAngular : RequestHandler<GenerateTrendsCsvReportAngular.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateTrendsCsvReportAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTrendsCsvReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Jurisdiction jurisdiction)
        {
            var trendInfo = new List<JurisdictionTrendInfoForYearRange>();
            var result = _mediator.Send(new GetTrendInfoForJurisdiction.Request(jurisdiction)).Result;
            trendInfo.AddRange(result);

            var converters = new Dictionary<string, Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>>
            {
                // ------------------- same order as in the file.  Tuple's int is the output column order
                { "Jurisdiction", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(10, x => x.JurisdictionName) },
                { "Date Range", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(20, x => x.DateRange) },
                { "Suits", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(30, x => x.SuitsAndWarrantsItems.ToString()) },
                { "Suits Properties", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(40, x => x.SuitsAndWarrantsProperties.ToString()) },
                { "Judgments", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(50, x => x.JudgmentsItems.ToString()) },
                { "Judgment Properties ", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(60, x => x.JudgmentsProperties.ToString()) },
                { "Count", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(70, x => x.TaxSalesCount.ToString()) },
                { "Posted", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(80, x => x.TaxSalesPosted.ToString()) },
                { "Withdrawn", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(90, x => x.TaxSalesWithdrawn.ToString()) },
                { "Sold", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(100, x => x.TaxSalesSold.ToString()) },
                { "Bid in Trust", new Tuple<int, Func<JurisdictionTrendInfoForYearRange, string>>(110, x => x.TaxSalesBidInTrust.ToString()) },
                // ------------------- same order as in the file
            };

            var columnsInOutputOrder = converters.OrderBy(x => x.Value.Item1).ToList();
            var convertersInOrder = columnsInOutputOrder.Select(x => x.Value.Item2).ToArray();
            var columnsHeadingsInOrder = columnsInOutputOrder.Select(x => x.Key).ToArray();
            var headingsDict = Enumerable.Range(0, columnsHeadingsInOrder.Length)
                .ToDictionary(headingIndex => columnsHeadingsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = trendInfo
                .OrderBy(x => x.JurisdictionName)
                .ThenBy(x => x.StartDate)
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;
            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, jurisdiction.ContractSortName + " Trend Report " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Trend Report CSV")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var jurisdiction = _mediator.GetJurisdiction(request.Jurisdiction.Key); // checked
            return Generate(jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public SelectedValueWithKey Jurisdiction { get; set; } = new SelectedValueWithKey();
        }
    }
}