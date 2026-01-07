using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllClaimants : RequestHandler<GetAllClaimants.Request, List<Claimant>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Claimant>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllClaimants(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Claimant> Handle(Request request)
		{
			return GetClaimants().ToList();
		}

		private IEnumerable<Claimant> GetClaimants()
		{
			return _repository
				.GetAll<Claimant>();
		}
	}
}