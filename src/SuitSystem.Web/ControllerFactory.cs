using System;
using System.Web.Mvc;
using System.Web.Routing;

using JetBrains.Annotations;

using log4net;

using StructureMap;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service;
using SuitSystem.Web.Wrappers;

namespace SuitSystem.Web
{
    public class ControllerFactory : DefaultControllerFactory
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private static void AttachElmah([CanBeNull] Controller controllerInstance)
        {
            if (!(controllerInstance is null))
            {
                controllerInstance.ActionInvoker = new ErrorHandlingActionInvoker(new HandleErrorWithElmahAttribute());
            }
        }

        protected override IController GetControllerInstance(RequestContext requestContext, [CanBeNull] Type controllerType)
        {
            try
            {
                if (controllerType is null)
                {
// ReSharper disable once ExpressionIsAlwaysNull
                    var controllerInstance = base.GetControllerInstance(requestContext, controllerType) as Controller;
                    AttachElmah(controllerInstance);
                    return controllerInstance;
                }

//				using (var nested = IoCUtility.Container.GetNestedContainer())
                {
                    var controller = IoCUtility.GetInstance(controllerType) as Controller;
                    AttachElmah(controller);
                    return controller;
                }
            }
            catch (StructureMapException exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);

                IoCUtility.WhatDoIHave();
                throw;
            }
        }
    }
}