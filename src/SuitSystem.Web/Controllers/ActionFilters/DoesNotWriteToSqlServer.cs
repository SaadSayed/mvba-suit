using System;
using System.Web.Mvc;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    [AttributeUsage(AttributeTargets.Method)]
    public class DoesNotWriteToSqlServer : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ThreadExtensions.RemoveKey(nameof(UnitOfWork.UpdateTouchedEntities)); // could be set before arriving here
            nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(false);
            IoCUtility.GetInstance<IUnitOfWork>().UpdateTouchedEntities = false;
            base.OnActionExecuting(filterContext);
        }
    }
}