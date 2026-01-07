using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllCommonDefendants : RequestHandler<GetAllCommonDefendants.Request, List<CommonDefendant>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<CommonDefendant>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCommonDefendants(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<CommonDefendant> Handle(Request request)
		{
			return GetCommonDefendants().ToList();
		}

		private IEnumerable<CommonDefendant> GetCommonDefendants()
		{
			return _repository
				.GetAll<CommonDefendant>();
		}
	}
}