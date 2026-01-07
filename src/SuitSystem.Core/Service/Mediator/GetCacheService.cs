using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Services;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCacheService : RequestHandler<GetCacheService.Request, CacheService>
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCacheService(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CacheService>
		{
		}

		protected override CacheService Handle(Request request)
		{
			var cacheDirectory = _mediator.Send(new GetEFileTexasCodeCachePath.Request()).Result;
			Directory.CreateDirectory(cacheDirectory);
			return new CacheService(cacheDirectory, _mediator);
		}
	}
}