using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllLegalAssistantsResolveAliases : RequestHandler<GetAllLegalAssistantsResolveAliases.Request, List<LegalAssistant>>
	{

		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllLegalAssistantsResolveAliases(
			IRepository repository, 
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<LegalAssistant>>
		{
			public bool ResolveAliases { get; }

			public Request(bool resolveAliases = true)
			{
				ResolveAliases = resolveAliases;
			}
		}

		protected override List<LegalAssistant> Handle(Request request)
		{
			var enumerable = GetLegalAssistants();
			if (request.ResolveAliases)
			{
				enumerable = enumerable.Select(x => _mediator.Send(new TryResolveLegalAssistantAlias.Request(x)).Result).Distinct();
			}
			return enumerable.ToList();
		}

		private IEnumerable<LegalAssistant> GetLegalAssistants()
		{
			return _repository
				.GetAll<LegalAssistant>();
		}
	}
}