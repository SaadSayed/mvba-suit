using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetAllJurisdictions : RequestHandler<GetAllJurisdictions.Request, IReadOnlyList<Jurisdiction>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllJurisdictions(
			IRepository repository)
		{
			_repository = repository;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IReadOnlyList<Jurisdiction>>
		{
			public Request(bool ignoreCache=false)
			{
				IgnoreCache = ignoreCache;
			}

			public bool IgnoreCache { get; }
		}

		private IReadOnlyList<Jurisdiction> GetJurisdictions(bool ignoreCache)
		{
			if (ignoreCache)
			{
				return _repository.GetAll<Jurisdiction>();
			}
			var jurisdictionCache = nameof(JurisdictionCache)
				.TryGetFromSessionStorage(() => new JurisdictionCache(_repository.GetAll<Jurisdiction>(), null, hasAll: true));
			return jurisdictionCache.ToList();
		}

		protected override IReadOnlyList<Jurisdiction> Handle(Request request)
		{
			var jurisdictions = GetJurisdictions(request.IgnoreCache);
			return jurisdictions;
		}
	}
}