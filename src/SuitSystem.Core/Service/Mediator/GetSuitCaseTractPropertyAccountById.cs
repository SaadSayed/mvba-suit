using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseTractPropertyAccountById : RequestHandler<GetSuitCaseTractPropertyAccountById.Request, TractPropertyAccount>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseTractPropertyAccountById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TractPropertyAccount>
		{
			public Request(int tractPropertyAccountId)
			{
				TractPropertyAccountId = tractPropertyAccountId;
			}

			public int TractPropertyAccountId { get; }
		}

		protected override TractPropertyAccount Handle(Request request)
		{
			return _repository
				.Get<TractPropertyAccount>(request.TractPropertyAccountId);
		}
	}
}