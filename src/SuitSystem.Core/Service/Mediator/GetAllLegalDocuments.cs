using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllLegalDocuments : RequestHandler<GetAllLegalDocuments.Request, List<LegalDocument>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<LegalDocument>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllLegalDocuments(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<LegalDocument> Handle(Request request)
		{
			return GetLegalDocuments().ToList();
		}

		private IEnumerable<LegalDocument> GetLegalDocuments()
		{
			return _repository
				.GetAll<LegalDocument>();
		}
	}
}