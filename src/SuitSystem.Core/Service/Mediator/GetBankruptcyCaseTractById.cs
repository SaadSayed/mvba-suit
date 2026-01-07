using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyCaseTractById : RequestHandler<GetBankruptcyCaseTractById.Request, BankruptcyTract>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCaseTractById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyTract>
		{
			public Request(int bankruptcyTractId)
			{
				BankruptcyTractId = bankruptcyTractId;
			}

			public int BankruptcyTractId { get; }
		}

		protected override BankruptcyTract Handle(Request request)
		{
			return _repository
				.Get<BankruptcyTract>(request.BankruptcyTractId);
		}
	}
}