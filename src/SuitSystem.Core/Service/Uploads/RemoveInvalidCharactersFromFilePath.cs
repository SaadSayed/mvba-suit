using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service.Uploads
{
	[UsedImplicitly]
	public sealed class RemoveInvalidCharactersFromFilePath : RequestHandler<RemoveInvalidCharactersFromFilePath.Request, string>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<string>
		{
			public string FilePath { get; }

			public Request(string filePath)
			{
				FilePath = filePath;
			}
		}

		protected override string Handle(Request request)
		{
			return Fix(request.FilePath);
		}

		private static string Fix(string filePath)
		{
			var invalidChars = Path.GetInvalidPathChars().ToHashSet();
			foreach (var ch in Path.GetInvalidFileNameChars())
			{
				invalidChars.Add(ch);
			}

			filePath = new string(filePath.Where(x => !invalidChars.Contains(x)).ToArray());
			return filePath;
		}
	}
}