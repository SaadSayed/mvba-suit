using System.Diagnostics;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.DefendantsControllerTests
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Defendant>());
        }

        [Test][Retry(2)]
        public void Given_a_valid_mailing_address_having_country_as_US_but_without_other_address_fields__should_update_the_defendant()
        {
            var @case = Common.CreateCase();
            var defendant = Common.CreateDefendant(@case);
            var defendantModel = SubcutaneousDefendantsControllerWrapper.Edit(defendant.Id.ToString());
            defendantModel.HasMailingAddress = true;
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Country = new SemanticDropDownListModel
                {
                    SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
                }
            };

            SubcutaneousDefendantsControllerWrapper.Update(defendantModel); // implicit
        }

        [Test][Retry(2)]
        public void Given_a_valid_mailing_address__should_update_the_defendant()
        {
            var @case = Common.CreateCase();
            var defendant = Common.CreateDefendant(@case);
            var defendantModel = SubcutaneousDefendantsControllerWrapper.Edit(defendant.Id.ToString());

            defendantModel.HasMailingAddress = true;
            // ReSharper disable once UseObjectOrCollectionInitializer
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665"
            };

            defendantModel.MailingAddress.Country = new SemanticDropDownListModel
            {
                SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
            };

            SubcutaneousDefendantsControllerWrapper.Update(defendantModel); // implicit
        }

        [Test][Retry(2)]
        public void Given_a_mailing_address_without_state_or_country__should_show_an_error()
        {
            var @case = Common.CreateCase();
            var defendant = Common.CreateDefendant(@case);
            var defendantModel = SubcutaneousDefendantsControllerWrapper.Edit(defendant.Id.ToString());

            defendantModel.HasMailingAddress = true;
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel(),
                ZipCode = "78665"
            };

            SubcutaneousDefendantsControllerWrapper.Update(defendantModel, ValidateMailingAddress.CountryCannotBeBlankInMailingAddress, false);
        }

        [Test][Retry(2)]
        public void Given_a_valid_mailing_address_without_country__should_succeed_and_set_country_to_that_of_the_state()
        {
            var @case = Common.CreateCase();
            var defendant = Common.CreateDefendant(@case);
            var defendantModel = SubcutaneousDefendantsControllerWrapper.Edit(defendant.Id.ToString());

            defendantModel.HasMailingAddress = true;
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665"
            };

            var result = SubcutaneousDefendantsControllerWrapper.Update(defendantModel);
            Debug.Assert(result.MailingAddress.Country.SelectedValue != null, "result.MailingAddress.Country.SelectedValue != null");
            result.MailingAddress.Country.SelectedValue.Key.ShouldBeEqualTo(State.Texas.Country.Key);
        }

        [Test][Retry(2)]
        public void Given_a_valid_mailing_address_without_street__should_show_an_error()
        {
            var @case = Common.CreateCase();
            var defendant = Common.CreateDefendant(@case);
            var defendantModel = SubcutaneousDefendantsControllerWrapper.Edit(defendant.Id.ToString());

            defendantModel.HasMailingAddress = true;
            // ReSharper disable once UseObjectOrCollectionInitializer
            defendantModel.MailingAddress = new AngularUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665"
            };

            defendantModel.MailingAddress.Country = new SemanticDropDownListModel
            {
                SelectedValue = CountriesDropDownList.GetItem(Country.UnitedStates)
            };
            defendantModel.MailingAddress.Street = "";

            SubcutaneousDefendantsControllerWrapper.Update(defendantModel, ValidateMailingAddress.StreetCityStateAndZipCodeCannotBeBlankInMailingAddress, false);
        }
    }

}