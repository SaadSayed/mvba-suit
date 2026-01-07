using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetEFileTexasCaseFilingEnvelopeById : RequestHandler<GetEFileTexasCaseFilingEnvelopeById.Request, EFileTexasCaseFilingEnvelope>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetEFileTexasCaseFilingEnvelopeById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<EFileTexasCaseFilingEnvelope>
		{
			public Request(int eFileTexasCaseFilingEnvelopeId)
			{
				EFileTexasCaseFilingEnvelopeId = eFileTexasCaseFilingEnvelopeId;
			}

			public int EFileTexasCaseFilingEnvelopeId { get; }
		}

		protected override EFileTexasCaseFilingEnvelope Handle(Request request)
		{
			return _repository
				.Get<EFileTexasCaseFilingEnvelope>(request.EFileTexasCaseFilingEnvelopeId);
		}
	}
}