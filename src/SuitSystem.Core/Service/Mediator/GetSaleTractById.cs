using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetSaleTractById : RequestHandler<GetSaleTractById.Request, SaleTract>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSaleTractById(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SaleTract>
		{
			public Request(int saleTractId)
			{
				SaleTractId = saleTractId;
			}

			public int SaleTractId { get; }
		}


		protected override SaleTract Handle(Request request)
		{
			return _repository
				.Get<SaleTract>(request.SaleTractId);
		}
	}
}