using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [RavenDbCollectionName("User")]
    public class RavenUser : RavenAggregateRoot
    {
        public int UserId { get; set; }
        public string DisplayName { get; set; }
        public string Key { get; set; }
        public bool Active { get; set; }
        public string Alias { get; set; }
        public bool HasFieldsNeededToFileCase { get; set; }
        public string Email { get; set; }
        public string LoginName { get; set; }

        public override int GetDbId()
        {
            return UserId;
        }
    }
}