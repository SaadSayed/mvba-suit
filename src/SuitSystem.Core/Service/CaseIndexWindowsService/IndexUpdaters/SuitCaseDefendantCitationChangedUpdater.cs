using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseDefendantCitationChangedUpdater : IRavenDbUpdater
	{
		private readonly IMediator _mediator;
		private readonly IRavenDbSaveService _ravenDbSaveService;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseDefendantCitationChangedUpdater(
			IMediator mediator,
			IRavenDbSaveService ravenDbSaveService)
		{
			_mediator = mediator;
			_ravenDbSaveService = ravenDbSaveService;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is Citation &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((Citation)item).Defendant; // root is Defendant not Case
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var citation = (Citation)item;
			const string key = nameof(Citation.Defendant);
			var index = propertyNames.IndexOf(key);
			var @case = ((Defendant)state[index]).Case;
			var defendants = _mediator.Send(new GetSuitCaseActiveDefendantsOrderedByDisplayOrderNumber.Request(@case)).Result;
			foreach (var defendant in defendants)
			{
				defendant.CitationHistory = defendant.CitationHistory.Where(x => x.CitationId != citation.Id).ToArray();
				_ravenDbSaveService.Save(defendant);
            }

            // Defendants are not stored on the raven suit case
            // BUT defendant Citation info IS stored on the raven suit case
            // SO we need to re-export the case when we delete a Citation

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}