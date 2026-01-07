using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllReferenceFirmAttorneys : RequestHandler<GetAllReferenceFirmAttorneys.Request, List<RavenReferenceFirmAttorney>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<RavenReferenceFirmAttorney>>
		{
			public bool ActiveOnly { get; }

			public Request(bool activeOnly = true)
			{
				ActiveOnly = activeOnly;
			}
		}


		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllReferenceFirmAttorneys(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		protected override List<RavenReferenceFirmAttorney> Handle(Request request)
		{
			return GetAll(request.ActiveOnly).ToList();
		}

		private IEnumerable<RavenReferenceFirmAttorney> GetAll(bool activeOnly)
		{

			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = _ravenDbRepository.Query<RavenReferenceFirmAttorney, ReferenceFirmAttorneySearchIndex>(session);
				if (activeOnly)
				{
					query = query.Where(x => !x.Inactive);
				}
				var result = session.GetAllFrom(query)
					.ToList();
				return result;
			}
		}
	}
}