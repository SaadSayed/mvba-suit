using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseCaseFeeById : RequestHandler<GetSuitCaseCaseFeeById.Request, CaseFee>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseCaseFeeById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CaseFee>
		{
			public Request(int caseFeeId)
			{
				CaseFeeId = caseFeeId;
			}

			public int CaseFeeId { get; }
		}

		protected override CaseFee Handle(Request request)
		{
			return _repository
				.Get<CaseFee>(request.CaseFeeId);
		}
	}
}