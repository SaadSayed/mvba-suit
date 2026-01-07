using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCasesForSuitCaseIds : RequestHandler<GetSuitCasesForSuitCaseIds.Request, IList<Case>>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCasesForSuitCaseIds(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<Case>>
		{
			public Request([NotNull] IList<int> caseIds)
			{
				CaseIds = caseIds;
			}

			public IList<int> CaseIds { get; }
		}

		protected override IList<Case> Handle(Request request)
		{
			return Exec(
				request.CaseIds);
		}

		private Case[] Exec(IList<int> caseIds)
		{
			if (!caseIds.Any())
			{
				return Array.Empty<Case>();
			}

			return caseIds.InSetsOf(1024).SelectMany(x => _repository.GetAll(new GetMultipleDomainEntitiesById<Case>(x.ToArray()))).ToArray();
		}

	}
}