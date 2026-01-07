using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using CsvHelper.Configuration;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class ReadTdhcaMobileHomeFile : RequestHandler<ReadTdhcaMobileHomeFile.Request, IEnumerable<TdhcaFileRecord>>
	{
		private readonly IFileSystemService _fileSystemService;

		[System.Diagnostics.DebuggerStepThrough]
		public ReadTdhcaMobileHomeFile(
			IFileSystemService fileSystemService)
		{
			_fileSystemService = fileSystemService;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IEnumerable<TdhcaFileRecord>>
		{
			public string TdhcaFilePath { get; }

			public Request(string tdhcaFilePath)
			{
				TdhcaFilePath = tdhcaFilePath;
			}
		}

		protected override IEnumerable<TdhcaFileRecord> Handle(Request request)
		{
			var records = ReadFrom(request.TdhcaFilePath);
			return records;
		}

		private IEnumerable<TdhcaFileRecord> ReadFrom(string filePath)
		{
			using (var stream = _fileSystemService.OpenRead(filePath))
			{
				foreach (var item in ReadFrom(stream).Skip(1)) // skip the header row
				{
					yield return item;
				}
			}
		}

		private static IEnumerable<TdhcaFileRecord> ReadFrom(Stream stream)
		{
			var csv = new CsvHelper.CsvReader(new StreamReader(new BufferedStream(stream, 4096)), new CsvConfiguration(CultureInfo.CurrentCulture){HasHeaderRecord = false, InjectionOptions = InjectionOptions.None, BadDataFound = null });
			var tdhcaFileColumns = TdhcaFileColumn.GetAll().ToArray();
			while (csv.Read())
			{
				var account = new TdhcaFileRecord();
				foreach (var column in tdhcaFileColumns)
				{
					column.SetValue(account, csv.GetField(column.ColumnIndex));
				}

				yield return account;
			}
		}
	}

}