using System.Collections.Generic;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class WriteRecordsToCsvFile : RequestHandler<WriteRecordsToCsvFile.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteRecordsToCsvFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Write(string fileName, bool includeHeaders, IEnumerable<Record> records)
        {
            var csvWriter = new CsvWriter();
            using (var writer = _mediator.Send(new CreateFile.Request(fileName)).Result)
            {
                csvWriter.WriteTo(writer, records, includeHeaders);
            }
        }

        protected override void Handle(Request request)
        {
            Write(request.FilePath, request.IncludeHeaders, request.Records);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IEnumerable<Record> records, string filePath, bool includeHeaders = true)
            {
                Records = records;
                FilePath = filePath;
                IncludeHeaders = includeHeaders;
            }

            public string FilePath { get; }
            public bool IncludeHeaders { get; }
            public IEnumerable<Record> Records { get; }
        }
    }
}