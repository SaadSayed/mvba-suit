using System.Web;
using System.Web.Mvc;

using log4net;

using SuitSystem.Core.Service;

namespace SuitSystem.Web
{
    /// <summary>
    /// adapted from: http://www.bfcamara.com/post/48031562990/aspnet-mvc-default-model-binder-with-html
    /// </summary>
    public class StringModelBinderWithHtmlValidation : DefaultModelBinder
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        public override object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            try
            {
                return base.BindModel(controllerContext, bindingContext);
            }
            catch (HttpRequestValidationException e)
            {
                var message = $"Illegal characters were found in field {bindingContext.ModelMetadata.DisplayName ?? bindingContext.ModelName}";
                developerLogger.Error(message, e);
                bindingContext.ModelState.AddModelError(bindingContext.ModelName, message);
                throw;
            }
        }
    }
}