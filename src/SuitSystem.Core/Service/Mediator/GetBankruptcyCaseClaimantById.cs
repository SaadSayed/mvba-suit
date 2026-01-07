using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyCaseClaimantById : RequestHandler<GetBankruptcyCaseClaimantById.Request, Claimant>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCaseClaimantById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Claimant>
		{
			public Request(int claimantId)
			{
				ClaimantId = claimantId;
			}

			public int ClaimantId { get; }
		}

		protected override Claimant Handle(Request request)
		{
			return _repository
				.Get<Claimant>(request.ClaimantId);
		}
	}
}