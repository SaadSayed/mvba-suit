using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetAllHolds : RequestHandler<GetAllHolds.Request, IList<Hold>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllHolds(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<Hold>>
		{
			public Func<Hold, object> OrderBy { get; }
			public bool IgnoreCache { get; }

			public Request(Func<Hold,object> orderBy = null, bool ignoreCache = false)
			{
				OrderBy = orderBy;
				IgnoreCache = ignoreCache;
			}
		}

		private IEnumerable<Hold> GetHolds(bool ignoreCache)
		{
			if (ignoreCache)
			{
				return _repository.GetAll<Hold>();
			}
			var holds = nameof(HoldCache)
				.TryGetFromSessionStorage(() => new HoldCache(_repository.GetAll<Hold>(), null, hasAll: true))
				.ToList();
			return holds;
		}

		protected override IList<Hold> Handle(Request request)
		{
			var holds = GetHolds(request.IgnoreCache);
			if (!(request.OrderBy is null))
			{
				holds = holds.OrderBy(request.OrderBy);
			}
			return holds.ToList();
		}
	}
}