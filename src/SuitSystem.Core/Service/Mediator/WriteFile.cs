using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class WriteFile : RequestHandler<WriteFile.Request, Notification>
	{
		private readonly IFileSystemService _fileSystemService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteFile(
			IFileSystemService fileSystemService, 
			IMediator mediator)
		{
			_fileSystemService = fileSystemService;
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(string filePath, string content)
			{
				FilePath = filePath;
				Content = content;
			}

			public string Content { get; }

			public string FilePath { get; }
		}

		protected override Notification Handle(Request request)
		{
			_fileSystemService.Writefile(request.FilePath, request.Content);
			_mediator.Send(new GiveFullAccessToFileOrDirectory.Request(request.FilePath)).Wait();
			return Notification.Empty;
		}


	}
}