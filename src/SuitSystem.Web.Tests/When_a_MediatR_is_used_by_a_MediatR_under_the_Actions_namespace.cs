using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.Actions.Dataload;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class When_a_MediatR_is_used_by_a_MediatR_under_the_Actions_namespace : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void It_should_located_in_a_Mediator_namespace_under_the_Actions_namespace()
        {
            if (!EnvironmentExtensions.IsProgrammerBox())
            {
                return; // don't run this on the build box
            }
            var coreWebActionsNamespace = typeof(AuthorizeUserAngular).Namespace;
            var webControllerActionsNamespace = typeof(ReVerifyAngular).Namespace;
            var suitSystemWebNamespace = typeof(Constants).Namespace;

            var hadError = false;
            var mediatorCalls = When_a_MediatR_is_in_the_Actions_namespace.GatherMediatorCalls();
            var calleeToCallers = When_a_MediatR_is_in_the_Actions_namespace.GetCalleeToCallers(mediatorCalls);
            foreach (var callee in calleeToCallers.Keys.OrderBy(x=>x.FullName))
            {
                var callers = calleeToCallers[callee];
                var calledByController = callers.Any(x => x.Name.EndsWith("Controller"));
                if (calledByController)
                {
                    continue;
                }

                var calledByMediatorUnderControllersActions = callers.Any(x =>
                {
                    Debug.Assert(x.Namespace != null, "x.Namespace != null");
                    // ReSharper disable AssignNullToNotNullAttribute
                    return x.Namespace.StartsWith(coreWebActionsNamespace) || x.Namespace.StartsWith(webControllerActionsNamespace);
                    // ReSharper restore AssignNullToNotNullAttribute
                });
                if (!calledByMediatorUnderControllersActions)
                {
                    continue;
                }

                var nonControllers = callers.Where(x => !x.Name.EndsWith("Controller")).ToList();
                var nonControllersStr = nonControllers.Select(x=>x.FullName).ToList().Join("\n\t-");
                if (nonControllersStr.Length == 0)
                {
                    continue;
                }

                if (nonControllers.Any(x =>
                    {
                        Debug.Assert(x.Namespace != null, "x.Namespace != null");
                        return !x.Namespace.StartsWith(suitSystemWebNamespace);
                    }))
                {
                    continue;
                }

                var commonNameSpace = When_a_MediatR_is_in_the_Actions_namespace.GetCommonNameSpace(nonControllers, coreWebActionsNamespace, webControllerActionsNamespace);
                if (commonNameSpace == callee.Namespace)
                {
                    continue;
                }
                Console.Error.WriteLine(callee.FullName + " is only called by non-Controllers:\n\t-" + nonControllersStr+"\n- move it to: "+ commonNameSpace);
                hadError = true;
            }
            Assert.That(hadError, Is.False);
        }
    }
}