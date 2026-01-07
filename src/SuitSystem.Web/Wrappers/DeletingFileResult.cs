using System;
using System.Diagnostics;
using System.Threading;
using System.Web;
using System.Web.Mvc;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Service;

namespace SuitSystem.Web.Wrappers
{
	public class DeletingFileResult : FilePathResult
	{
		private static readonly ILog developerErrorLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
		private readonly IMediator _mediator;

        [DebuggerStepThrough]
		public DeletingFileResult(string fileName, string contentType, string downloadName, IMediator mediator)
			: base(fileName, contentType)
		{
			_mediator = mediator;
			FileDownloadName = downloadName;
		}

		private void DeleteTheFile()
		{
			new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(10));
			try
			{
				_mediator.Send(new DeletePhysicalFile.Request(FileName)).Wait();
			}
			catch (Exception innerException)
			{
				developerErrorLogger.Error($"Caught exception deleting file: {FileName}", innerException);
			}
		}

		protected override void WriteFile(HttpResponseBase response)
		{
			base.WriteFile(response);
			var thread = new Thread(DeleteTheFile);
			thread.Start();
		}
	}
}