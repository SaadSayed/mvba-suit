using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class CheckWhetherFileExists : RequestHandler<CheckWhetherFileExists.Request, bool>
	{

		private readonly IFileSystemService _fileSystemService;

		[System.Diagnostics.DebuggerStepThrough]
		public CheckWhetherFileExists(
			IFileSystemService fileSystemService)
		{
			_fileSystemService = fileSystemService;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<bool>
		{
			public Request(string filePath)
			{
				FilePath = filePath;
			}

			public string FilePath { get; }
		}

		protected override bool Handle(Request request)
		{
			return _fileSystemService
				.FileExists(request.FilePath);
		}
	}
}