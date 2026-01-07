using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetEFileTexasDocumentById : RequestHandler<GetEFileTexasDocumentById.Request, EFileTexasDocument>
	{
		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetEFileTexasDocumentById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<EFileTexasDocument>
		{
			public Request(int documentId)
			{
				EFileTexasDocumentId = documentId;
			}

			public int EFileTexasDocumentId { get; }
		}

		protected override EFileTexasDocument Handle(Request request)
		{
			return _cachingRepository
				.GetById<EFileTexasDocument>(request.EFileTexasDocumentId);
		}
	}
}