using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCountyById : RequestHandler<GetCountyById.Request, County>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCountyById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<County>
		{
			public Request(int countyId)
			{
				CountyId = countyId;
			}

			public int CountyId { get; }
		}

		protected override County Handle(Request request)
		{
			return _cachingRepository
				.GetById<County>(request.CountyId);
		}
	}
}