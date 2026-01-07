using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCommonCoPlaintiffById : RequestHandler<GetCommonCoPlaintiffById.Request, CommonCoPlaintiff>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCommonCoPlaintiffById(
			IRepository repository)
		{
			_repository = repository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CommonCoPlaintiff>
		{
			public Request(int commonCoPlaintiffId)
			{
				CommonCoPlaintiffId = commonCoPlaintiffId;
			}

			public int CommonCoPlaintiffId { get; }
		}

		protected override CommonCoPlaintiff Handle(Request request)
		{
			return _repository
				.Get<CommonCoPlaintiff>(request.CommonCoPlaintiffId);
		}
	}
}