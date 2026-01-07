using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseDefendantCitationAnswerById : RequestHandler<GetSuitCaseDefendantCitationAnswerById.Request, Answer>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseDefendantCitationAnswerById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Answer>
		{
			public Request(int answerId)
			{
				AnswerId = answerId;
			}

			public int AnswerId { get; }
		}

		protected override Answer Handle(Request request)
		{
			return _repository
				.Get<Answer>(request.AnswerId);
		}
	}
}