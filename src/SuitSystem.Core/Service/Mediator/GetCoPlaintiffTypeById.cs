using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCoPlaintiffTypeById : RequestHandler<GetCoPlaintiffTypeById.Request, CoPlaintiffType>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCoPlaintiffTypeById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CoPlaintiffType>
		{
			public Request(int coPlaintiffTypeId)
			{
				CoPlaintiffTypeId = coPlaintiffTypeId;
			}

			public int CoPlaintiffTypeId { get; }
		}

		protected override CoPlaintiffType Handle(Request request)
		{
			return _repository
				.Get<CoPlaintiffType>(request.CoPlaintiffTypeId);
		}
	}
}