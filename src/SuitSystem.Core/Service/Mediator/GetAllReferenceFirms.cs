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
	public sealed class GetAllReferenceFirms : RequestHandler<GetAllReferenceFirms.Request, List<RavenReferenceFirm>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<RavenReferenceFirm>>
		{
			public bool ActiveOnly { get; }

			public Request(bool activeOnly = true)
			{
				ActiveOnly = activeOnly;
			}
		}


		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllReferenceFirms(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		protected override List<RavenReferenceFirm> Handle(Request request)
		{
			return GetReferenceFirms(request.ActiveOnly).ToList();
		}

		private IEnumerable<RavenReferenceFirm> GetReferenceFirms(bool activeOnly)
		{

			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = _ravenDbRepository.Query<RavenReferenceFirm, ReferenceFirmSearchIndex>(session);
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