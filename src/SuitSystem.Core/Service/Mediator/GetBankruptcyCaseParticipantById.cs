using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyCaseParticipantById : RequestHandler<GetBankruptcyCaseParticipantById.Request, Participant>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCaseParticipantById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Participant>
		{
			public Request(int participantId)
			{
				ParticipantId = participantId;
			}

			public int ParticipantId { get; }
		}

		protected override Participant Handle(Request request)
		{
			return _repository
				.Get<Participant>(request.ParticipantId);
		}
	}
}