using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateInsolventTaxRecordReport : RequestHandler<GenerateInsolventTaxRecordReport.Request, Alert>
    {
        internal const string SessionKey = nameof(GenerateInsolventTaxRecordReport);
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateInsolventTaxRecordReport(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert Generate()
        {
            var outputFile = ProcessAccounts();
            var downloadInfo = new FileDownloadInfo(outputFile, ReportOutputType.Csv.MimeType, Path.GetFileName(outputFile));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, downloadInfo, "Insolvent Tax Record Report Result")).Result;
        }

        private string ProcessAccounts()
        {
            var taxRecords = new List<InsolventTaxRecordIndexRow>();
            foreach (var jurisdiction in _mediator.GetAllJurisdictions())
            {
                // fetch the data from ravendb and put in lookup
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var key = jurisdiction.Key; // fix access to modified closure
                    var query = session.Query<InsolventTaxRecordIndexRow, InsolventTaxRecordIndex>()
                        .Where(x => x.JurisdictionKey == key)
                        .ProjectInto<InsolventTaxRecordIndexRow>();
                    var result = session.GetAllFrom(query).ToList();
                    taxRecords.AddRange(result);
                }
            }

            return WriteProblemAccounts(taxRecords);
        }

        private string WriteProblemAccounts(IEnumerable<InsolventTaxRecordIndexRow> taxRecords)
        {
            var columnsInOrder = InsolventTaxRecordFileColumn.GetAll().OrderBy(x => x.OutputOrder).ToList();
            var columnHeaders = columnsInOrder.Select(x => x.CsvColumnHeader).ToArray();
            var records = taxRecords
                .OrderBy(x => x.JurisdictionKey)
                .ThenBy(x => x.AccountNumber)
                .Select(x => new Record(columnsInOrder.Select(y => y.GetValue(x)).ToArray(),
                    columnHeaders))
                .ToList();

            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, "insolvent_tax_records_" + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".csv")).Result;
            return outputFilePath;
        }

        protected override Alert Handle(Request request)
        {
            return Generate();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}