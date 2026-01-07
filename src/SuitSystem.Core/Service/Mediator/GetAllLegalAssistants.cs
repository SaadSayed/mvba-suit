using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllLegalAssistants : RequestHandler<GetAllLegalAssistants.Request, List<LegalAssistant>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<LegalAssistant>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllLegalAssistants(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<LegalAssistant> Handle(Request request)
		{
			return GetLegalAssistants().OrderBy(x=>x.Name).ToList();
		}

		private IEnumerable<LegalAssistant> GetLegalAssistants()
		{
			return _repository
				.GetAll<LegalAssistant>();
		}
	}
}