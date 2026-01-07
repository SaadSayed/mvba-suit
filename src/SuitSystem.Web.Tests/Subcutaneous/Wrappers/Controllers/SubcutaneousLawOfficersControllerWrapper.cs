using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousLawOfficersControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(IList<string> ids)
        {
            var request = new DeleteMultipleLawOfficersByIdAngular.Request
            {
                ItemIds = ids
            };
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static LawOfficerAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, AngularResponseModel<LawOfficerAngularModel>>(c => c.Edit(id));
            result.VerifySuccess();
            return result.Item;
        }

        public static List<LawOfficerListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, ListModel<LawOfficerListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static LawOfficerAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, LawOfficerAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabel(GenerateLawOfficerAddressLabelAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, Alert>(c => c.PrintLabel(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabels(GenerateMultipleLawOfficerAddressLabelsInOneFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, Alert>(c => c.PrintLabels(request));
            result.VerifySuccess();
            return result;
        }

        public static LawOfficerAngularModel Save(LawOfficerAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateLawOfficerAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, AngularResponseModel<LawOfficerAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static LawOfficerAngularModel Update(LawOfficerAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateLawOfficerAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersController, AngularResponseModel<LawOfficerAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

    }
}
