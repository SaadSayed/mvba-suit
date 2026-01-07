using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetBankruptcyCaseEventById : RequestHandler<GetBankruptcyCaseEventById.Request, BankruptcyCaseEvent>
	{	

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCaseEventById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyCaseEvent>
		{
			public Request(int bankruptcyCaseEventId)
			{
				BankruptcyCaseEventId = bankruptcyCaseEventId;
			}

			public int BankruptcyCaseEventId { get; }
		}

		protected override BankruptcyCaseEvent Handle(Request request)
		{
			return _repository
				.Get<BankruptcyCaseEvent>(request.BankruptcyCaseEventId);
		}
	}
}