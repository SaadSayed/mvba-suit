using MvbaCore;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Models
{
    public class DomainEntityOperation : NamedConstant<DomainEntityOperation>
    {
        public static readonly DomainEntityOperation Save = new DomainEntityOperation("save");
        public static readonly DomainEntityOperation Update = new DomainEntityOperation("update");
        public static readonly DomainEntityOperation CreateFromBatch = new DomainEntityOperation("create");
        public static readonly DomainEntityOperation Delete = new DomainEntityOperation("delete");
        public static readonly DomainEntityOperation Reactivate = new DomainEntityOperation("reactivate");
        public static readonly DomainEntityOperation Reopen = new DomainEntityOperation("reopen");
        public static readonly DomainEntityOperation Deactivate = new DomainEntityOperation("deactivate");
        public static readonly DomainEntityOperation Close = new DomainEntityOperation("close");

        private DomainEntityOperation(string key)
        {
            Add(key, this);
        }
    }
}