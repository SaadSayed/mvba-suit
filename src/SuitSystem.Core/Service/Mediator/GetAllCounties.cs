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
	public sealed class GetAllCounties : RequestHandler<GetAllCounties.Request, List<County>>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<County>>
		{
			public Request(Func<County, object> orderBy = null, bool ignoreCache = false)
			{
				OrderBy = orderBy;
				IgnoreCache = ignoreCache;
			}

			public Func<County,object> OrderBy { get; }
			public bool IgnoreCache { get; }
		}

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllCounties(
			IRepository repository)
		{
			_repository = repository;
		}

		private IEnumerable<County> GetCounties(bool ignoreCache)
		{
			if (ignoreCache)
			{
				return _repository.GetAll<County>();
			}
			var countyCache = nameof(CountyCache)
				.TryGetFromSessionStorage(() => new CountyCache(_repository.GetAll<County>().Where(x => x.Name != "dummy" || !Common.EnvironmentExtensions.IsProductionServer()), null, hasAll: true));
			return countyCache.ToList();
		}

		protected override List<County> Handle(Request request)
		{
			var messageOrderBy = request.OrderBy ?? (x => x.Name);
			var counties = GetCounties(request.IgnoreCache).OrderBy(messageOrderBy).ToList();
			return counties;
		}
	}
}