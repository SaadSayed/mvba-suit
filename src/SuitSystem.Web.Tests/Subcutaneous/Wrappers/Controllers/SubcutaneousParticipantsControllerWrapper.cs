using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousParticipantsControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ParticipantsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyParticipantAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ParticipantsController, BankruptcyParticipantAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyParticipantAngularModel Save(CreateBankruptcyParticipantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ParticipantsController, AngularResponseModel<BankruptcyParticipantAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static BankruptcyParticipantAngularModel Update(UpdateBankruptcyParticipantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ParticipantsController, AngularResponseModel<BankruptcyParticipantAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

    }
}
