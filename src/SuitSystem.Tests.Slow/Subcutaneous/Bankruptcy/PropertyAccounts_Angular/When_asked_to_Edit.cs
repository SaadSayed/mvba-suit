using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_Angular
{
    [TestFixture]
    public class When_asked_to_Edit : SubcutaneousIntegrationTestBase
    {
        private BankruptcyTract _bankruptcyTract;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bankruptcyTract = Common.CreateCaseAndTract();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);
            model.AccountNumber.ShouldNotBeNull();
            model.AccountNumber.ShouldNotBeEmpty();

            var saveResult = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model);
            saveResult.AccountNumber.ShouldNotBeNull();
            saveResult.AccountNumber.ShouldNotBeEmpty();

            var saved = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Edit(saveResult.Id);
            saved.AccountNumber.ShouldNotBeNull();
            saved.AccountNumber.ShouldBeEqualTo(model.AccountNumber);
            saved.Jurisdiction.ShouldNotBeNull();
            saved.Jurisdiction.SelectedValue.ShouldNotBeNull();
            saved.Jurisdiction.SelectedValue?.Key.ShouldBeEqualTo(model.Jurisdiction.SelectedValue?.Key);
        }


        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_PropertyType__should_populate_the_model()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);
            model.PropertyType = new SemanticDropDownListModel
            {
                SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Real)
            };

            var saved = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model);
            saved.PropertyType.SelectedValue?.Key.ShouldBeEqualTo(model.PropertyType.SelectedValue.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_GeoNumber__should_populate_the_model()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);
            model.GeoNumber = Guid.NewGuid().ToString();

            var saved = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model);
            saved.GeoNumber.ShouldBeEqualTo(model.GeoNumber);
        }
    }
}