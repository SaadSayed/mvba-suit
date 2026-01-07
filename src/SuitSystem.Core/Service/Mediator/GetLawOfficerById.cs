using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetLawOfficerById : RequestHandler<GetLawOfficerById.Request, LawOfficer>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetLawOfficerById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<LawOfficer>
		{
			public Request(int lawOfficerId)
			{
				LawOfficerId = lawOfficerId;
			}

			public int LawOfficerId { get; }
		}

		protected override LawOfficer Handle(Request request)
		{
			return _cachingRepository
				.GetById<LawOfficer>(request.LawOfficerId);
		}
	}
}