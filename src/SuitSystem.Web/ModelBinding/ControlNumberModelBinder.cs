using System;
using System.Web.Mvc;

using SuitSystem.Core.Domain.Raven;

namespace SuitSystem.Web.ModelBinding
{
    public class ControlNumberModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext,
            ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var modelState = new ModelState { Value = valueResult };
            RavenControlNumber actualValue = null;
            if (!(valueResult is null))
            {
                try
                {
                    actualValue = new RavenControlNumber(valueResult.AttemptedValue);
                }
                catch (FormatException e)
                {
                    modelState.Errors.Add(e);
                }
                catch (OverflowException e)
                {
                    modelState.Errors.Add(e);
                }
            }

            bindingContext.ModelState.Add(bindingContext.ModelName, modelState);
            return actualValue;
        }
    }
}