using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCaseCaseEventById : RequestHandler<GetSuitCaseCaseEventById.Request, CaseEvent>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseCaseEventById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CaseEvent>
		{
			public Request(int caseEventId)
			{
				CaseEventId = caseEventId;
			}

			public int CaseEventId { get; }
		}

		protected override CaseEvent Handle(Request request)
		{
			return _repository
				.Get<CaseEvent>(request.CaseEventId);
		}
	}
}