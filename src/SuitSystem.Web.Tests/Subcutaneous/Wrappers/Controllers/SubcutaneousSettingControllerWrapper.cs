using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSettingControllerWrapper
    {

        public static Alert AddSettingsToMyWorkingSets(AddSettingsToMyWorkingSetsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.AddSettingsToMyWorkingSets(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(SettingModel model)
        {
            var request = model.MapToRequest<UpdateSettingAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SortCases(NormalizeSettingCaseDisplayOrderNumbersAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.SortCases(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static SettingModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, SettingModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static SettingCasesModel EditSettingCases(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, SettingCasesModel>(c => c.EditSettingCases(id));
            result.VerifySuccess();
            return result;
        }

        public static SettingIndexModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, SettingIndexModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static SettingIndexModel Query(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, SettingIndexModel>(c => c.Query(id));
            result.VerifySuccess();
            return result;
        }

        public static SettingListModel2 List(SettingIndexModel model)
        {
            var request = model.MapToRequest<ListSettingsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, SettingListModel2>(c => c.List(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert PostJudgments(SettingOperationModel model)
        {
            var request = model.MapToRequest<PostJudgmentsToSettingAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.PostJudgments(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ReinstateCases(SettingOperationModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<ReinstateSettingCasesAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.ReinstateCases(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert RemoveCases(SettingOperationModel model)
        {
            var request = model.MapToRequest<RemoveSettingCasesAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.RemoveCases(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ReverseJudgments(SettingOperationModel model)
        {
            var request = model.MapToRequest<ReverseSettingJudgmentsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.ReverseJudgments(request));
            result.VerifySuccess();
            return result;
        }

        public static IEnumerable<string> SearchHelp()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, IEnumerable<string>>(c => c.SearchHelp());
            return result;
        }

        public static Alert Order(OrderSettingCasesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingController, Alert>(c => c.Order(request));
            result.VerifySuccess();
            return result;
        }
    }
}
