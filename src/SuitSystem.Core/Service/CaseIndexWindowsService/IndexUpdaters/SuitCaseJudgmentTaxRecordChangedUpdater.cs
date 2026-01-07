using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public class SuitCaseJudgmentTaxRecordChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseJudgmentTaxRecordChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is JudgmentTaxRecord &&
                   item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            throw new System.NotImplementedException("We should only be updating aggregate roots.");
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return ((JudgmentTaxRecord)item).TractPropertyAccount.Tract; // root is Tract not Case
        }

        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var taxRecord = (JudgmentTaxRecord)item;
            const string key = nameof(JudgmentTaxRecord.TractPropertyAccount);
            var index = propertyNames.IndexOf(key);
            var tract = ((TractPropertyAccount)state[index]).Tract;
            var ravenTract = _mediator.ToRavenSuitCaseTract(tract);
            var ravenPropertyAccount = ravenTract.PropertyAccounts.FirstOrDefault(x => x.PropertyAccountId == taxRecord.Id);
            if (!(ravenPropertyAccount is null))
            {
                ravenPropertyAccount.TaxRecords = ravenPropertyAccount.TaxRecords.Where(x => x.TaxRecordId != taxRecord.Id).ToArray();
            }

            _mediator.SaveToRavenDb(ravenTract);
            tract.SavedToRavenDb = true;

            // Tracts are not stored on the raven case
            // BUT JudgmentTaxRecord info IS stored on the raven case
            // so we need to export the case

            var @case = tract.Case;
            var ravenCase = _mediator.ToRavenSuitCase(@case);
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
    }
}