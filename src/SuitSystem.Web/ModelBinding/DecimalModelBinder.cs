using System;
using System.Globalization;
using System.Web.Mvc;

namespace SuitSystem.Web.ModelBinding
{
#pragma warning disable 1570
#pragma warning restore 1570
    /// <summary>
    ///     http://haacked.com/archive/2011/03/19/fixing-binding-to-decimals.aspx
    /// </summary>
    public class DecimalModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext,
            ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider
                .GetValue(bindingContext.ModelName);
            var modelState = new ModelState
            {
                Value = valueResult
            };
            object actualValue = null;
            try
            {
                actualValue = decimal.Parse(valueResult.AttemptedValue,
                    NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                    new CultureInfo("en-US"));
            }
            catch (FormatException e)
            {
                modelState.Errors.Add(e);
            }

            bindingContext.ModelState.Add(bindingContext.ModelName, modelState);
            return actualValue;
        }
    }
}