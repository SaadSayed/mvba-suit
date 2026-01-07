using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEFileTexasCodesControllerWrapper
    {

        public static EFileTexasModel GetCaseCategories(GetEFileTexasCaseCategoriesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModel>(c => c.GetCaseCategories(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModels GetCaseTypes(GetEFileTexasCaseTypesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModels>(c => c.GetCaseTypes(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModelWithType GetDamageAmountTypes(GetEFileTexasDamageAmountTypesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModelWithType>(c => c.GetDamageAmountTypes(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModel GetDocumentTypes(GetEFileTexasDocumentTypesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModel>(c => c.GetDocumentTypes(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModel GetFilerTypeCodes(GetEFileTexasFilerTypeCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModel>(c => c.GetFilerTypeCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModelWithType GetFilingCodes(GetEFileTexasFilingCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModelWithType>(c => c.GetFilingCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModelWithType GetPartyTypes(GetEFileTexasPartyTypesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModelWithType>(c => c.GetPartyTypes(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasModel GetRemedyTypes(GetEFileTexasRemedyTypesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasCodesController, EFileTexasModel>(c => c.GetRemedyTypes(request));
            result.VerifySuccess();
            return result;
        }

    }
}
