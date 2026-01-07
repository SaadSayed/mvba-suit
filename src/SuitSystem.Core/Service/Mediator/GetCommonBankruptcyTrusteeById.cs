using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCommonBankruptcyTrusteeById : RequestHandler<GetCommonBankruptcyTrusteeById.Request, CommonBankruptcyTrustee>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCommonBankruptcyTrusteeById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CommonBankruptcyTrustee>
		{
			public Request(int commonBankruptcyTrusteeId)
			{
				CommonBankruptcyTrusteeId = commonBankruptcyTrusteeId;
			}

			public int CommonBankruptcyTrusteeId { get; }
		}

		protected override CommonBankruptcyTrustee Handle(Request request)
		{
			return _repository
				.Get<CommonBankruptcyTrustee>(request.CommonBankruptcyTrusteeId);
		}
	}
}