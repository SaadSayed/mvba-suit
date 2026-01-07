using System.Diagnostics;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Service.Mediator.GetAccumailedAddressForAngularTests
{
    [TestFixture]
    public class When_asked_to_ConvertRequestToAddress2Model
    {
        [Test][Retry(2)]
        public void Given_request_is_created_with_an_Address2Model__Should_map_all_address_fields()
        {
            var input = new AngularUsAddressModel
            {
                Street = "608 S Center St",
                City = "Forney",
                State = new SemanticDropDownListModel { SelectedValue = new DropDownListItemModel { Key = "tx" } },
                ZipCode = "75126",
                ZipPlus = "8868"
            };
            var request = new GetAccumailedAddressForAngular.Request(input);
            var result = GetAccumailedAddressForAngular.MapRequestToAddress2Model(request);
            result.Street.ShouldBeEqualTo(input.Street);
            result.City.ShouldBeEqualTo(input.City);
            result.State.ShouldNotBeNull();
            Debug.Assert(result.State.SelectedValue != null, "result.State.SelectedValue != null");
            result.State.SelectedValue.Key.ShouldBeEqualTo(input.State.SelectedValue.Key);
            result.ZipCode.ShouldBeEqualTo(input.ZipCode);
            result.ZipPlus.ShouldBeEqualTo(input.ZipPlus);
        }
        [Test][Retry(2)]
        public void Given_request_is_created_with_an_AddressRequestModel__Should_map_all_address_fields()
        {
            var input = new AddressRequestModel
            {
                Street = "608 S Center St",
                City = "Forney",
                State = new DropDownListRequestModelHavingSelectedValueWithKey{SelectedValue = new SelectedValueWithKey{Key = "tx" } },
                ZipCode = "75126",
                ZipPlus = "8868"
            };
            var request = new GetAccumailedAddressForAngular.Request(input);
            var result = GetAccumailedAddressForAngular.MapRequestToAddress2Model(request);
            result.Street.ShouldBeEqualTo(input.Street);
            result.City.ShouldBeEqualTo(input.City);
            result.State.ShouldNotBeNull();
            Debug.Assert(result.State.SelectedValue != null, "result.State.SelectedValue != null");
            result.State.SelectedValue.Key.ShouldBeEqualTo(input.State.SelectedValue.Key);
            result.ZipCode.ShouldBeEqualTo(input.ZipCode);
            result.ZipPlus.ShouldBeEqualTo(input.ZipPlus);
        }
    }
}