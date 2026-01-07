using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyAttorneyById : RequestHandler<GetBankruptcyAttorneyById.Request, BankruptcyAttorney>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyAttorneyById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyAttorney>
		{
			public Request(int bankruptcyAttorneyId)
			{
				BankruptcyAttorneyId = bankruptcyAttorneyId;
			}

			public int BankruptcyAttorneyId { get; }
		}

		protected override BankruptcyAttorney Handle(Request request)
		{
			return _repository
				.Get<BankruptcyAttorney>(request.BankruptcyAttorneyId);
		}
	}
}