using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetOfficeById : RequestHandler<GetOfficeById.Request, Office>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetOfficeById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Office>
		{
			public Request(int officeId)
			{
				OfficeId = officeId;
			}

			public int OfficeId { get; }
		}

		protected override Office Handle(Request request)
		{
			return _cachingRepository
				.GetById<Office>(request.OfficeId);
		}
	}
}