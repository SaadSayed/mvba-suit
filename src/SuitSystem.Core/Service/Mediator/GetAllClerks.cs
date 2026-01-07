using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllClerks : RequestHandler<GetAllClerks.Request, List<Clerk>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Clerk>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllClerks(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<Clerk> Handle(Request request)
		{
			return GetClerks().ToList();
		}

		private IEnumerable<Clerk> GetClerks()
		{
			return _repository
				.GetAll<Clerk>();
		}
	}
}