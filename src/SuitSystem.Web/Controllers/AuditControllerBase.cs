using System.Diagnostics;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [FilterUsing(typeof(LogActionFilter), Order = 2)] // we want LogActionFilter to fire after read-only action if present
    public class AuditControllerBase : MvbaControllerBase
    {
        [DebuggerStepThrough]
        public AuditControllerBase(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}