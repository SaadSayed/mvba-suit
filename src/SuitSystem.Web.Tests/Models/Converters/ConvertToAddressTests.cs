using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToAddressTests
	{
		[TestFixture]
		public class When_asked_to_convert_AddressModel_to_Address
		{
			private AddressModel _addressModel;
			private ConvertToAddress _converter;
			private Address _expectedAddress;
			private Address _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_converter = new ConvertToAddress();
			}

			[Test][Retry(2)]
			public void Given_an_address_model_with_non_null_street()
			{
				Test.Given(_converter)
					.When(Asked_to_convert_to_address_without_county)
					.With(Address_Model_with_non_null_street)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_model_with_null_street()
			{
				Test.Given(_converter)
					.When(Asked_to_convert_to_address_without_county)
					.With(Address_Model_with_null_street)
					.Should(Map_the_values)
					.Verify();
			}

			private void Address_Model_with_non_null_street()
			{
				_addressModel = new AddressModel
				                {
					                City = "Round Rock",
									State = State.Texas.Key,
					                Street = "700 Jeffrey Way Suite 100",
					                ZipCode = "78665",
					                ZipPlus = "2417"
				                };
				_expectedAddress = new Address
				                   {
					                   City = _addressModel.City,
									   State = State.Texas,
					                   Street = _addressModel.Street,
					                   ZipCode = _addressModel.ZipCode,
					                   ZipPlus = _addressModel.ZipPlus
				                   };
			}

			private void Address_Model_with_null_street()
			{
				_addressModel = new AddressModel
				                {
					                CareOf = "c/o",
					                City = "Round Rock",
									State = State.Texas.Key,
					                Street = null,
					                ZipCode = "78665",
					                ZipPlus = "2417"
				                };

				_expectedAddress = new Address
				                   {
					                   CareOf = _addressModel.CareOf,
					                   City = _addressModel.City,
									   State = State.Texas,
					                   Street = null,
					                   ZipCode = _addressModel.ZipCode,
					                   ZipPlus = _addressModel.ZipPlus
				                   };
			}

			private void Asked_to_convert_to_address_without_county()
			{
				_result = ConvertToAddress.Convert(_addressModel.CareOf, _addressModel.Street, _addressModel.City, State.GetFor(_addressModel.State), _addressModel.ZipCode, _addressModel.ZipPlus);
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<Address>();
				var result = mapperTester.Verify(_result, _expectedAddress);
				result.IsValid.ShouldBeTrue(result.ToString());
			}
		}
	}
}