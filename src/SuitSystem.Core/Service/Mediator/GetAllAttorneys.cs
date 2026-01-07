using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllAttorneys : RequestHandler<GetAllAttorneys.Request, List<Attorney>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllAttorneys(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Attorney>>
		{
		}

		protected override List<Attorney> Handle(Request request)
		{
			return GetAttorneys().ToList();
		}

		private IEnumerable<Attorney> GetAttorneys()
		{
			return _repository
				.GetAll<Attorney>();
		}
	}
}