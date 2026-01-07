using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetEntityById : RequestHandler<GetEntityById.Request, Entity>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetEntityById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Entity>
		{
			public Request(int entityId)
			{
				EntityId = entityId;
			}

			public int EntityId { get; }
		}

		protected override Entity Handle(Request request)
		{
			return _cachingRepository
				.GetById<Entity>(request.EntityId);
		}
	}
}