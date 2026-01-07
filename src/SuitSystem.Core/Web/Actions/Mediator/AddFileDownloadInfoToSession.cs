using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{

	[UsedImplicitly]
	public sealed class AddFileDownloadInfoToSession : RequestHandler<AddFileDownloadInfoToSession.Request, Alert>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public AddFileDownloadInfoToSession(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Alert>
		{
			public Request(string sessionKey, FileDownloadInfo fileDownloadInfo,
				string fileDescriptionForAlertMessage)
			{
				SessionKey = sessionKey;
				FileDownloadInfo = fileDownloadInfo;
				FileDescriptionForAlertMessage = fileDescriptionForAlertMessage;
			}

			public string SessionKey { get; }
			public FileDownloadInfo FileDownloadInfo { get; }
			public string FileDescriptionForAlertMessage { get; }
		}

		private Alert Save(string sessionKey, FileDownloadInfo fileDownloadInfo, string fileDescriptionForAlertMessage)
		{
			if (!_mediator.FileExists(fileDownloadInfo.TempFileName))
			{
				return Alert.Failure(fileDescriptionForAlertMessage+ " file was not generated...");
			}
			_mediator.Send(new AddEntryToSession.Request(sessionKey, fileDownloadInfo)).Wait();
			return Alert.Success(fileDescriptionForAlertMessage+ " file is ready to be downloaded...");
		}

		protected override Alert Handle(Request request)
		{
			return Save(
				request.SessionKey,
				request.FileDownloadInfo,
				request.FileDescriptionForAlertMessage);
		}
	}
}