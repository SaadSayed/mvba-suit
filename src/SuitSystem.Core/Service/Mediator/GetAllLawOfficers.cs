using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllLawOfficers : RequestHandler<GetAllLawOfficers.Request, List<LawOfficer>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<LawOfficer>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllLawOfficers(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<LawOfficer> Handle(Request request)
		{
			return GetLawOfficers().ToList();
		}

		private IEnumerable<LawOfficer> GetLawOfficers()
		{
			return _repository
				.GetAll<LawOfficer>();
		}
	}
}