using System;
using System.Linq;
using System.Web.Mvc;

using JetBrains.Annotations;

using log4net;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;

namespace SuitSystem.Web.Controllers.ActionFilters.Angular
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class RedirectIfTheIdIsInvalidForRavenTypeAttribute : ActionFilterAttribute
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly Type _domainType;

        /// <summary>
        ///     verifies the repository contains an Domain type with id contained in the parameter named by pathToId. 
        ///     redirects if the id is greater than zero and does not exist in the repository.
        /// </summary>
        /// <param name="domainType"> domain type </param>
        public RedirectIfTheIdIsInvalidForRavenTypeAttribute([NotNull] Type domainType)
        {
            _domainType = domainType;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.ActionParameters.Any())
            {
                var id = filterContext.ActionParameters.First().Value.ToString();
                var repository = IoCUtility.GetInstance<IRavenDbRepository>();

                try
                {
                    var method = typeof(RavenDbRepository).GetMethod("Get", new[] { typeof(string) });
                    // ReSharper disable once PossibleNullReferenceException
                    var genericMethod = method.MakeGenericMethod(_domainType);
                    var ravenObject = genericMethod.Invoke(repository, new object[] { id });

                    if (ravenObject is null)
                    {
                        filterContext.Controller.TempData["alert"] = Alert.Failure($"The {DomainEntityUIDescription.GetFor(_domainType)} you are attempting to access does not exist.");
                        filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotFound());
                    }
                }
                catch (Exception)
                {
                    aeridyAndDeveloperLogger.Warn("Error querying the object from RavenDb");
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify($"Error in {nameof(RedirectIfTheIdIsInvalidForRavenTypeAttribute)} filter", "Error querying the object from RavenDb");
                    filterContext.Controller.TempData["alert"] = Alert.Failure($"The {DomainEntityUIDescription.GetFor(_domainType)} you are attempting to access does not exist.");
                    filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotFound());
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}