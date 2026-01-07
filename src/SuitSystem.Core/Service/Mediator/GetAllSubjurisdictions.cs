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
	public sealed class GetAllSubjurisdictions : RequestHandler<GetAllSubjurisdictions.Request, List<Subjurisdiction>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetAllSubjurisdictions(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<List<Subjurisdiction>>
		{
			public Func<Subjurisdiction, object> OrderBy { get; }
			public bool IgnoreCache { get; }

			public Request(Func<Subjurisdiction, object> orderBy = null, bool ignoreCache=false)
			{
				OrderBy = orderBy;
				IgnoreCache = ignoreCache;
			}
		}

		private IEnumerable<Subjurisdiction> GetSubjurisdictions(bool ignoreCache)
		{
			if (ignoreCache)
			{
				return _repository.GetAll<Subjurisdiction>();
			}
			return nameof(SubjurisdictionCache)
				.TryGetFromSessionStorage(() => new SubjurisdictionCache(_repository.GetAll<Subjurisdiction>(), null, hasAll: true))
				.ToList();
		}

		protected override List<Subjurisdiction> Handle(Request request)
		{
			var subjurisdictions = GetSubjurisdictions(request.IgnoreCache);

			if (!(request.OrderBy is null))
			{
				subjurisdictions = subjurisdictions.OrderBy(request.OrderBy).ToList();
			}
			return subjurisdictions.ToList();
		}
	}
}