using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyDocumentGenerationReactControllerWrapper
    {
        public static IList<ClaimantTractReactModel> ListClaimantTracts(ListBankruptcyClaimantTractsReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDocumentGenerationReactController, ReactResponseListModel<ClaimantTractReactModel>>(c => c.ListClaimantTracts(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }


        public static IList<DocumentTypeGenerationResultReactModel> Generate(GenerateBankruptcyDocumentReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDocumentGenerationReactController, ReactResponseListModel<DocumentTypeGenerationResultReactModel>>(c => c.Generate(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }


        public static BankruptcyDocumentGenerationSetupReactModel GetSetup(string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDocumentGenerationReactController, ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel>>(c => c.GetSetup());
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

    }
}
