using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSaleEventById : RequestHandler<GetSaleEventById.Request, SaleEvent>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSaleEventById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SaleEvent>
		{
			public Request(int saleEventId)
			{
				SaleEventId = saleEventId;
			}

			public int SaleEventId { get; }
		}

		protected override SaleEvent Handle(Request request)
		{
			return _repository
				.Get<SaleEvent>(request.SaleEventId);
		}
	}
}