using System;
using System.Globalization;
using System.Web.Mvc;

namespace SuitSystem.Web.ModelBinding
{
#pragma warning disable 1570
    /// <summary>
    /// http://haacked.com/archive/2011/03/19/fixing-binding-to-decimals.aspx?utm_source=feedburner&utm_medium=feed&utm_campaign=Feed%3A+haacked+%28you%27ve+been+HAACKED%29
    /// </summary>
#pragma warning restore 1570
    public class IntModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext,
            ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider
                .GetValue(bindingContext.ModelName);
            var modelState = new ModelState { Value = valueResult };
            object actualValue = null;
            if (!(valueResult is null))
            {
                try
                {
                    actualValue = int.Parse(valueResult.AttemptedValue,
                        NumberStyles.AllowCurrencySymbol | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign,
                        new CultureInfo("en-US"));
                }
                catch (FormatException e)
                {
                    modelState.Errors.Add(e);
                }
                catch (OverflowException e)
                {
                    actualValue = 0;
                    modelState.Errors.Add(e);
                }
            }

            bindingContext.ModelState.Add(bindingContext.ModelName, modelState);
            return actualValue;
        }
    }
}