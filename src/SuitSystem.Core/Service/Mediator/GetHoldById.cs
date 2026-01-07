using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetHoldById : RequestHandler<GetHoldById.Request, Hold>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetHoldById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Hold>
		{
			public Request(int holdId)
			{
				HoldId = holdId;
			}

			public int HoldId { get; }
		}

		protected override Hold Handle(Request request)
		{
			return _cachingRepository
				.GetById<Hold>(request.HoldId);
		}
	}
}