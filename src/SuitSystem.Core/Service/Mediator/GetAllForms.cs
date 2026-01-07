using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllForms : RequestHandler<GetAllForms.Request, List<RavenForm>>
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllForms(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		protected override List<RavenForm> Handle(Request request)
		{
			return GetForms().ToList();
		}

		private IEnumerable<RavenForm> GetForms()
		{
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				return _ravenDbRepository.Query<RavenForm>(session).ToList();
			}
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<RavenForm>>
		{
		}
	}
}