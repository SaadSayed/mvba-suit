using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryGetOfficeByKey : RequestHandler<TryGetOfficeByKey.Request, Office>
	{

		private readonly ICachingRepository _cachingRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryGetOfficeByKey(
			ICachingRepository cachingRepository)
		{
			_cachingRepository = cachingRepository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Office>
		{
			public Request(string officeKey)
			{
				OfficeKey = officeKey;
			}

			public string OfficeKey { get; }
		}

		protected override Office Handle(Request request)
		{
			return LoadOffice(request.OfficeKey);
		}

        [CanBeNull]
        private Office LoadOffice([CanBeNull] string officeKey)
		{
			if (string.IsNullOrEmpty(officeKey) || officeKey.Trim().Length == 0)
			{
				return null;
			}

			var result = _cachingRepository.TryGetByKey<Office>(officeKey);
			return result;
		}
	}
}