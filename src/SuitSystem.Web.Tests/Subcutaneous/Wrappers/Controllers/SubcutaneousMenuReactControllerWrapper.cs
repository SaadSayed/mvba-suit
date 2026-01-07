using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMenuReactControllerWrapper
    {
        public static FooterReactModel ShowFooter()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MenuReactController, ReactResponseModel<FooterReactModel>>(c => c.ShowFooter());
            result.VerifySuccess();
            return result.Item;
        }

    }
}
