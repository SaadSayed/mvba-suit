using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllBankruptcyCourts : RequestHandler<GetAllBankruptcyCourts.Request, List<BankruptcyCourt>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllBankruptcyCourts(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<BankruptcyCourt>>
		{
		}

		protected override List<BankruptcyCourt> Handle(Request request)
		{
			return GetBankruptcyCourts().ToList();
		}

		private IEnumerable<BankruptcyCourt> GetBankruptcyCourts()
		{
			return _repository
				.GetAll<BankruptcyCourt>();
		}
	}
}