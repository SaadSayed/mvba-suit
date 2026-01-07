using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCommonDefendantById : RequestHandler<GetCommonDefendantById.Request, CommonDefendant>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCommonDefendantById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CommonDefendant>
		{
			public Request(int commonDefendantId)
			{
				CommonDefendantId = commonDefendantId;
			}

			public int CommonDefendantId { get; }
		}

		protected override CommonDefendant Handle(Request request)
		{
			return _repository
				.Get<CommonDefendant>(request.CommonDefendantId);
		}
	}
}