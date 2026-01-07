using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    [UsedImplicitly]
    public class BankruptcyCaseClaimantSearchIndex : AbstractIndexCreationTask<RavenBankruptcyCase, BankruptcyCaseClaimantSearchIndex.BankruptcyCaseClaimantSearchFields>
    {
        public BankruptcyCaseClaimantSearchIndex()
        {
            Map = bankruptcyCases =>
                from bankruptcyCase in bankruptcyCases
                from claimant in bankruptcyCase.Claimants
                select new BankruptcyCaseClaimantSearchFields
                {
                    BankruptcyCaseId = bankruptcyCase.BankruptcyCaseId,
                    ClaimantId = claimant.ClaimantId,
                };
        }

        public class BankruptcyCaseClaimantSearchFields
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int BankruptcyCaseId { get; set; }
            // ReSharper disable once AssignNullToNotNullAttribute
            public int ClaimantId { get; set; }
        }
    }
}