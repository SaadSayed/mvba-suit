using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllOffices : RequestHandler<GetAllOffices.Request, List<Office>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Office>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllOffices(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Office> Handle(Request request)
		{
			return GetOffices().ToList();
		}

		private IEnumerable<Office> GetOffices()
		{
			return _repository
				.GetAll<Office>()
				.OrderBy(x=>x.Name);
		}
	}
}