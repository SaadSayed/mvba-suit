using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitAccountAuditOutputDirectory : RequestHandler<GetSuitAccountAuditOutputDirectory.Request, string>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitAccountAuditOutputDirectory(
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
			var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
			var parent = Path.GetDirectoryName(dataloadDirectory);
			// ReSharper disable once AssignNullToNotNullAttribute
			var outputDirectory = Path.Combine(parent, "SuitAccountAudit");

			_mediator.Send(new CreateDirectory.Request(outputDirectory)).Wait();
			return outputDirectory;
		}

	}
}