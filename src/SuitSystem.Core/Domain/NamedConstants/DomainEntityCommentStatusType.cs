using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class DomainEntityCommentStatusType : NamedConstant<DomainEntityCommentStatusType>
    {
        public static readonly DomainEntityCommentStatusType Active = new DomainEntityCommentStatusType("active", "Active");
        public static readonly DomainEntityCommentStatusType Deleted = new DomainEntityCommentStatusType("deleted", "Deleted");
        public static readonly DomainEntityCommentStatusType Updated = new DomainEntityCommentStatusType("updated", "Updated");

        private DomainEntityCommentStatusType(string key, string description)
        {
            Description = description;
            Add(key, this);
        }
        public string Description { get; }
    }
}