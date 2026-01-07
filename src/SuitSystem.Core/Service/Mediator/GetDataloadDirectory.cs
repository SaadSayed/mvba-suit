using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetDataloadDirectory : RequestHandler<GetDataloadDirectory.Request, string>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetDataloadDirectory(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
		}

		protected override string Handle(Request request)
		{
			return GetDataloadDirectoryPath();
		}

		private string GetDataloadDirectoryPath()
		{
			var applicationDirectory = PathUtility.SuitSystemWeb;
			var configDataloadDirectory = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.Dataload.SuitSystemClientDataloadDirectory);

			var dataloadDirectory = Path.Combine(applicationDirectory, configDataloadDirectory);

			_mediator.Send(new CreateDirectory.Request(dataloadDirectory)).Wait();
			return dataloadDirectory;
		}

	}
}