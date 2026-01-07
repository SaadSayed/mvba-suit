using System;
using System.Linq.Expressions;
using System.Web.Mvc;
using System.Web.Routing;

using MvbaCore;

namespace SuitSystem.Web
{
    public static class Redirect
    {
        private static string GetControllerName<T>()
        {
            return typeof(T).Name.Replace("Controller", "");
        }

        public static RedirectToRouteResult To<TController>(Expression<Func<TController, object>> controllerAction)
            where TController : Controller
        {
            var methodCallData = Reflection.GetMethodCallData(controllerAction);

            var dictionary = new RouteValueDictionary
            {
                { "action", methodCallData.MethodName },
                { "controller", GetControllerName<TController>() }
            };
            foreach (var kvp in methodCallData.ParameterValues)
            {
                dictionary.Add(kvp.Key, kvp.Value);
            }

            var result = new RedirectToRouteResult(dictionary);
            return result;
        }
    }
}