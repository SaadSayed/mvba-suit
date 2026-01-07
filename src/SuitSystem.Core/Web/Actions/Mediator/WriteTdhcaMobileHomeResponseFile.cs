using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class WriteTdhcaMobileHomeResponseFile : RequestHandler<WriteTdhcaMobileHomeResponseFile.Request, string>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteTdhcaMobileHomeResponseFile(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
			public string OutputFilePath { get; }
			public IEnumerable<TdhcaResponseFileRecord> Records { get; }

			public Request(string outputFilePath, IEnumerable<TdhcaResponseFileRecord> records)
			{
				OutputFilePath = outputFilePath;
				Records = records;
			}
		}

		protected override string Handle(Request request)
		{
			var columnsInOrder = TdhcaResponseFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
			var columnHeaders = columnsInOrder.Select(x=>x.CsvColumnHeader).ToArray();
			var records = request.Records.Select(x => new Record( columnsInOrder.Select(y=>y.GetValue(x)).ToArray(),
				columnHeaders));

			_mediator.Send(new WriteRecordsToCsvFile.Request(records, request.OutputFilePath)).Wait();
			return request.OutputFilePath;
		}
	}

}