using System.Collections.Generic;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class WritePipeDelimitedFile : RequestHandler<WritePipeDelimitedFile.Request, Notification>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(IEnumerable<Record> records, bool includeHeaders, string fileName)
			{
				Records = records;
				IncludeHeaders = includeHeaders;
				FileName = fileName;
			}

			public Request(IEnumerable<Record> records, bool includeHeaders, StreamWriter writer)
			{
				Records = records;
				IncludeHeaders = includeHeaders;
				Writer = writer;
			}

			public StreamWriter Writer { get; }
			public IEnumerable<Record> Records { get; }
			public bool IncludeHeaders { get; }
			public string FileName { get; }
		}

		protected override Notification Handle(Request request)
		{
			if (!(request.Writer is null))
			{
				return WriteTo(request.Writer, request.Records, request.IncludeHeaders);
			}
			return WriteTo(request.FileName, request.Records, request.IncludeHeaders);
		}

		private static void WriteList(IEnumerable<string> values, TextWriter writer, string fieldDelimiter, string recordDelimiter)
		{
			var valueStream = values.Memoize(1);
			writer.Write(valueStream.First());
			foreach (var field in valueStream.Skip(1))
			{
				writer.Write(fieldDelimiter);
				writer.Write(field);
			}
			writer.Write(recordDelimiter);
		}

		private static Notification WriteTo(TextWriter writer, IEnumerable<Record> records, bool includeHeaders)
		{
			if (writer is null)
			{
				return Notification.ErrorFor("Please provide a writer.");
			}
			if (records is null)
			{
				return Notification.ErrorFor("No records to write.");
			}

			const string fieldDelimiter = "|";
			const string recordDelimiter = "\r\n";

			var recordStream = records.Memoize(1);
			if (!recordStream.Any())
			{
				return Notification.ErrorFor("No records to write");
			}

			if (includeHeaders)
			{
				WriteList(recordStream.First().HeadingFieldNames, writer, fieldDelimiter, recordDelimiter);
			}

			foreach (var rowValues in recordStream.Select(record => Enumerable
				.Range(0, record.FieldCount)
				.Select(record.GetField)))
			{
				WriteList(rowValues, writer, fieldDelimiter, recordDelimiter);
			}
			return Notification.Empty;
		}

		private static Notification WriteTo(string fileName, IEnumerable<Record> records, bool includeHeaders)
		{
			if (fileName is null)
			{
				return Notification.ErrorFor("Please provide a file name.");
			}
			if (records is null)
			{
				return Notification.ErrorFor("No records to write.");
			}

			// ReSharper disable once AssignNullToNotNullAttribute
			_ = IoCUtility.GetInstance<IMediator>().Send(new CreateDirectory.Request(Path.GetDirectoryName(fileName))).Result;
			var stream = new FileStream(fileName, FileMode.Create);
			using (var writer = new StreamWriter(stream))
			{
				WriteTo(writer, records, includeHeaders);
			}
			return Notification.Empty;
		}
	}
}