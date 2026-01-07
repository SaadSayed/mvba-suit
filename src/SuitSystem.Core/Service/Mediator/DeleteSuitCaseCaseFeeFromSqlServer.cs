using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class DeleteSuitCaseCaseFeeFromSqlServer : RequestHandler<DeleteSuitCaseCaseFeeFromSqlServer.Request, Notification>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public DeleteSuitCaseCaseFeeFromSqlServer( IRepository repository )
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Notification>
		{
			public Request(CaseFee caseFee)
			{
				CaseFee = caseFee;
			}

			public CaseFee CaseFee { get; }
		}

		protected override Notification Handle(Request request)
		{
			_repository.Delete(request.CaseFee);

			return Notification.Empty;
		}
	}
}