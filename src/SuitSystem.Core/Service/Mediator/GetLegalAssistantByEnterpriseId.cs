using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetLegalAssistantByEnterpriseId : RequestHandler<GetLegalAssistantByEnterpriseId.Request, LegalAssistant>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetLegalAssistantByEnterpriseId(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<LegalAssistant>
		{
			public Request(int legalAssistantEnterpriseId)
			{
				LegalAssistantEnterpriseId = legalAssistantEnterpriseId;
			}

			public int LegalAssistantEnterpriseId { get; }
		}

		protected override LegalAssistant Handle(Request request)
		{
			return _repository.TryGet(new SuitSystem.Core.Domain.Query.GetLegalAssistantByEnterpriseId(request.LegalAssistantEnterpriseId));
		}
	}
}