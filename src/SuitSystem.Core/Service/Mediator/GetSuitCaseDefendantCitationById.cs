using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCaseDefendantCitationById : RequestHandler<GetSuitCaseDefendantCitationById.Request, Citation>
	{	
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseDefendantCitationById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Citation>
		{
			public Request(int citationId)
			{
				CitationId = citationId;
			}

			public int CitationId { get; }
		}

		protected override Citation Handle(Request request)
		{
			return _repository
				.Get<Citation>(request.CitationId);
		}
	}
}