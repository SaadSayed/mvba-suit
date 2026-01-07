using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetUserLegalDocumentsDirectory : RequestHandler<GetUserLegalDocumentsDirectory.Request, string>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetUserLegalDocumentsDirectory(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override string Handle(Request request)
		{
			return GetUserDirectoryPath(request.UserLoginName??_mediator.CurrentUser().LoginName);
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
			public Request(string userLoginNameLoginName=null)
			{
				UserLoginName = userLoginNameLoginName;
			}

			public string UserLoginName { get; }
		}

		private string GetUserDirectoryPath(string userLoginName)
		{
			var fullLegalDocumentsDirectory = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SuitSystem.LegalDocumentsDirectory);

			var userDirectoryPath = Path.Combine(fullLegalDocumentsDirectory, userLoginName);

			try
			{
				_mediator.Send(new CreateDirectory.Request(userDirectoryPath)).Wait();
			}
			catch (Exception exception)
			{
				throw new ArgumentException("Could not create user documents directory: "+userDirectoryPath+" - "+exception.Message);
			}
			return userDirectoryPath;
		}

	}
}