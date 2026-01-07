using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateAdvancedSuitCaseCitationSearchCsvFile : RequestHandler<GenerateAdvancedSuitCaseCitationSearchCsvFile.Request, Alert>
    {
        private const string AccountNumbersFieldName = "Accounts";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAdvancedSuitCaseCitationSearchCsvFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IReadOnlyCollection<SuitCitationDefendantSearchResultModel> defendants, bool includeAccountNumbers)
        {
            if (!defendants.Any())
            {
                return Alert.Failure("Error generating export - no matching Defendants");
            }

            var converters = new Dictionary<string, Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>>
            {
                // ------------------- alphabetical so they are easy for the developer to find.  Tuple's int is the output column order
                { AccountNumbersFieldName, new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(150, x => x.AccountNumbers) },
                { "Bankruptcy Number", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(50, x => x.BankruptcyNumber) },
                { "Case Alert", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(170, x => x.CaseAlert?.Replace("\r"," ").Replace("\n"," ") ?? "") },
                { "Case Link", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(160, x => x.CaseLink) },
                { "Cause Number", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(20, x => x.CauseNumber ?? "") },
                { "Citation Date", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(110, x => x.CitationDate.DisplayAs_9_23_1976()) },
                { "Comment", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(140, x => x.CitationComment?.Replace("\r"," ").Replace("\n"," ") ?? "") },
                { "Control Number", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(10, x => x.ControlNumber) },
                { "Date Filed", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(60, x => x.DateFiled.DisplayAs_9_23_1976()) },
                { "Defendant", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(70, x => x.Defendant) },
                { "Defendant Styling", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(40, x => x.DefendantStyling.Replace("\r"," ").Replace("\n"," ")) },
                { "Outcome", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(120, x => x.Outcome) },
                { "Outcome Date", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(130, x => x.OutcomeDate.DisplayAs_9_23_1976()) },
                { "Plaintiff Styling", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(30, x => x.PlaintiffStyling.Replace("\r"," ").Replace("\n"," ")) },
                { "Service Party", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(80, x => x.ServiceParty) },
                { "Service Party Address", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(90, x => x.ServicePartyAddress) },
                { "Service Type", new Tuple<int, Func<SuitCitationDefendantSearchResultModel, string>>(100, x => x.ServiceType) },
                // ------------------- alphabetical so they are easy for the developer to find
            };

            if (!includeAccountNumbers)
            {
                converters.Remove(AccountNumbersFieldName);
            }

            var columnsInOutputOrder = converters.OrderBy(x => x.Value.Item1).ToList();
            var convertersInOrder = columnsInOutputOrder.Select(x => x.Value.Item2).ToArray();
            var columnsHeadingsInOrder = columnsInOutputOrder.Select(x => x.Key).ToArray();
            var headingsDict = Enumerable.Range(0, columnsHeadingsInOrder.Length)
                .ToDictionary(headingIndex => columnsHeadingsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = defendants
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;
            // ReSharper disable once StringLiteralTypo
            var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "Advanced Citation Search Export " + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAdvancedSuitCitationSearchCsvFile.SessionKey, fileDownloadInfo, "Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.Defendants, request.IncludeAccountNumbers);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(List<SuitCitationDefendantSearchResultModel> defendants, bool includeAccountNumbers)
            {
                Defendants = defendants;
                IncludeAccountNumbers = includeAccountNumbers;
            }

            public List<SuitCitationDefendantSearchResultModel> Defendants { get; }
            public bool IncludeAccountNumbers { get; }
        }
    }
}