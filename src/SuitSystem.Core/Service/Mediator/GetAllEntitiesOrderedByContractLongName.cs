using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllEntitiesOrderedByContractLongName : RequestHandler<GetAllEntitiesOrderedByContractLongName.Request, List<Entity>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Entity>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllEntitiesOrderedByContractLongName(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Entity> Handle(Request request)
		{
			return GetEntities().ToList();
		}

		private IEnumerable<Entity> GetEntities()
		{
			return _repository
				.GetAll<Entity>()
				.OrderBy(x=>x.ContractLongName);
		}
	}
}