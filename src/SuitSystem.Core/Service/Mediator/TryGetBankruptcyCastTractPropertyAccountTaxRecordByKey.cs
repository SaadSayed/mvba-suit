using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetBankruptcyCastTractPropertyAccountTaxRecordByKey : RequestHandler<TryGetBankruptcyCastTractPropertyAccountTaxRecordByKey.Request, BankruptcyTaxRecord>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetBankruptcyCastTractPropertyAccountTaxRecordByKey(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyTaxRecord>
		{
			public Request(string key)
			{
				Key = key;
			}
			public string Key { get; }
		}

		protected override BankruptcyTaxRecord Handle(Request request)
		{
			return _repository
				.Get(new GetBankruptcyTaxRecordBySubjurisdictionKeyAndTaxYear(request.Key));
		}
	}
}