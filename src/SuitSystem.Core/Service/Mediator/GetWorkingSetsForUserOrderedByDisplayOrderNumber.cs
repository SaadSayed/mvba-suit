using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetWorkingSetsForUserOrderedByDisplayOrderNumber : RequestHandler<GetWorkingSetsForUserOrderedByDisplayOrderNumber.Request, IOrderedEnumerable<WorkingSet>>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetWorkingSetsForUserOrderedByDisplayOrderNumber(
			IRepository repository,
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IOrderedEnumerable<WorkingSet>>
		{
			public User User { get; }

			public Request(User user=null)
			{
				User = user;
			}
		}

		protected override IOrderedEnumerable<WorkingSet> Handle(Request request)
		{
			return GetWorkingSets(request.User??_mediator.CurrentUser());
		}

		private IOrderedEnumerable<WorkingSet> GetWorkingSets([NotNull] User owner)
		{
			return _repository
                .GetAll(new GetWorkingSetByUserQuery(owner))
                .Where(workingSet => !(workingSet.WorkingSetType.GetWorkingSetContainer(_mediator, workingSet.ReferenceId) is null)) // only show those for which the corresponding list object exists
                .OrderBy(x => x.DisplayOrderNumber);
		}
	}
}