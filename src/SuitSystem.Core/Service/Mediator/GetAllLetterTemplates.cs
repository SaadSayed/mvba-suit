using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllLetterTemplates : RequestHandler<GetAllLetterTemplates.Request, List<RavenLetterTemplate>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<RavenLetterTemplate>>
		{
		}

		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllLetterTemplates(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		protected override List<RavenLetterTemplate> Handle(Request request)
		{
			return GetLetterTemplates().ToList();
		}

		private IEnumerable<RavenLetterTemplate> GetLetterTemplates()
		{
            List<RavenLetterTemplate> ravenLetterTemplates;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenLetterTemplate>(session);
                ravenLetterTemplates = session.GetAllFrom(query)
                    .ToList();
            }
            return ravenLetterTemplates
                .OrderBy(x => !x.Active)
                .ThenBy(x => x.DisplayOrderNumber)
                .ToList();
		}
    }
}