using System;
using System.Web.Mvc;

using JetBrains.Annotations;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class RedirectIfTheIdIsZeroAttribute : ActionFilterAttribute
    {
        private readonly Type _domainType;
        private readonly string _pathToId;

        /// <summary>
        ///     verifies the id contained in the parameter named by pathToId is not zero. Redirects if the id is zero.
        /// </summary>
        /// <param name="domainType"> domain type </param>
        /// <param name="pathToId"> e.g. 'model.Id' or 'id' </param>
        public RedirectIfTheIdIsZeroAttribute([NotNull] Type domainType, [NotNull] string pathToId)
        {
            _domainType = domainType;
            _pathToId = pathToId;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var id = filterContext.GetIntId(_pathToId);

            if (id == 0)
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure($"The {DomainEntityUIDescription.GetFor(_domainType)} you are attempting to access does not exist.");
                filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotFound());
            }

            base.OnActionExecuting(filterContext);
        }
    }
}