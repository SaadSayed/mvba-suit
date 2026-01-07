using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMenuControllerWrapper
    {

        public static MenuModel ShowMenu()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MenuController, MenuModel>(c => c.ShowMenu());
            result.VerifySuccess();
            return result;
        }

        public static FooterAngularModel ShowFooter()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MenuController, FooterAngularModel>(c => c.ShowFooter());
            result.VerifySuccess();
            return result;
        }

    }
}
