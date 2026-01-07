using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetPenaltyAndInterestRateById : RequestHandler<GetPenaltyAndInterestRateById.Request, PenaltyAndInterestRate>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetPenaltyAndInterestRateById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<PenaltyAndInterestRate>
		{
			public Request(int entityId)
			{
				PenaltyAndInterestRateId = entityId;
			}

			public int PenaltyAndInterestRateId { get; }
		}

		protected override PenaltyAndInterestRate Handle(Request request)
		{
			return _cachingRepository
				.GetById<PenaltyAndInterestRate>(request.PenaltyAndInterestRateId);
		}
	}
}