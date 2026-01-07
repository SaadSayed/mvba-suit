using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToAddressWithCountyTests
	{
		[TestFixture]
		public class When_asked_to_convert_AddressModel_to_Address_with_County : SubcutaneousIntegrationTestBase
		{
			private AngularUsAddressModel _addressModel;
			private IMediator _mediator;
			private AddressWithCounty _expectedAddress;
			private AddressWithCounty _result;
			private State _state;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_an_address_model_with_non_null_street()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_to_address_with_county)
					.With(Address_Model_with_non_null_street)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_model_with_null_street()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_to_address_with_county)
					.With(Address_Model_with_null_street)
					.Should(Map_the_values)
					.Verify();
			}

			private void Address_Model_with_non_null_street()
			{
				_state = State.Texas;
				_addressModel = new AngularUsAddressModel
				                {
					                CareOf = "c/o",
					                City = "Round Rock",
					                CountyName = "County",
					                State = new SemanticDropDownListModel{SelectedValue = GetStateDropDownListForCountryAngular.GetItem(_state)},
					                Street = "700 Jeffrey Way Suite 100",
					                ZipCode = "78665",
					                ZipPlus = "2417"
				                };
				_expectedAddress = new AddressWithCounty
				                   {
					                   CareOf = _addressModel.CareOf,
					                   City = _addressModel.City,
					                   County = _addressModel.CountyName,
					                   State = _state,
					                   Street = _addressModel.Street,
					                   ZipCode = _addressModel.ZipCode,
					                   ZipPlus = _addressModel.ZipPlus
				                   };
			}

			private void Address_Model_with_null_street()
			{
				_state = State.Texas;
				_addressModel = new AngularUsAddressModel
				                {
					                CareOf = "c.o",
					                City = "Round Rock",
					                State = new SemanticDropDownListModel{SelectedValue = GetStateDropDownListForCountryAngular.GetItem(_state) },
					                Street = null,
					                ZipCode = "78665",
					                ZipPlus = "2417"
				                };

				_expectedAddress = new AddressWithCounty
				                   {
					                   CareOf = _addressModel.CareOf,
					                   City = _addressModel.City,
					                   County = _addressModel.CountyName,
					                   State = _state,
					                   Street = null,
					                   ZipCode = _addressModel.ZipCode,
					                   ZipPlus = _addressModel.ZipPlus
				                   };
			}

			private void Asked_to_convert_to_address_with_county()
			{
				_result = _mediator.Send(new ConvertToAddressWithCounty.Request(_addressModel)).Result;
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<AddressWithCounty>();
				var result = mapperTester.Verify(_result, _expectedAddress);
				result.IsValid.ShouldBeTrue(result.ToString());
			}
		}
	}
}