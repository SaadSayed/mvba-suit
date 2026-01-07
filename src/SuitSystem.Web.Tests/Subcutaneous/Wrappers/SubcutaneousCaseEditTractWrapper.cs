using System;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousCaseEditTractWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly SuitCaseTractModel3 _tractModel;

		public SubcutaneousCaseEditTractWrapper(SuitCaseTractModel3 tractModel, string suitCaseIdentifier)
			: base(suitCaseIdentifier)
		{
			_tractModel = tractModel;
		}

		public SubcutaneousCaseEditTractWrapper AddPriorSale()
		{
			return this;
		}

		public SubcutaneousCaseEditTractWrapper Delete(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            SubcutaneousTractControllerWrapper.Delete(_tractModel.Id, expectedMessage, expectSuccess, expectedStatusCode);
            return this;
        }

		public SubcutaneousCaseEditTractWrapper DeleteNonMvbaClientTax(int nonClientTractId)
        {
            SubcutaneousTractControllerWrapper.DeleteNonMvbaClient(new ModelWithIntId{Id = nonClientTractId});
            return this;
        }

		public SubcutaneousSuitCaseDetailPageWrapper Dismiss(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var alert = SubcutaneousTractControllerWrapper.Deactivate(_tractModel.Id, expectedMessage, expectSuccess, expectedStatusCode);
			WriteToConsole("result of dismissing Defendant: " + alert.Text);
			return ReturnToCase();
		}

		public SubcutaneousCaseEditTractWrapper GetModel(Action<SuitCaseTractModel3> action)
		{
			action(_tractModel);
			return this;
		}

		public SubcutaneousCaseEditTractWrapper GetNonMvbaClientTaxModel(Action<NonMvbaClientTractAngularModel> action)
		{
			action(_tractModel.NonMvbaClient);
			return this;
		}

		public SubcutaneousCaseNewPropertyAccountWrapper NewPropertyAccount()
		{
			var propertyAccountModel = SubcutaneousTractPropertyAccountControllerWrapper.New(_tractModel.Id);
            propertyAccountModel.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null);

            return new SubcutaneousCaseNewPropertyAccountWrapper(propertyAccountModel, CaseIdentifier);
		}

		public SubcutaneousCaseNewTractCoPlaintiffWrapper NewCoPlaintiff()
		{
			var tractCoPlaintiffModel = SubcutaneousTractCoPlaintiffControllerWrapper.New(_tractModel.Id);
			return new SubcutaneousCaseNewTractCoPlaintiffWrapper(tractCoPlaintiffModel, CaseIdentifier);
		}

		public SubcutaneousCaseEditTractWrapper Update()
		{
			SubcutaneousTractControllerWrapper.Update(_tractModel);

			return this;
		}

        public SubcutaneousCaseEditTractWrapper SaveNonMvbaClientTax(string expectedMessage = null, bool expectSuccess = true)
		{
			var nonMvbaClient = SubcutaneousTractControllerWrapper.AddNonMvbaClientTaxes(_tractModel.NonMvbaClient, expectedMessage, expectSuccess);
			_tractModel.NonMvbaClient = nonMvbaClient;
			return this;
		}

		public SubcutaneousCaseEditTractWrapper SavePriorSale(string expectedMessage = null, bool expectSuccess = true)
		{
			var priorSaleModel = SubcutaneousTractControllerWrapper.AddPriorSale(_tractModel.PriorSale, expectedMessage, expectSuccess);
			_tractModel.PriorSale = priorSaleModel;
			return this;
		}

		public SubcutaneousCaseEditTractWrapper Set(Action<SuitCaseTractModel3> action)
		{
			action(_tractModel);
			return this;
		}
	}
}