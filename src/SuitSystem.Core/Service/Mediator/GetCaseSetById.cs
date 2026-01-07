using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetCaseSetById : RequestHandler<GetCaseSetById.Request, CaseSet>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCaseSetById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CaseSet>
		{
			public Request(int caseSetId)
			{
				CaseSetId = caseSetId;
			}

			public int CaseSetId { get; }
		}

		protected override CaseSet Handle(Request request)
		{
			return _repository
				.Get<CaseSet>(request.CaseSetId);
		}
	}
}