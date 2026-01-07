using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseDefendantById : RequestHandler<GetSuitCaseDefendantById.Request, Defendant>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseDefendantById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Defendant>
		{
			public Request(int defendantId)
			{
				DefendantId = defendantId;
			}

			public int DefendantId { get; }
		}

		protected override Defendant Handle(Request request)
		{
			return _repository
				.Get<Defendant>(request.DefendantId);
		}
	}
}