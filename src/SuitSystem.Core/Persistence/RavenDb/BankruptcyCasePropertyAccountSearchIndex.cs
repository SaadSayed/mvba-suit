using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    [UsedImplicitly]
    public class BankruptcyCasePropertyAccountSearchIndex : AbstractIndexCreationTask<RavenBankruptcyCaseTract, BankruptcyCasePropertyAccountSearchIndex.BankruptcyCasePropertyAccountSearchFields>
    {
        public BankruptcyCasePropertyAccountSearchIndex()
        {
            Map = tracts =>
                from tract in tracts
                from propertyAccount in tract.PropertyAccounts
                select new BankruptcyCasePropertyAccountSearchFields
                {
                    TractId = tract.TractId,
                    BankruptcyCaseId = tract.BankruptcyCaseId,
                    PropertyAccountId = propertyAccount.PropertyAccountId,
                };
        }

        public class BankruptcyCasePropertyAccountSearchFields
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int TractId { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int BankruptcyCaseId { get; set; }
            // ReSharper disable once AssignNullToNotNullAttribute
            public int PropertyAccountId { get; set; }
        }
    }
}