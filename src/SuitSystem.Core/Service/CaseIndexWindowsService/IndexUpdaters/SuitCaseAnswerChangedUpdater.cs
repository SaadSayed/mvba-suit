using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseAnswerChangedUpdater : IRavenDbUpdater
	{
        private readonly IMediator _mediator;

        public SuitCaseAnswerChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is Answer &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((Answer)item).Case;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var answer = (Answer)item;
            const string key = nameof(Answer.Case);
            var index = propertyNames.IndexOf(key);
            var @case = (Case)state[index];

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            ravenCase.Answers = ravenCase.Answers.Where(x => x.AnswerId != answer.Id).ToArray();
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}