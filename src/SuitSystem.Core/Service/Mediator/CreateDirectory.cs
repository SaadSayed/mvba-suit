using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class CreateDirectory : RequestHandler<CreateDirectory.Request, Notification>
	{

		private readonly IFileSystemService _fileSystemService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CreateDirectory(
			IFileSystemService fileSystemService, 
			IMediator mediator)
		{
			_fileSystemService = fileSystemService;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public string Path { get; }

			public Request(string path)
			{
				Path = path;
			}
		}

		protected override Notification Handle(Request request)
		{
			return Create(request.Path);
		}

		private Notification Create(string directory)
		{
			// tests for existence first
			_fileSystemService.CreateDirectory(directory);
			if (!Directory.Exists(directory))
			{
				// file system service is virtual, create a physical directory
				Directory.CreateDirectory(directory);
				_mediator.Send(new GiveFullAccessToFileOrDirectory.Request(directory)).Wait();
			}
			return Notification.Empty;
		}
	}
}