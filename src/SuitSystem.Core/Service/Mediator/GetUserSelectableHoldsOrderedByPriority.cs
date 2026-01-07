using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetUserSelectableHoldsOrderedByPriority : RequestHandler<GetUserSelectableHoldsOrderedByPriority.Request, IList<Hold>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetUserSelectableHoldsOrderedByPriority(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<Hold>>
		{
		}

		protected override IList<Hold> Handle(Request request)
		{
			return _repository
					.GetAll<Hold>()
					.Where(x => !x.ReportingOnly)
					.OrderBy(x => x.Priority)
					.ToList();
		}
	}
}