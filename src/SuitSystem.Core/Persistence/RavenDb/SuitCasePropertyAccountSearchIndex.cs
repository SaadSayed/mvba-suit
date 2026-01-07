using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    [UsedImplicitly]
    public class SuitCasePropertyAccountSearchIndex : AbstractIndexCreationTask<RavenSuitCaseTract, SuitCasePropertyAccountSearchIndex.SuitCaseTractSearchFields>
    {
        public SuitCasePropertyAccountSearchIndex()
        {
            Map = tracts =>
                from tract in tracts
                from propertyAccount in tract.PropertyAccounts
                select new SuitCaseTractSearchFields
                {
                    TractId = tract.TractId,
                    SuitCaseId = tract.SuitCaseId,
                    PropertyAccountId = propertyAccount.PropertyAccountId
                };
        }

        public class SuitCaseTractSearchFields
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int TractId { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int SuitCaseId { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int PropertyAccountId { get; set; }
        }
    }
}