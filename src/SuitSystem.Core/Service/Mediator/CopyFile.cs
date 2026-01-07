using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class CopyFile : RequestHandler<CopyFile.Request, bool>
	{

		private readonly IFileSystemService _fileSystemService;
		private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CopyFile(
			IFileSystemService fileSystemService,
			IRavenDbMessageRepository ravenDbMessageRepository,
			IMediator mediator)
		{
			_fileSystemService = fileSystemService;
			_ravenDbMessageRepository = ravenDbMessageRepository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<bool>
		{
			public Request(string from, string to, bool overwrite=false, bool deleteSourceOnSuccess=false)
			{
				From = from;
				To = to;
				Overwrite = overwrite;
				DeleteSourceOnSuccess = deleteSourceOnSuccess;
			}

			public string To { get; }
			public bool Overwrite { get; }
			public bool DeleteSourceOnSuccess { get; }

			public string From { get; }
		}

		protected override bool Handle(Request request)
		{
			try
			{
				if (_fileSystemService.FileExists(request.To))
				{
					if (request.Overwrite)
					{
						_fileSystemService.DeleteFile(request.To);
					}
				}
				_fileSystemService.Copy(request.From, request.To, request.Overwrite);
			}
			catch
			{
				_ravenDbMessageRepository.Save(new CopyFileAsync.Request(request.From, request.To, request.Overwrite, request.DeleteSourceOnSuccess), 
					_mediator.CurrentUser().LoginName,
					_mediator.CurrentDateTime().AddMinutes(5));
				return true;
			}

			try
			{
				if (request.DeleteSourceOnSuccess)
				{
					_fileSystemService.DeleteFile(request.From);
				}
			}
			catch
			{
			}

			return true;
		}
	}

	[UsedImplicitly]
	public sealed class CopyFileAsync : RequestHandler<CopyFileAsync.Request, Notification<ResultType>>
    {
        private readonly IFileSystemService _fileSystemService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CopyFileAsync(
			IFileSystemService fileSystemService, 
			IMediator mediator)
		{
			_fileSystemService = fileSystemService;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.CopyFileAsync;
            public string From { get; }
			public string To { get; }
			public bool Overwrite { get; }
			public bool DeleteSourceOnSuccess { get; }

			public Request(string from, string to, bool overwrite=false, bool deleteSourceOnSuccess=false)
			{
				From = from;
				To = to;
				Overwrite = overwrite;
				DeleteSourceOnSuccess = deleteSourceOnSuccess;
			}

		}

		protected override Notification<ResultType> Handle(Request request)
		{
			if (!_mediator.FileExists(request.From))
			{
				return new Notification<ResultType>{Item = ResultType.Processed};
			}

			var directoryName = Path.GetDirectoryName(request.To);
			if (!_fileSystemService.DirectoryExists(directoryName))
			{
				_fileSystemService.CreateDirectory(directoryName);
			}
			_fileSystemService.Copy(request.From, request.To, request.Overwrite);
			if (request.DeleteSourceOnSuccess)
			{
				_mediator.Send(new DeletePhysicalFile.Request(request.From)).Wait();
			}

			var notification = new Notification<ResultType>(Notification.WarningFor("Failed to delete source file on copy completion."))
			{
				Item = ResultType.ProcessAgain
			};
			return notification;
		}
	}
}