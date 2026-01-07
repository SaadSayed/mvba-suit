using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetBatchByKey : RequestHandler<TryGetBatchByKey.Request, RavenBatch>
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetBatchByKey(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<RavenBatch>
		{
			public Request(string batchKey)
			{
				BatchKey = batchKey;
			}

			public string BatchKey { get; }
		}

		[CanBeNull]
		private RavenBatch Get(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}

			var batch = _ravenDbRepository.Get<RavenBatch>(key);
			return batch;
		}

		protected override RavenBatch Handle(Request request)
		{
			return Get(request.BatchKey);
		}
	}
}