using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetFormById : RequestHandler<TryGetFormById.Request, RavenForm>
	{

		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetFormById(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<RavenForm>
		{
			public Request(string formId)
			{
				FormId = formId;
			}

			public string FormId { get; }
		}

		protected override RavenForm Handle(Request request)
		{
			return _ravenDbRepository
				.Get<RavenForm>(request.FormId);
		}
	}
}