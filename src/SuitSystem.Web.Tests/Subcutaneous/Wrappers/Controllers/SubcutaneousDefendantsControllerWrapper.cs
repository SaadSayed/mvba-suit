using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

using PopulateCommonDefendantModel = SuitSystem.Core.Web.Actions.Suit.PopulateCommonDefendantModel;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDefendantsControllerWrapper
    {

        public static Alert Deactivate(int id)
        {
            var request = new DeactivateDefendantAngular.Request
            {
                Id = id.ToString()
            };
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(DeleteDefendantByIdAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static ListModel<DefendantListItemModel> ListActive(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, ListModel<DefendantListItemModel>>(c => c.ListActive(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<DefendantListItemModel> ListInactive(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, ListModel<DefendantListItemModel>>(c => c.ListInactive(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Sort(Case @case, List<int> sortOrder)
        {
            var request = new NormalizeSuitDefendantDisplayOrderNumbersAngular.Request
            {
                Id = @case.Id.ToString(),
                SortOrder = sortOrder.Select(x=>x.ToString()).ToList()
            };
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveComment(SaveDefendantCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, Alert>(c => c.SaveComment(request));
            result.VerifySuccess();
            return result;
        }

        public static DefendantAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, DefendantAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static DefendantAngularModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, DefendantAngularModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static ParseDefendantNameAngular.NameParts ParseDefendantName(ParseDefendantNameAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, ParseDefendantNameAngular.NameParts>(c => c.ParseDefendantName(request));
            return result;
        }

        public static DefendantAngularModel PopulateCommonDefendant(PopulateCommonDefendantModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, DefendantAngularModel>(c => c.PopulateCommonDefendant(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(ReactivateSuitCaseDefendantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static DefendantAngularModel Save(DefendantAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateSuitCaseDefendantAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, AngularResponseModel<DefendantAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static DefendantAngularModel Update(DefendantAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateSuitCaseDefendantAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<DefendantsController, AngularResponseModel<DefendantAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

    }
}
