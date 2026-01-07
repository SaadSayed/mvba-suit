using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToAddressModelTests
	{
		[TestFixture]
		public class When_asked_to_convert_Address_with_county_to_AddressModel : SubcutaneousIntegrationTestBase
		{
			private AddressWithCounty _address;
			private IMediator _mediator;
			private AddressModel _expectedAddressModel;
			private AddressModel _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_an_address()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_to_address_model)
					.With(Address_with_non_null_street)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_null_zip_plus()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_to_address_model)
					.With(Address_with_non_null_street_and_null_zip_plus)
					.Should(Map_the_values)
					.Verify();
			}

			private void Address_with_non_null_street()
			{
				_address = new AddressWithCounty
					{
						CareOf = "Care Of",
						City = "Round Rock",
						County = "County",
						State = State.Texas,
						Street = "700 Jeffrey Way Suite 100",
						ZipCode = "78665",
						ZipPlus = "2417"
					};

				_expectedAddressModel = new AddressModel
					{
						CareOf = _address.CareOf,
						City = _address.City,
						CountyName = _address.County,
						State = _address.State.StateCode,
                        StateObj = GetStateDropDownListForCountryAngular.GetItem(_address.State).ToKeyValue(),
						Street = _address.Street,
						ZipCode = _address.ZipCode,
						ZipPlus = _address.ZipPlus
					};
			}

			private void Address_with_non_null_street_and_null_zip_plus()
			{
				_address = new AddressWithCounty
					{
						CareOf = "Care Of",
						City = "Round Rock",
						County = "County",
						State = State.Texas,
						Street = "700 Jeffrey Way Suite 100",
						ZipCode = "78665",
						ZipPlus = null
					};

				_expectedAddressModel = new AddressModel
					{
						CareOf = _address.CareOf,
						City = _address.City,
						CountyName = _address.County,
						State = _address.State.StateCode,
                        StateObj = GetStateDropDownListForCountryAngular.GetItem(_address.State).ToKeyValue(),
						Street = _address.Street,
						ZipCode = _address.ZipCode,
						ZipPlus = ""
					};
			}

			private void Asked_to_convert_to_address_model()
			{
				_result = _mediator.Send(new ConvertToAddressModel.Request(_address)).Result;
			}

			private void Map_the_values()
			{
			    _result.CareOf.ShouldBeEqualTo(_expectedAddressModel.CareOf);
                _result.Street.ShouldBeEqualTo(_expectedAddressModel.Street);
			    _result.City.ShouldBeEqualTo(_expectedAddressModel.City);
			    _result.CountyName.ShouldBeEqualTo(_expectedAddressModel.CountyName);
			    _result.State.ShouldBeEqualTo(_expectedAddressModel.State);
			    _result.StateObj.Key.ShouldBeEqualTo(_expectedAddressModel.StateObj.Key);
			    _result.StateObj.Value.ShouldBeEqualTo(_expectedAddressModel.StateObj.Value);
			    _result.ZipCode.ShouldBeEqualTo(_expectedAddressModel.ZipCode);
			    _result.ZipPlus.ShouldBeEqualTo(_expectedAddressModel.ZipPlus);
			}
		}

		[TestFixture]
		public class When_asked_to_convert_Address_without_county_to_AddressModel : SubcutaneousIntegrationTestBase
		{
			private Address _address;
			private IMediator _mediator;
			private AddressModel _expectedAddressModel;
			private AddressModel _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_an_address()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_to_address_model)
					.With(Address_with_non_null_street)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_null_zip_plus()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_to_address_model)
					.With(Address_with_non_null_street_and_null_zip_plus)
					.Should(Map_the_values)
					.Verify();
			}

			private void Address_with_non_null_street()
			{
				_address = new Address
					{
						CareOf = "Care Of",
						City = "Round Rock",
						State = State.Texas,
						Street = "700 Jeffrey Way Suite 100",
						ZipCode = "78665",
						ZipPlus = "2417"
					};

				_expectedAddressModel = new AddressModel
					{
						CareOf = _address.CareOf,
						City = _address.City,
						State = _address.State.StateCode,
                        StateObj = GetStateDropDownListForCountryAngular.GetItem(_address.State).ToKeyValue(),
						Street = _address.Street,
						ZipCode = _address.ZipCode,
						ZipPlus = _address.ZipPlus
					};
			}

			private void Address_with_non_null_street_and_null_zip_plus()
			{
				_address = new Address
					{
						CareOf = "Care Of",
						City = "Round Rock",
						State = State.Texas,
						Street = "700 Jeffrey Way Suite 100",
						ZipCode = "78665",
						ZipPlus = ""
					};

				_expectedAddressModel = new AddressModel
					{
						CareOf = _address.CareOf,
						City = _address.City,
						State = _address.State.StateCode,
                        StateObj = GetStateDropDownListForCountryAngular.GetItem(_address.State).ToKeyValue(),
						Street = _address.Street,
						ZipCode = _address.ZipCode,
						ZipPlus = _address.ZipPlus
					};
			}

			private void Asked_to_convert_to_address_model()
			{
				_result = _mediator.Send(new ConvertToAddressModel.Request(_address)).Result;
			}

			private void Map_the_values()
			{
                _result.CareOf.ShouldBeEqualTo(_expectedAddressModel.CareOf);
                _result.Street.ShouldBeEqualTo(_expectedAddressModel.Street);
                _result.City.ShouldBeEqualTo(_expectedAddressModel.City);
                _result.State.ShouldBeEqualTo(_expectedAddressModel.State);
                _result.StateObj.Key.ShouldBeEqualTo(_expectedAddressModel.StateObj.Key);
                _result.StateObj.Value.ShouldBeEqualTo(_expectedAddressModel.StateObj.Value);
                _result.ZipCode.ShouldBeEqualTo(_expectedAddressModel.ZipCode);
                _result.ZipPlus.ShouldBeEqualTo(_expectedAddressModel.ZipPlus);
			}
		}
	}
}