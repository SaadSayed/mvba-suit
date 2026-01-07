using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllSales : RequestHandler<GetAllSales.Request, List<Sale>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Sale>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllSales(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Sale> Handle(Request request)
		{
			return GetSales().ToList();
		}

		private IEnumerable<Sale> GetSales()
		{
			return _repository
				.GetAll<Sale>();
		}
	}
}