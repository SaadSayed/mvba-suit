using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCommonBankruptcyAttorneyById : RequestHandler<GetCommonBankruptcyAttorneyById.Request, CommonBankruptcyAttorney>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCommonBankruptcyAttorneyById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CommonBankruptcyAttorney>
		{
			public Request(int commonBankruptcyAttorneyId)
			{
				CommonBankruptcyAttorneyId = commonBankruptcyAttorneyId;
			}

			public int CommonBankruptcyAttorneyId { get; }
		}

		protected override CommonBankruptcyAttorney Handle(Request request)
		{
			return _repository
				.Get<CommonBankruptcyAttorney>(request.CommonBankruptcyAttorneyId);
		}
	}
}