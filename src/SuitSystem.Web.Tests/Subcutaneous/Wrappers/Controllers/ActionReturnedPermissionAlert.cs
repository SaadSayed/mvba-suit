using System;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public class ActionReturnedPermissionAlert : Exception
    {
        public ActionReturnedPermissionAlert(string message)
            : base(message)
        {
        }
    }
}