using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousHomeControllerWrapper
    {

        public static MvbaHomeModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<HomeController, MvbaHomeModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

    }
}
