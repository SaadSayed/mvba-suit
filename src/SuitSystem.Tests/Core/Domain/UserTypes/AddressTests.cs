using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain.UserTypes
{
	[UsedImplicitly]
	public class AddressTests
	{
		[TestFixture]
		public class When_asked_to_compare_addresses
		{
			private Address _address;
			private Address _inputAddress;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_address = new Address
					{
						Street = "Street 1",
						City = "City 1",
						State = State.Texas,
						ZipCode = "12345",
						ZipPlus = "1111"
					};
			}

			[Test][Retry(2)]
			public void Given_addresses_are_the_same()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_are_the_same)
					.Should(get_that_addresses_are_same)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_addresses_differ_by_city_only()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_differ_by_city_only)
					.Should(get_that_addresses_are_different)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_addresses_differ_by_state_only()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_differ_by_state_only)
					.Should(get_that_addresses_are_different)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_addresses_differ_by_state_only_and_one_state_is_null()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_differ_by_state_only_and_one_state_is_null)
					.Should(get_that_addresses_are_different)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_addresses_differ_by_street_only()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_differ_by_street_only)
					.Should(get_that_addresses_are_different)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_addresses_differ_by_zipcode_only()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_differ_by_zipcode_only)
					.Should(get_that_addresses_are_different)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_addresses_differ_by_zipplus_only()
			{
				Test.Given(_address)
					.When(equals_is_called)
					.With(addresses_differ_by_zipplus_only)
					.Should(get_that_addresses_are_different)
					.Verify();
			}

			private void addresses_are_the_same()
			{
				_inputAddress = new Address
					{
						Street = "Street 1",
						City = "City 1",
						State = State.Texas,
						ZipCode = "12345",
						ZipPlus = "1111"
					};
			}

			private void addresses_differ_by_city_only()
			{
				_inputAddress = new Address
					{
						Street = "Street 1",
						City = "City 2",
						State = State.Texas,
						ZipCode = "12345",
						ZipPlus = "1111"
					};
			}

			private void addresses_differ_by_state_only()
			{
				_inputAddress = new Address
					{
						Street = "Street 1",
						City = "City 1",
						State = State.NewYork,
						ZipCode = "12345",
						ZipPlus = "1111"
					};
			}

			private void addresses_differ_by_state_only_and_one_state_is_null()
			{
				_inputAddress = new Address
					{
						Street = "Street 1",
						City = "City 1",
						State = null,
						ZipCode = "12345",
						ZipPlus = "1111"
					};
			}

			private void addresses_differ_by_street_only()
			{
				_inputAddress = new Address
					{
						Street = "Street 2",
						City = "City 1",
						State = State.Texas,
						ZipCode = "12345",
						ZipPlus = "1111"
					};
			}

			private void addresses_differ_by_zipcode_only()
			{
				_inputAddress = new Address
					{
						Street = "Street 1",
						City = "City 1",
						State = State.Texas,
						ZipCode = "45678",
						ZipPlus = "1111"
					};
			}

			private void addresses_differ_by_zipplus_only()
			{
				_inputAddress = new Address
					{
						Street = "Street 1",
						City = "City 1",
						State = State.Texas,
						ZipCode = "12345",
						ZipPlus = "5555"
					};
			}

			private void equals_is_called()
			{
				_result = _address.Equals(_inputAddress);
			}

			private void get_that_addresses_are_different()
			{
				_result.ShouldBeFalse();
			}

			private void get_that_addresses_are_same()
			{
				_result.ShouldBeTrue();
			}
		}
	}
}