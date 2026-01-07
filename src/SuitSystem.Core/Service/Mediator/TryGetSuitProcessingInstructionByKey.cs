using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetSuitProcessingInstructionByKey : RequestHandler<TryGetSuitProcessingInstructionByKey.Request, SuitProcessingInstruction>
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetSuitProcessingInstructionByKey(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SuitProcessingInstruction>
		{
			public Request(string jurisdictionKey)
			{
				JurisdictionKey = jurisdictionKey;
			}

			public string JurisdictionKey { get; }
		}

		protected override SuitProcessingInstruction Handle(Request request)
		{
			return Fetch(request.JurisdictionKey);
		}

		private SuitProcessingInstruction Fetch(string jurisdictionKey)
		{
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				return session.Load<SuitProcessingInstruction>(jurisdictionKey);
			}
		}
	}
}