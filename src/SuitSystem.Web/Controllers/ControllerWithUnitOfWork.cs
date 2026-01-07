using System;
using System.Diagnostics;
using System.Web.Mvc;

using log4net;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Web.Controllers
{
    public class ControllerWithUnitOfWork : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        [DebuggerStepThrough]
        public ControllerWithUnitOfWork(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        protected override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            // Call base implementation first to allow the action and result to execute
            base.OnActionExecuted(filterContext);

            try
            {
                // Check the Unit of Work (shouldn't be null if dependency injection works)
                if (_unitOfWork is null)
                {
                    return;
                }

                // Get Controller and Action Names
                var controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
                var actionName = filterContext.ActionDescriptor.ActionName;
                var actionContext = $"{controllerName}.{actionName}";

                // ReSharper disable once SuspiciousTypeConversion.Global
                var result = filterContext.Result as IHaveAlert;
                var hasError = !(result is null) && result.Alert.IsError();

                // Check if an exception was thrown during the action execution
                if (!(filterContext.Exception is null) || !_unitOfWork.UpdateTouchedEntities || hasError)
                {
                    // 1. Failure path: Rollback the transaction
                    try
                    {
                        _unitOfWork.Rollback();
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetLogger(GetType()).Error($"Rollback failed after action exception in {actionContext}.", ex);
                    }
                    // Do NOT re-throw the original exception here; let the framework handle it.
                }
                else
                {
                    // 2. Success path: Commit the transaction
                    try
                    {
                        _unitOfWork.Commit();
                    }
                    catch (Exception ex)
                    {
                        // If commit fails (e.g., database error), log and mark the exception
                        // so the framework returns an error response.
                        filterContext.Exception = ex;
                        filterContext.ExceptionHandled = true;

                        // Ensure a rollback occurs if the commit fails
                        try
                        {
                            _unitOfWork.Rollback();
                        }
                        catch
                        {
                            /* Suppress rollback exception */
                        }

                        // Log the critical commit failure here
                        LogManager.GetLogger(GetType()).Error($"Transaction commit failed in {actionContext}.", ex);
                    }
                }
                // Manually dispose the UnitOfWork (and thus the ISession/connection).
                // This is the absolute latest point in the request cycle where we can guarantee 
                // the connection is released before the IIS thread returns to the pool, preventing 
                // connection starvation under high load.
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (_unitOfWork is IDisposable disposableUnitOfWork)
                {
                    try
                    {
                        disposableUnitOfWork.Dispose();
                    }
                    catch (Exception disposeEx)
                    {
                        LogManager.GetLogger(GetType()).Error($"Manual UnitOfWork disposal failed in {actionContext}.", disposeEx);
                    }
                }
            }
            finally
            {
                ThreadExtensions.ClearSessionKeys();
            }
        }
    }
}