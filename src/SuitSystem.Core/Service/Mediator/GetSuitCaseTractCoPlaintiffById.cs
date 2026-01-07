using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseTractCoPlaintiffById : RequestHandler<GetSuitCaseTractCoPlaintiffById.Request, TractCoPlaintiff>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseTractCoPlaintiffById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TractCoPlaintiff>
		{
			public Request(int tractCoPlaintiffId)
			{
				TractCoPlaintiffId = tractCoPlaintiffId;
			}

			public int TractCoPlaintiffId { get; }
		}

		protected override TractCoPlaintiff Handle(Request request)
		{
			return _repository
				.Get<TractCoPlaintiff>(request.TractCoPlaintiffId);
		}
	}
}