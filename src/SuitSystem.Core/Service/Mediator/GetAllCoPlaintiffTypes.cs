using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllCoPlaintiffTypes : RequestHandler<GetAllCoPlaintiffTypes.Request, List<CoPlaintiffType>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<CoPlaintiffType>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCoPlaintiffTypes(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<CoPlaintiffType> Handle(Request request)
		{
			return GetCoPlaintiffTypes().ToList();
		}

		private IEnumerable<CoPlaintiffType> GetCoPlaintiffTypes()
		{
			return _repository
				.GetAll<CoPlaintiffType>();
		}
	}
}