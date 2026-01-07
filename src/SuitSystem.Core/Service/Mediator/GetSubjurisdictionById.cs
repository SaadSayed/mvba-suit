using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSubjurisdictionById : RequestHandler<GetSubjurisdictionById.Request, Subjurisdiction>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSubjurisdictionById(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Subjurisdiction>
		{
			public Request(int subjurisdictionId)
			{
				SubjurisdictionId = subjurisdictionId;
			}

			public int SubjurisdictionId { get; }
		}

		protected override Subjurisdiction Handle(Request request)
		{
			return _cachingRepository
				.GetById<Subjurisdiction>(request.SubjurisdictionId);
		}
	}
}