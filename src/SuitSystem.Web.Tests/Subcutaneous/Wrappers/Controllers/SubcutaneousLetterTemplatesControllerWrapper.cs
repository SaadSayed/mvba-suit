using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousLetterTemplatesControllerWrapper
    {
        public static LetterTemplateModel Get(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LetterTemplatesController, ReactResponseModel<LetterTemplateModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
        }

        public static ReactResponseListModel<MailoutLetterTemplateListItem> GetMailoutLetterTemplateList()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LetterTemplatesController, ReactResponseListModel<MailoutLetterTemplateListItem>>(c => c.GetMailoutLetterTemplateList());
            result.VerifySuccess();
            return result;
        }
        
        public static LetterTemplateModel Create(CreateLetterTemplate.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LetterTemplatesController, ReactResponseModel<LetterTemplateModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static LetterTemplateModel Update(LetterTemplateModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateLetterTemplate.Request>();
            request.PriorYearRequirement = request.PriorYearRequirement.EmptyToNull(); // b/c TsNull
            request.CurrentYearRequirement = request.CurrentYearRequirement.EmptyToNull();  // b/c TsNull

            var result = SubcutaneousControllerTools.CallJsonAction<LetterTemplatesController, ReactResponseModel<LetterTemplateModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert NormalizeDisplayOrderNumbers(NormalizeLetterTemplateDisplayOrderNumbers.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LetterTemplatesController, Alert>(c => c.NormalizeDisplayOrderNumbers(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SetIsActive(string id, bool isActive)
        {
            ChangeLetterTemplateIsActive.Request request = new ChangeLetterTemplateIsActive.Request
            {
                Id = id,
                IsActive = isActive
            };
            var result = SubcutaneousControllerTools.CallJsonAction<LetterTemplatesController, Alert>(c => c.SetIsActive(request));
            result.VerifySuccess();
            return result;
        }

    }
}
