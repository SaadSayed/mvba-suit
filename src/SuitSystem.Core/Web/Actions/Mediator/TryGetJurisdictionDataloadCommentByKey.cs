using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetJurisdictionDataloadCommentByKey : RequestHandler<TryGetJurisdictionDataloadCommentByKey.Request,JurisdictionDataloadComment>
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetJurisdictionDataloadCommentByKey(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<JurisdictionDataloadComment>
		{
			public Request(string jurisdictionKey)
			{
				JurisdictionKey = jurisdictionKey;
			}

			public string JurisdictionKey { get; }
		}

		protected override JurisdictionDataloadComment Handle(Request request)
		{
			return Fetch(request.JurisdictionKey);
		}

		private JurisdictionDataloadComment Fetch(string jurisdictionKey)
		{
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				return session.Load<JurisdictionDataloadComment>(jurisdictionKey);
			}
		}
	}
}