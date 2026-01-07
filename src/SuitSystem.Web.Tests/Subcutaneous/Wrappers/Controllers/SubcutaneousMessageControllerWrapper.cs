using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMessageControllerWrapper
    {

        public static ProcessMessageResult Handle(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MessageController, ProcessMessageResult>(c => c.Handle(id));
            result.VerifySuccess();
            return result;
        }

    }
}
