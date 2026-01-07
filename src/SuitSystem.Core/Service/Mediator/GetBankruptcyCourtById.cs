using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyCourtById : RequestHandler<GetBankruptcyCourtById.Request, BankruptcyCourt>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCourtById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyCourt>
		{
			public Request(int bankruptcyCourtId)
			{
				BankruptcyCourtId = bankruptcyCourtId;
			}

			public int BankruptcyCourtId { get; }
		}

		protected override BankruptcyCourt Handle(Request request)
		{
			return _cachingRepository
				.GetById<BankruptcyCourt>(request.BankruptcyCourtId);
		}
	}
}