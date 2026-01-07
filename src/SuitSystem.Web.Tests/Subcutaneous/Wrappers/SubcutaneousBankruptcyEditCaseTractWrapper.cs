using System;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseNewTractWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private BankruptcyTractAngularModel _tractModel;
	    private readonly SubcutaneousBankruptcyCaseWrapper _caseWrapper;

	    public SubcutaneousBankruptcyCaseNewTractWrapper(BankruptcyTractAngularModel tractModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
		    _tractModel = tractModel;
		    _caseWrapper = caseWrapper;
		}
		public SubcutaneousBankruptcyCaseNewTractWrapper GetModel(Action<BankruptcyTractAngularModel> action)
		{
			action(_tractModel);
			return this;
		}

		public SubcutaneousBankruptcyEditCaseTractWrapper Save()
		{
            _tractModel.Id.ShouldBeEqualTo(null, "call .Update() instead of .Save() for existing");
            SetRequiredFields();
            _tractModel = SubcutaneousBankruptcyTractControllerWrapper.Save(_tractModel);

			Subcutaneous.ProcessMessages();
			return new SubcutaneousBankruptcyEditCaseTractWrapper(_tractModel, _caseWrapper);
		}

		private SubcutaneousBankruptcyCaseNewTractWrapper SetRequiredFields()
		{
			if (string.IsNullOrEmpty(_tractModel.AccountNumber))
			{
				_tractModel.AccountNumber = NewTestObject.Tract().AccountNumber;
			}
			if (_tractModel.SitusAddress is null)
			{
				_tractModel.SitusAddress = new AngularUsAddressModel();
            }
            if (_tractModel.PropertyType?.SelectedValue?.Key is null || string.IsNullOrEmpty(_tractModel.PropertyType.SelectedValue.Key))
            {
                if (_tractModel.PropertyType is null)
                {
                    _tractModel.PropertyType = new SemanticDropDownListModel();
                }

                _tractModel.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null);
            }
            return this;
		}
		public SubcutaneousBankruptcyCaseNewTractWrapper Set(Action<BankruptcyTractAngularModel> action)
		{
			action(_tractModel);
			return this;
		}
	}
	public class SubcutaneousBankruptcyEditCaseTractWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private BankruptcyTractAngularModel _tractModel;
	    private readonly SubcutaneousBankruptcyCaseWrapper _caseWrapper;

	    public SubcutaneousBankruptcyEditCaseTractWrapper(BankruptcyTractAngularModel tractModel, SubcutaneousBankruptcyCaseWrapper caseWrapper)
			: base(caseWrapper)
		{
		    _tractModel = tractModel;
		    _caseWrapper = caseWrapper;
		}

		public SubcutaneousBankruptcyCaseWrapper Delete()
        {
            SubcutaneousBankruptcyTractControllerWrapper.Delete(_tractModel.Id);
            return BankruptcyCaseWrapper;
        }

		public SubcutaneousBankruptcyCaseWrapper Dismiss(string expectedMessage = null)
		{
            var request = new DeactivateBankruptcyTractAngular.Request
            {
                Id = _tractModel.Id
            };
            var alert = SubcutaneousBankruptcyTractControllerWrapper.Deactivate(request, expectedMessage, expectedMessage is null);
			WriteToConsole("result of dismissing Defendant: " + alert.Text);
			return BankruptcyCaseWrapper;
		}

        public SubcutaneousBankruptcyCaseEditPropertyAccountWrapper EditPropertyAccount(BankruptcyPropertyAccountAngularModel propertyAccountModel)
        {
            return new SubcutaneousBankruptcyCaseEditPropertyAccountWrapper(propertyAccountModel, _caseWrapper);
        }

		public SubcutaneousBankruptcyEditCaseTractWrapper GetModel(Action<BankruptcyTractAngularModel> action)
		{
			action(_tractModel);
			return this;
		}

		public SubcutaneousBankruptcyCaseNewPropertyAccountWrapper NewPropertyAccount()
		{
            var propertyAccountModel = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_tractModel.Id);

			return new SubcutaneousBankruptcyCaseNewPropertyAccountWrapper(propertyAccountModel, BankruptcyCaseWrapper);
		}

		public SubcutaneousBankruptcyEditCaseTractWrapper Update()
		{
            _tractModel.Id.ShouldNotBeNull("call .Save() instead of .Update() for new");
            SetRequiredFields();
			_tractModel = SubcutaneousBankruptcyTractControllerWrapper.Update(_tractModel);

			Subcutaneous.ProcessMessages();
			return this;
		}

		private SubcutaneousBankruptcyEditCaseTractWrapper SetRequiredFields()
		{
			if (string.IsNullOrEmpty(_tractModel.AccountNumber))
			{
				_tractModel.AccountNumber = NewTestObject.Tract().AccountNumber;
			}
			if (_tractModel.SitusAddress is null)
			{
				_tractModel.SitusAddress = new AngularUsAddressModel();
			}
			return this;
		}
		public SubcutaneousBankruptcyEditCaseTractWrapper Set(Action<BankruptcyTractAngularModel> action)
		{
			action(_tractModel);
			return this;
		}
	}
}