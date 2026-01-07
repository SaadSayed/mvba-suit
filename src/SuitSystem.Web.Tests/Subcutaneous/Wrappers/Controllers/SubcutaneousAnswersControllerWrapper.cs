using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAnswersControllerWrapper
    {
        public static AnswerModel New(string caseId)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AnswersController, AnswerModel>(c => c.New(caseId));
            result.VerifySuccess();
            return result;
        }

        public static AnswerModel Save(AnswerModel model, string expectedMessage = null, bool expectSuccess=true)
        {
            var request = model.MapToRequest<CreateAnswerAngular.Request>();
            request.AnswerTypeKey = model.AnswerType?.SelectedValue?.Key ?? "";

            var result = SubcutaneousControllerTools.CallJsonAction<AnswersController, AngularResponseModel<AnswerModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static AnswerModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AnswersController, AnswerModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }
        
        public static AnswerModel Update(AnswerModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateAnswerAngular.Request>();
            request.AnswerTypeKey = model.AnswerType?.SelectedValue?.Key ?? "";
            var result = SubcutaneousControllerTools.CallJsonAction<AnswersController, AngularResponseModel<AnswerModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AnswersController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }
    }
}