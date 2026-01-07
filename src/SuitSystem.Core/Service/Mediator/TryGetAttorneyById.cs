using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetAttorneyById : RequestHandler<TryGetAttorneyById.Request, Attorney>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetAttorneyById(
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

        [CanBeNull]
        protected override Attorney Handle(Request request)
		{
			if (request.AttorneyId <= 0)
			{
				return null;
			}
			return _cachingRepository
				.TryGetById<Attorney>(request.AttorneyId);
		}
	}
}