using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class ConvertToContactDetailsTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Address_with_county : IntegrationTestBase
		{
			private AddressWithCounty _address;
			private ContactDetails _expectedContactDetails;
			private ContactDetails _result;
			private ContactDetailsState _state;
			private IMediator _mediator;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
				_state = new ContactDetailsState
				         {
					         Name = "Texas",
							 StateCode = "TX"
				         };
			}

			[Test][Retry(2)]
			public void Given_an_address()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_an_address_to_contact_details)
					.With(Address_with_county)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_phone_number_fax_number()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_an_address_with_phone_number_and_fax_number_to_contact_details)
					.With(Address_with_county)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_phone_number_fax_number_as_string()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_an_address_with_phone_number_and_fax_number_as_string_to_contact_details)
					.With(Address_with_county)
					.Should(Map_the_values)
					.Verify();
			}

			private void Address_with_county()
			{
				SetAddress();
			}

			private void Asked_to_convert_an_address_to_contact_details()
			{
				_expectedContactDetails = new ContactDetails
				{
					City = _address.City,
					County = _address.County,
					State = _state,
					Street = _address.Street,
					ZipCode = _address.ZipCode,
					ZipPlus = _address.ZipPlus,
					PhoneNumber = "",
					FaxNumber = ""
				};
				_result = _mediator.Send(new ConvertToContactDetails.Request(_address, "", "")).Result;
			}

			private void Asked_to_convert_an_address_with_phone_number_and_fax_number_as_string_to_contact_details()
			{
				var phone = new Phone
				            {
					            Number = "(512) 123-4567",
					            Extension = "123"
				            };

				var fax = new Phone
				          {
					          Number = "(512) 142-3565",
					          Extension = "123"
				          };

				_expectedContactDetails = new ContactDetails
				                          {
					                          City = _address.City,
					                          County = _address.County,
					                          State = _state,
					                          Street = _address.Street,
					                          ZipCode = _address.ZipCode,
					                          ZipPlus = _address.ZipPlus,
					                          PhoneNumber = phone.ToString(),
					                          FaxNumber = fax.ToString()
				                          };

				_result = _mediator.Send(new ConvertToContactDetails.Request(_address, phone.ToString(), fax.ToString())).Result;
			}

			private void Asked_to_convert_an_address_with_phone_number_and_fax_number_to_contact_details()
			{
				var phone = new Phone
				            {
					            Number = "(512) 123-4567",
					            Extension = "123"
				            };

				var fax = new Phone
				          {
					          Number = "(512) 142-3565",
					          Extension = "123"
				          };

				_expectedContactDetails = new ContactDetails
				                          {
					                          City = _address.City,
					                          County = _address.County,
					                          State = _state,
					                          Street = _address.Street,
					                          ZipCode = _address.ZipCode,
					                          ZipPlus = _address.ZipPlus,
					                          PhoneNumber = phone.ToString(),
					                          FaxNumber = fax.ToString()
				                          };

				_result = _mediator.Send(new ConvertToContactDetails.Request(_address, phone, fax)).Result;
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<ContactDetails>();
				var result = mapperTester.Verify(_result, _expectedContactDetails);
				result.IsValid.ShouldBeTrue(result.ToString());
			}

			private void SetAddress()
			{
				_address = new AddressWithCounty
				           {
					           City = "Round Rock",
					           County = "County",
					           State = State.Texas,
					           Street = "700 Jeffrey Way Suite 100",
					           ZipCode = "78665",
					           ZipPlus = "2417"
				           };
			}
		}

		[TestFixture]
		public class When_asked_to_convert_a_Address_without_county : IntegrationTestBase
		{
			private Address _address;
			private IMediator _mediator;
			private ContactDetails _expectedContactDetails;
			private ContactDetails _result;
			private ContactDetailsState _state;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
				_state = new ContactDetailsState
				         {
					         Name = "Texas",
							 StateCode = "TX"
				         };
			}

			[Test][Retry(2)]
			public void Given_an_address()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_an_address_to_contact_details)
					.With(Address_without_county)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_phone_number_fax_number()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_an_address_with_phone_number_and_fax_number_to_contact_details)
					.With(Address_without_county)
					.Should(Map_the_values)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_phone_number_fax_number_as_string()
			{
				Test.Given(_mediator)
					.When(Asked_to_convert_an_address_with_phone_number_and_fax_number_as_string_to_contact_details)
					.With(Address_without_county)
					.Should(Map_the_values)
					.Verify();
			}

			private void Address_without_county()
			{
				SetAddress();
			}

			private void Asked_to_convert_an_address_to_contact_details()
			{
				_expectedContactDetails = new ContactDetails
				                          {
					                          City = _address.City,
					                          State = _state,
					                          Street = _address.Street,
					                          ZipCode = _address.ZipCode,
					                          ZipPlus = _address.ZipPlus,
					                          PhoneNumber = "",
					                          FaxNumber = ""
				                          };

				_result = _mediator.Send(new ConvertToContactDetails.Request(_address, "", "")).Result;
			}

			private void Asked_to_convert_an_address_with_phone_number_and_fax_number_as_string_to_contact_details()
			{
				var phone = new Phone
				            {
					            Number = "(512) 123-4567",
					            Extension = "123"
				            };

				var fax = new Phone
				          {
					          Number = "(512) 142-3565",
					          Extension = "123"
				          };

				_expectedContactDetails = new ContactDetails
				                          {
					                          City = _address.City,
					                          State = _state,
					                          Street = _address.Street,
					                          ZipCode = _address.ZipCode,
					                          ZipPlus = _address.ZipPlus,
					                          PhoneNumber = phone.ToString(),
					                          FaxNumber = fax.ToString()
				                          };

				_result = _mediator.Send(new ConvertToContactDetails.Request(_address, phone.ToString(), fax.ToString())).Result;
			}

			private void Asked_to_convert_an_address_with_phone_number_and_fax_number_to_contact_details()
			{
				var phone = new Phone
				            {
					            Number = "(512) 123-4567",
					            Extension = "123"
				            };

				var fax = new Phone
				          {
					          Number = "(512) 142-3565",
					          Extension = "123"
				          };

				_expectedContactDetails = new ContactDetails
				                          {
					                          City = _address.City,
					                          State = _state,
					                          Street = _address.Street,
					                          ZipCode = _address.ZipCode,
					                          ZipPlus = _address.ZipPlus,
					                          PhoneNumber = phone.ToString(),
					                          FaxNumber = fax.ToString()
				                          };

				_result = _mediator.Send(new ConvertToContactDetails.Request(_address, phone, fax)).Result;
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<ContactDetails>();
				var result = mapperTester.Verify(_result, _expectedContactDetails);
				result.IsValid.ShouldBeTrue(result.ToString());
			}

			private void SetAddress()
			{
				_address = new Address
				           {
					           City = "Round Rock",
					           State = State.Texas,
					           Street = "700 Jeffrey Way Suite 100",
					           ZipCode = "78665",
					           ZipPlus = "2417"
				           };
			}
		}
	}
}