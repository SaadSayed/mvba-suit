using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllBankruptcyPacerNameCorrections : RequestHandler<GetAllBankruptcyPacerNameCorrections.Request, List<BankruptcyPacerNameCorrection>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<BankruptcyPacerNameCorrection>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllBankruptcyPacerNameCorrections(
			IRepository repository)
		{
			_repository = repository;
		}

		protected override List<BankruptcyPacerNameCorrection> Handle(Request request)
		{
			return GetBankruptcyPacerNameCorrections().ToList();
		}

		private IEnumerable<BankruptcyPacerNameCorrection> GetBankruptcyPacerNameCorrections()
		{
			return _repository
				.GetAll<BankruptcyPacerNameCorrection>();
		}
	}
}