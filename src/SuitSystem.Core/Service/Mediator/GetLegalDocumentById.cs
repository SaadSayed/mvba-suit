using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetLegalDocumentById : RequestHandler<GetLegalDocumentById.Request, LegalDocument>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetLegalDocumentById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<LegalDocument>
		{
			public Request(int legalDocumentId)
			{
				LegalDocumentId = legalDocumentId;
			}

			public int LegalDocumentId { get; }
		}

		protected override LegalDocument Handle(Request request)
		{
			return _repository
				.Get<LegalDocument>(request.LegalDocumentId);
		}
	}
}