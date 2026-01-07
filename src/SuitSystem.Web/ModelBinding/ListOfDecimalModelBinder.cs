using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

namespace SuitSystem.Web.ModelBinding
{
    /// <summary>
    ///     https://stackoverflow.com/questions/2350689/asp-net-mvc-custom-model-binder-able-to-process-arrays
    /// </summary>
    public class ListOfDecimalModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var model = (List<decimal>)bindingContext.Model;
            var modelState = new ModelState
            {
                Value = valueResult
            };
            object actualValue = null;
            foreach (var value in (string[])valueResult.RawValue)
            {
                try
                {
                    actualValue = decimal.Parse(value,
                        NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                        new CultureInfo("en-US"));
                    var d = (decimal)actualValue;
                    model.Add(d);
                }
                catch (FormatException e)
                {
                    modelState.Errors.Add(e);
                }
            }

            bindingContext.ModelState.Add(bindingContext.ModelName, modelState);
            return actualValue;
        }
    }
}