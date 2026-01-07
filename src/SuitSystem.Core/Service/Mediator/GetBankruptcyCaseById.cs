using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyCaseById : RequestHandler<GetBankruptcyCaseById.Request, BankruptcyCase>
	{	

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCaseById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyCase>
		{
			public Request(int bankruptcyCaseId)
			{
				BankruptcyCaseId = bankruptcyCaseId;
			}

			public int BankruptcyCaseId { get; }
		}

		protected override BankruptcyCase Handle(Request request)
		{
			return _repository
				.Get<BankruptcyCase>(request.BankruptcyCaseId);
		}
	}
}