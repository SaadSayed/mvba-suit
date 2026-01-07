using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetBankruptcyCaseTaxRecordById : RequestHandler<GetBankruptcyCaseTaxRecordById.Request, BankruptcyTaxRecord>
	{	

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetBankruptcyCaseTaxRecordById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyTaxRecord>
		{
			public Request(int bankruptcyTaxRecordId)
			{
				BankruptcyTaxRecordId = bankruptcyTaxRecordId;
			}

			public int BankruptcyTaxRecordId { get; }
		}

		protected override BankruptcyTaxRecord Handle(Request request)
		{
			return _repository
				.Get<BankruptcyTaxRecord>(request.BankruptcyTaxRecordId);
		}
	}
}