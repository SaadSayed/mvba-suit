using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyDocumentGenerationControllerWrapper
    {

        public static BankruptcyDocumentGenerationAngularModel Edit(GetBankruptcyDocumentGenerationAngularModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDocumentGenerationController, BankruptcyDocumentGenerationAngularModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(BankruptcyDocumentGenerationAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<GenerateBankruptcyDocumentAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static ClaimantTractAngularModel GetTracts(GetClaimantTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDocumentGenerationController, ClaimantTractAngularModel>(c => c.GetTracts(request));
            result.VerifySuccess();
            return result;
        }

    }
}
