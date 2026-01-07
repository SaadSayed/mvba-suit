using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAttorneyById : RequestHandler<GetAttorneyById.Request, Attorney>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAttorneyById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Attorney>
		{
			public Request(int attorneyId)
			{
				AttorneyId = attorneyId;
			}

			public int AttorneyId { get; }
		}

		protected override Attorney Handle(Request request)
		{
			return _cachingRepository
				.GetById<Attorney>(request.AttorneyId);
		}
	}
}