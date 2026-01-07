using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetWorkingSetsByReferenceId : RequestHandler<GetWorkingSetsByReferenceId.Request, IEnumerable<WorkingSet>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetWorkingSetsByReferenceId(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IEnumerable<WorkingSet>>
		{
			public int ReferenceId { get; }

			public Request(int referenceId)
			{
				ReferenceId = referenceId;
			}
		}

		protected override IEnumerable<WorkingSet> Handle(Request request)
		{
			return _repository.GetAll(new Domain.Query.GetWorkingSetByReferenceId(request.ReferenceId));
		}
	}
}