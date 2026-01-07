using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Tests.Core.Common.Messaging.SuitSystem.Messages
{
	[UsedImplicitly]
	public class AddressTests
	{
		[TestFixture]
		public class When_asked_if_Equal
		{
			[Test][Retry(2)]
			public void Address_with_AddressType_should_be_equal_to_address_without_AddressType()
			{
				var v1 = new Address
				{
					AddressType = AddressType.TaxOffice.Key,
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_CareOf_should_be_equal_to_address_with_CareOf_in_different_case()
			{
				var v1 = new Address
				{
					CareOf = "Bob",
					State = "Texas"
				};

				var v2 = new Address
				{
					CareOf = "BOB",
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_CareOf_should_NOT_be_equal_to_address_without_CareOf()
			{
				var v1 = new Address
				{
					CareOf = "Bob",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Address_with_City_should_be_equal_to_address_with_City_in_different_case()
			{
				var v1 = new Address
				{
					City = "Austin",
					State = "Texas"
				};

				var v2 = new Address
				{
					City = "AUSTIN",
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_City_should_NOT_be_equal_to_address_without_City()
			{
				var v1 = new Address
				{
					City = "Austin",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Address_with_EffectiveDate_should_be_equal_to_address_without_EffectiveDate()
			{
				var v1 = new Address
				{
					State = "Texas",
					EffectiveDate = new DateTime(2018, 8, 21)
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_ReturnDate_should_be_equal_to_address_without_ReturnDate()
			{
				var v1 = new Address
				{
					State = "Texas",
					ReturnDate = new DateTime(2018, 8, 21)
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_State_should_be_equal_to_address_with_State_in_different_case()
			{
				var v1 = new Address
				{
					ZipPlus = "abc123",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipPlus = "abc123",
					State = "TEXAS"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_State_should_NOT_be_equal_to_address_without_State()
			{
				var v1 = new Address
				{
					State = "Texas",
					City = "Austin"
				};

				var v2 = new Address
				{
					City = "Austin"
				};

				v1.Equals(v2).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Address_with_Street_should_be_equal_to_address_with_Street_in_different_case()
			{
				var v1 = new Address
				{
					Street = "700 Jeffrey Way",
					State = "Texas"
				};

				var v2 = new Address
				{
					Street = "700 JEFFREY WAY",
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_Street_should_NOT_be_equal_to_address_without_Street()
			{
				var v1 = new Address
				{
					Street = "700 Jeffrey Way",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Address_with_ZipCode_should_be_equal_to_address_with_ZipCode_in_different_case()
			{
				var v1 = new Address
				{
					ZipCode = "abc123",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipCode = "ABC123",
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_ZipCode_should_NOT_be_equal_to_address_without_ZipCode()
			{
				var v1 = new Address
				{
					ZipCode = "78665",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Address_with_ZipPlus_should_be_equal_to_address_with_ZipPlus_in_different_case()
			{
				var v1 = new Address
				{
					ZipPlus = "abc123",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipPlus = "ABC123",
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Address_with_ZipPlus_should_NOT_be_equal_to_address_without_ZipPlus()
			{
				var v1 = new Address
				{
					ZipPlus = "0001",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Address_with_ZipPlus_should_NOT_be_equal_to_address_with_different_ZipPlus()
			{
				var v1 = new Address
				{
					ZipPlus = "0001",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipPlus = "8301",
					State = "Texas"
				};

				v1.Equals(v2).ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_for_Hash
		{
			[Test][Retry(2)]
			public void Address_with_AddressType_should_NOT_have_the_same_hash_code_as_address_without_AddressType()
			{
				var v1 = new Address
				{
					AddressType = AddressType.TaxOffice.Key,
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_CareOf_should_have_the_same_hash_code_as_address_with_CareOf_in_different_case()
			{
				var v1 = new Address
				{
					CareOf = "Bob",
					State = "Texas"
				};

				var v2 = new Address
				{
					CareOf = "BOB",
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_CareOf_should_NOT_have_the_same_hash_code_as_address_without_CareOf()
			{
				var v1 = new Address
				{
					CareOf = "Bob",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_City_should_have_the_same_hash_code_as_address_with_City_in_different_case()
			{
				var v1 = new Address
				{
					City = "Austin",
					State = "Texas"
				};

				var v2 = new Address
				{
					City = "AUSTIN",
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_City_should_NOT_have_the_same_hash_code_as_address_without_City()
			{
				var v1 = new Address
				{
					City = "Austin",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_EffectiveDate_should_have_the_same_hash_code_as_address_without_EffectiveDate()
			{
				var v1 = new Address
				{
					State = "Texas",
					EffectiveDate = new DateTime(2018, 8, 21)
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_ReturnDate_should_have_the_same_hash_code_as_address_without_ReturnDate()
			{
				var v1 = new Address
				{
					State = "Texas",
					ReturnDate = new DateTime(2018, 8, 21)
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_State_should_have_the_same_hash_as_address_with_State_in_different_case()
			{
				var v1 = new Address
				{
					ZipPlus = "abc123",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipPlus = "abc123",
					State = "TEXAS"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_State_should_NOT_have_the_same_hash_code_as_address_without_State()
			{
				var v1 = new Address
				{
					State = "Texas",
					City = "Austin"
				};

				var v2 = new Address
				{
					City = "Austin"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_Street_should_have_the_same_hash_code_as_address_with_Street_in_different_case()
			{
				var v1 = new Address
				{
					Street = "700 Jeffrey Way",
					State = "Texas"
				};

				var v2 = new Address
				{
					Street = "700 JEFFREY WAY",
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_Street_should_NOT_have_the_same_hash_code_as_address_without_Street()
			{
				var v1 = new Address
				{
					Street = "700 Jeffrey Way",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_ZipCode_should_have_the_same_hash_code_as_address_with_ZipCode_in_different_case()
			{
				var v1 = new Address
				{
					ZipCode = "abc123",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipCode = "ABC123",
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_ZipCode_should_NOT_have_the_same_hash_code_as_address_without_ZipCode()
			{
				var v1 = new Address
				{
					ZipCode = "78665",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_ZipPlus_should_have_the_same_hash_as_address_with_ZipPlus_in_different_case()
			{
				var v1 = new Address
				{
					ZipPlus = "abc123",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipPlus = "ABC123",
					State = "Texas"
				};

				v1.Hash.ShouldBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_ZipPlus_should_NOT_have_the_same_hash_code_as_address_without_ZipPlus()
			{
				var v1 = new Address
				{
					ZipPlus = "0001",
					State = "Texas"
				};

				var v2 = new Address
				{
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}

			[Test][Retry(2)]
			public void Address_with_ZipPlus_should_NOT_have_the_same_hash_code_as_address_with_different_ZipPlus()
			{
				var v1 = new Address
				{
					ZipPlus = "0001",
					State = "Texas"
				};

				var v2 = new Address
				{
					ZipPlus = "8301",
					State = "Texas"
				};

				v1.Hash.ShouldNotBeEqualTo(v2.Hash);
			}
		}

		[TestFixture]
		public class When_asked_to_ToString
		{
			[Test][Retry(2)]
			public void Address_if_AddressType_Tax_Office__should_be_the_same_as_with_AddressType_taxoffice()
			{
				var v1 = new Address
				{
					AddressType = AddressType.TaxOffice.Description
				};

				var v2 = new Address
				{
					AddressType = AddressType.TaxOffice.Key
				};

				v1.ToString().ShouldBeEqualTo(v2.ToString());
			}
		}
	}
}