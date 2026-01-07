using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseTractById : RequestHandler<GetSuitCaseTractById.Request, Tract>
	{	
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseTractById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Tract>
		{
			public Request(int tractId)
			{
				TractId = tractId;
			}

			public int TractId { get; }
		}

		protected override Tract Handle(Request request)
		{
			return _repository
				.Get<Tract>(request.TractId);
		}
	}
}