using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCasePartyById : RequestHandler<GetSuitCasePartyById.Request, Party>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCasePartyById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Party>
		{
			public Request(int partyId)
			{
				PartyId = partyId;
			}

			public int PartyId { get; }
		}

		protected override Party Handle(Request request)
		{
			return _repository
				.Get<Party>(request.PartyId);
		}
	}
}