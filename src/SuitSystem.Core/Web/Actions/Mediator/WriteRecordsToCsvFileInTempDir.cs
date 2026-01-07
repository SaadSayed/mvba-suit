using System;
using System.Collections.Generic;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class WriteRecordsToCsvFileInTempDir : RequestHandler<WriteRecordsToCsvFileInTempDir.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteRecordsToCsvFileInTempDir(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Write(string fileName, bool includeHeaders, IReadOnlyList<Record> records)
        {
            var csvWriter = new CsvWriter();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request(fileName)).Result;
            using (writer)
            {
                csvWriter.WriteTo(writer, records, includeHeaders);
            }

            return outputFilePath;
        }

        protected override string Handle(Request request)
        {
            return Write(request.FileName, request.IncludeHeaders, request.Records);
        }

        /// <summary>
        /// returns the output file path
        /// </summary>
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IReadOnlyList<Record> records, string fileName = null, bool includeHeaders = true)
            {
                Records = records;
                FileName = fileName;
                IncludeHeaders = includeHeaders;
            }

            public string FileName { get; }
            public bool IncludeHeaders { get; }
            public IReadOnlyList<Record> Records { get; }
        }
    }
}