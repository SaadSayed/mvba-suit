using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCommonServicePartyById : RequestHandler<GetCommonServicePartyById.Request, CommonServiceParty>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCommonServicePartyById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CommonServiceParty>
		{
			public Request(int commonServicePartyId)
			{
				CommonServicePartyId = commonServicePartyId;
			}

			public int CommonServicePartyId { get; }
		}

		protected override CommonServiceParty Handle(Request request)
		{
			return _repository
				.Get<CommonServiceParty>(request.CommonServicePartyId);
		}
	}
}