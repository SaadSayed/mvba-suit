using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllCommonBankruptcyAttorneys : RequestHandler<GetAllCommonBankruptcyAttorneys.Request, List<CommonBankruptcyAttorney>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<CommonBankruptcyAttorney>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCommonBankruptcyAttorneys(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<CommonBankruptcyAttorney> Handle(Request request)
		{
			return GetCommonBankruptcyAttorneys().ToList();
		}

		private IEnumerable<CommonBankruptcyAttorney> GetCommonBankruptcyAttorneys()
		{
			return _repository
				.GetAll<CommonBankruptcyAttorney>();
		}
	}
}