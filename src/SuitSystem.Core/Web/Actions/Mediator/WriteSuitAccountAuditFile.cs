using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class WriteSuitAccountAuditFile : RequestHandler<WriteSuitAccountAuditFile.Request>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteSuitAccountAuditFile(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void Write(string outputFilePath, IEnumerable<SuitAccountAuditInfo> requestRecords)
		{
			var columnsInOrder = SuitAccountAuditFileColumn2.GetAll().OrderBy(x => x.ColumnIndex).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = requestRecords.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders));

			_mediator.Send(new WriteRecordsToCsvFile.Request(records, outputFilePath)).Wait();
        }

        protected override void Handle(Request request)
        {
            Write(request.OutputFilePath, request.Records);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public string OutputFilePath { get; }
            public IEnumerable<SuitAccountAuditInfo> Records { get; }

            public Request(string outputFilePath, IEnumerable<SuitAccountAuditInfo> records)
            {
                OutputFilePath = outputFilePath;
                Records = records;
            }
        }
    }
}