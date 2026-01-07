using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [RavenDbCollectionName("County")]
    public class RavenCounty : RavenAggregateRoot
    {
        public int CountyId { get; set; }
        public string Name { get; set; }
        public string Key { get; set; }

        public override int GetDbId()
        {
            return CountyId;
        }
    }
}