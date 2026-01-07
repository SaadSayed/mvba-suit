using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetEFileTexasDocumentFilingById : RequestHandler<GetEFileTexasDocumentFilingById.Request, EFileTexasDocumentFiling>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetEFileTexasDocumentFilingById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<EFileTexasDocumentFiling>
		{
			public Request(int documentId)
			{
				EFileTexasDocumentId = documentId;
			}

			public int EFileTexasDocumentId { get; }
		}

		protected override EFileTexasDocumentFiling Handle(Request request)
		{
			return _repository
				.Get<EFileTexasDocumentFiling>(request.EFileTexasDocumentId);
		}
	}
}