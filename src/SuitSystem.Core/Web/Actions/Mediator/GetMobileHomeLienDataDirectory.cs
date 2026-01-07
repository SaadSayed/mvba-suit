using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetMobileHomeLienDataDirectory : RequestHandler<GetMobileHomeLienDataDirectory.Request, string>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetMobileHomeLienDataDirectory(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<string>
		{
		}

		protected override string Handle(Request request)
		{
			return GetMobileHomeLienDataPath();
		}

		private string GetMobileHomeLienDataPath()
		{
            var mobileHomeLienDataDirectory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.MobileHomeLienDataDirectory);
            _mediator.Send(new CreateDirectory.Request(mobileHomeLienDataDirectory)).Wait();
			return mobileHomeLienDataDirectory;
		}

	}
}