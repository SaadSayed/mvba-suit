using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class WriteEfilingCsv : RequestHandler<WriteEfilingCsv.Request, Alert>
    {
        public const string SessionKey = nameof(WriteEfilingCsv);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteEfilingCsv(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IReadOnlyList<EFileTexasDocumentFilingModel> filing)
        {
            var countyCache = _mediator.GetCountyCache();

            var converters = new Dictionary<string, Tuple<int, Func<EFileTexasDocumentFilingModel, string>>>
            {
                // ------------------- same order as in the file.  Tuple's int is the output column order
                { "Control Number", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(10, f => f.ControlNumber) },
                { "Cause Number", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(20, f => f.CauseNumber) },
                { "Filing County", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(30, x => countyCache.Get(x.FilingCountyId).Name) },
                { "Styling", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(40, f => f.PlaintiffStyling.Replace("\r"," ").Replace("\n"," ") + " vs. " + f.DefendantStyling.Replace("\r"," ").Replace("\n"," ")) },
                { "Envelope", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(50, f => f.EnvelopeNumber) },
                { "Filing Details", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(60, f => f.Filing) },
                { "User", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(70, f => f.Submitter) },
                { "Status", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(80, f => f.Status) },
                { "Status Date", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(90, f => f.StatusDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("MM/dd/yy H:mm:ss")) },
                { "Date Created", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(100, f => f.DateCreated.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("MM/dd/yy H:mm:ss")) },
                { "Notes", new Tuple<int, Func<EFileTexasDocumentFilingModel, string>>(110, f => f.Notes.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Join(" ").Trim()) }
                // ------------------- same order as in the file
            };

            var columnsInOutputOrder = converters.OrderBy(x => x.Value.Item1).ToList();
            var convertersInOrder = columnsInOutputOrder.Select(x => x.Value.Item2).ToArray();
            var columnsHeadingsInOrder = columnsInOutputOrder.Select(x => x.Key).ToArray();
            var headingsDict = Enumerable.Range(0, columnsHeadingsInOrder.Length)
                .ToDictionary(headingIndex => columnsHeadingsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = filing
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;
            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Efiling Export " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Efiling Export CSV")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.SearchResults);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IReadOnlyList<EFileTexasDocumentFilingModel> searchResults)
            {
                SearchResults = searchResults;
            }

            public IReadOnlyList<EFileTexasDocumentFilingModel> SearchResults { get; }
        }
    }
}