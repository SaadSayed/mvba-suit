using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSaleById : RequestHandler<GetSaleById.Request, Sale>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSaleById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Sale>
		{
			public Request(int saleId)
			{
				SaleId = saleId;
			}

			public int SaleId { get; }
		}

		protected override Sale Handle(Request request)
		{
			return _repository
				.Get<Sale>(request.SaleId);
		}
	}
}