using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllActiveSuitLegalAssistants : RequestHandler<GetAllActiveSuitLegalAssistants.Request, List<LegalAssistant>>
	{

		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllActiveSuitLegalAssistants(
			IRepository repository, 
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<LegalAssistant>>
		{
			public Func<LegalAssistant, object> OrderBy { get; }
			public LegalAssistant Include { get; }

			public Request(Func<LegalAssistant, object> orderBy = null, LegalAssistant include = null)
			{
				OrderBy = orderBy;
				Include = include;
			}
		}

		protected override List<LegalAssistant> Handle(Request request)
		{
			var enumerable = GetActiveLegalAssistants();
			if (!(request.Include is null))
			{
				enumerable = enumerable.Concat(new []{_mediator.Send(new TryResolveLegalAssistantAlias.Request(request.Include)).Result})
					.Distinct();
			}
			if (!(request.OrderBy is null))
			{
				enumerable = enumerable.OrderBy(request.OrderBy);
			}
			return enumerable.ToList();
		}

		private IEnumerable<LegalAssistant> GetActiveLegalAssistants()
		{
			return _repository
				.GetAll<LegalAssistant>()
				.Where(x=>x.Active)
				.Where(x => x.Alias is null);
		}
	}
}