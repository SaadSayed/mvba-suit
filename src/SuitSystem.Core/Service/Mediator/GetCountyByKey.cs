using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetCountyByKey : RequestHandler<GetCountyByKey.Request, County>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCountyByKey(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<County>
		{
			public Request(string countyKey)
			{
				CountyKey = countyKey;
			}

			public string CountyKey { get; }
		}

		protected override County Handle(Request request)
		{
			return _cachingRepository
				.GetByKey<County>(request.CountyKey);
		}
	}
}