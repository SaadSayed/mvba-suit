using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCaseTractTaxRecordById : RequestHandler<GetSuitCaseTractTaxRecordById.Request, TractTaxRecord>
	{	

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseTractTaxRecordById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TractTaxRecord>
		{
			public Request(int tractTaxRecordId)
			{
				TractTaxRecordId = tractTaxRecordId;
			}

			public int TractTaxRecordId { get; }
		}

		protected override TractTaxRecord Handle(Request request)
		{
			return _repository
				.Get<TractTaxRecord>(request.TractTaxRecordId);
		}
	}
}