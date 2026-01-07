using System.Diagnostics;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
	public static class SubcutaneousOfficesControllerWrapper
	{
		public static OfficeAngularModel New()
		{
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesController, OfficeAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
		}

        public static OfficeAngularModel Save(OfficeAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreateOfficeAngular.Request>();
			if (!(model.MailingAddress is null))
			{
				request.MailingAddress = model.MailingAddress.MapToRequest<FlatUsAddressModel>();
                Debug.Assert(request.MailingAddress != null, "request.MailingAddress != null");
                request.MailingAddress.StateKey = model.MailingAddress?.State?.SelectedValue?.Key;
			}
			if (!(model.ShippingAddress is null))
			{
				request.ShippingAddress = model.ShippingAddress.MapToRequest<FlatUsAddressModel>();
                Debug.Assert(request.ShippingAddress != null, "request.ShippingAddress != null");
                request.ShippingAddress.StateKey = model.ShippingAddress?.State?.SelectedValue?.Key;
			}
            // ReSharper disable once AssignNullToNotNullAttribute
            request.OfficeTypeKey = model.OfficeType?.SelectedValue?.Key; 
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesController, AngularResponseModel<OfficeAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;

        }

        public static OfficeAngularModel Edit(string id)
		{
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesController, OfficeAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
		}
        
		public static OfficeAngularModel Update(OfficeAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<UpdateOfficeAngular.Request>();
            request.Id = model.Id;
			if (!(model.MailingAddress is null))
			{
				request.MailingAddress = model.MailingAddress.MapToRequest<FlatUsAddressModel>();
                Debug.Assert(request.MailingAddress != null, "request.MailingAddress != null");
                request.MailingAddress.StateKey = model.MailingAddress?.State?.SelectedValue?.Key;
			}
			if (!(model.ShippingAddress is null))
			{
				request.ShippingAddress = model.ShippingAddress.MapToRequest<FlatUsAddressModel>();
                Debug.Assert(request.ShippingAddress != null, "request.ShippingAddress != null");
                request.ShippingAddress.StateKey = model.ShippingAddress?.State?.SelectedValue?.Key;
			}
            // ReSharper disable once AssignNullToNotNullAttribute
            request.OfficeTypeKey = model.OfficeType?.SelectedValue?.Key; 
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesController, AngularResponseModel<OfficeAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }


        public static ListModel<OfficeListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesController, ListModel<OfficeListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

    }
}
