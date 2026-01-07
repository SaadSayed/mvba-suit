using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface, TsIgnoreBase]
    public class RouteInfo : IHaveAlert, IHaveMessage
    {
        public RouteInfo(string viewName = null, object viewModel = null, Message message = null)
        {
            if (!(viewName is null) && !(viewModel is null))
            {
                ViewName = viewName;
                ViewModel = viewModel;
            }
            else if (!(viewName is null) || !(viewModel is null))
            {
                throw new Exception("Both viewName and viewModel must be set if either is set.");
            }

            if (!(message is null))
            {
                Message = message;
            }
        }

        [TsNull, CanBeNull]
        public string ViewName { get; set; }
        public bool IsRedirect => !(Redirect is null) || IsRedirectToAction;
        public bool IsRedirectToAction => !(RedirectToActionName is null);
        public object Redirect { get; set; }
        public bool HasMessage => !(Message is null);
        public bool HasView => !(ViewName is null) && !(ViewModel is null);
        [TsNull, CanBeNull]
        public object ViewModel { get; set; }
        public object File { get; set; }
        public bool HasFile => !(File is null);
        public string RedirectToActionName { get; set; }
        public object RedirectToActionParameters { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}