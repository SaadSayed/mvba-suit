using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetSubjurisdictionDataloadCommentByKey : RequestHandler<TryGetSubjurisdictionDataloadCommentByKey.Request,SubjurisdictionDataloadComment>
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetSubjurisdictionDataloadCommentByKey(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SubjurisdictionDataloadComment>
		{
			public Request(string subjurisdictionKey)
			{
				SubjurisdictionKey = subjurisdictionKey;
			}

			public string SubjurisdictionKey { get; }
		}

		protected override SubjurisdictionDataloadComment Handle(Request request)
		{
			return Fetch(request.SubjurisdictionKey);
		}

		private SubjurisdictionDataloadComment Fetch(string subjurisdictionKey)
		{
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				return session.Load<SubjurisdictionDataloadComment>(subjurisdictionKey);
			}
		}
	}
}