using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetBankruptcyCasePacerNameCorrectionById : RequestHandler<GetBankruptcyCasePacerNameCorrectionById.Request, BankruptcyPacerNameCorrection>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCasePacerNameCorrectionById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyPacerNameCorrection>
		{
			public Request(int bankruptcyPacerNameCorrectionId)
			{
				BankruptcyPacerNameCorrectionId = bankruptcyPacerNameCorrectionId;
			}

			public int BankruptcyPacerNameCorrectionId { get; }
		}

		protected override BankruptcyPacerNameCorrection Handle(Request request)
		{
			return _repository
				.Get<BankruptcyPacerNameCorrection>(request.BankruptcyPacerNameCorrectionId);
		}
	}
}