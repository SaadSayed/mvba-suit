using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class DeleteFile : RequestHandler<DeleteFile.Request, bool>
	{

		private readonly IFileSystemService _fileSystemService;
		private readonly IMediator _mediator;
		private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public DeleteFile(
			IFileSystemService fileSystemService, 
			IMediator mediator,
			IRavenDbMessageRepository ravenDbMessageRepository)
		{
			_fileSystemService = fileSystemService;
			_mediator = mediator;
			_ravenDbMessageRepository = ravenDbMessageRepository;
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
			if (!_mediator.FileExists(request.FilePath))
			{
				return true;
			}

			var deleteFile = _fileSystemService.DeleteFile(request.FilePath);
			if (!deleteFile)
			{
				var currentUser = _mediator.CurrentUser();
				DeleteFileAsync.QueueDeletionAndDeletePreviouslyQueued(request.FilePath, currentUser.LoginName, null, _ravenDbMessageRepository, _mediator);
			}
			return deleteFile;
		}
	}

	[UsedImplicitly]
	public sealed class DeleteFileAsync : RequestHandler<DeleteFileAsync.Request, Notification<ResultType>>
    {
        private readonly IFileSystemService _fileSystemService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public DeleteFileAsync(
			IFileSystemService fileSystemService, 
			IMediator mediator)
		{
			_fileSystemService = fileSystemService;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.DeleteFileAsync;
            public Request(string filePath)
			{
				FilePath = filePath;
			}

			public string FilePath { get; }

		}

		protected override Notification<ResultType> Handle(Request request)
		{
			if (!_mediator.FileExists(request.FilePath))
			{
				return new Notification<ResultType>{Item = ResultType.Processed};
			}

			var result = _fileSystemService.DeleteFile(request.FilePath);

			var notification = new Notification<ResultType>{Item = result ? ResultType.Processed : ResultType.ProcessAgain};
			if (!result)
			{
				notification.Add(Notification.WarningFor("Failed to delete file."));
			}

			return notification;
		}

		public static void QueueDeletionAndDeletePreviouslyQueued(string fileName, string userLoginName, DateTime? runAfter, IRavenDbMessageRepository ravenDbMessageRepository, IMediator mediator)
		{
			var existing = ravenDbMessageRepository.GetNextIgnoreRunAfter(MessagePriority.MediatRFast)
				.Where(x => x.CreatedBy == userLoginName)
				.Where(x => x.TypeOfData == typeof(Request).AssemblyQualifiedName)
				.ToList();

            if (!EnvironmentExtensions.IsProductionServer())
            {
                // we don't need to queue deletion on prod because there is a scheduled job that deletes them, and
                // having these messages in the queue clutters the messages folder all day
                ravenDbMessageRepository.Save(
                    new Request(fileName),
                    userLoginName,
                    runAfter);
            }

            foreach (var e in existing)
			{
				mediator.Send(new ProcessMessage.Request(e.Id)).Wait();
			}
		}
	}
}