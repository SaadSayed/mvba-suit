using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllPenaltyAndInterestRates : RequestHandler<GetAllPenaltyAndInterestRates.Request, IReadOnlyList<PenaltyAndInterestRate>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IReadOnlyList<PenaltyAndInterestRate>>
		{
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllPenaltyAndInterestRates(
			IRepository repository)
		{
			_repository = repository;
		}

		private IReadOnlyList<PenaltyAndInterestRate> GetPenaltyAndInterestRates()
		{
			return _repository
				.GetAll<PenaltyAndInterestRate>();
		}

		protected override IReadOnlyList<PenaltyAndInterestRate> Handle(Request request)
		{
			return GetPenaltyAndInterestRates();
		}
	}
}