using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{

	[UsedImplicitly]
	public sealed class GetActiveMassMailLetterTemplatesOrderedByDisplayOrderNumber : RequestHandler<GetActiveMassMailLetterTemplatesOrderedByDisplayOrderNumber.Request, IOrderedEnumerable<RavenLetterTemplate>>
	{

		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetActiveMassMailLetterTemplatesOrderedByDisplayOrderNumber(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IOrderedEnumerable<RavenLetterTemplate>>
		{

		}

		protected override IOrderedEnumerable<RavenLetterTemplate> Handle(Request request)
		{
			return Get();
		}

		private IOrderedEnumerable<RavenLetterTemplate> Get()
		{
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				return session.Query<RavenLetterTemplate>().ToList()
					.Where(x => x.Active)
					.OrderBy(x => x.DisplayOrderNumber);
			}
		}

	}
}