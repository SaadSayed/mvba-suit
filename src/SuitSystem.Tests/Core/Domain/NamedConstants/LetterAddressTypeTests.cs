using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class LetterAddressTypeTests
	{
		[TestFixture]
		public class When_asked_to_get_the_address_if_valid
		{
			[Test][Retry(2)]
			public void Given_AlternateAddress_and_Jurisdiction_AlternateAddress_is_null__Should_return_null()
			{
				var addressTyp = LetterAddressType.Alternate;
				var jurisdiction = new Jurisdiction
				{
					AlternateAddress = null
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_AlternateAddress_and_Jurisdiction_AlternateAddress_is_valid__Should_return_the_address()
			{
				var addressTyp = LetterAddressType.Alternate;
				var jurisdiction = new Jurisdiction
				{
					AlternateAddress = Constants.MvbaAddress.AsDomainAddress
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeSameInstanceAs(jurisdiction.AlternateAddress);
			}

			[Test][Retry(2)]
			public void Given_BranchOffice_and_Jurisdiction_BranchOffice_is_null__Should_return_null()
			{
				var addressTyp = LetterAddressType.BranchOffice;
				var jurisdiction = new Jurisdiction
				{
					BranchOffice = null
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_BranchOffice_and_Jurisdiction_BranchOffice_MailingAddress_is_not_valid__Should_return_null()
			{
				var addressTyp = LetterAddressType.BranchOffice;
				var jurisdiction = new Jurisdiction
				{
					BranchOffice = new Office
					{
						MailingAddress = new Address
						{
							Street = null
						}
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_BranchOffice_and_Jurisdiction_BranchOffice_MailingAddress_is_null__Should_return_null()
			{
				var addressTyp = LetterAddressType.BranchOffice;
				var jurisdiction = new Jurisdiction
				{
					BranchOffice = new Office
					{
						MailingAddress = null
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_BranchOffice_and_Jurisdiction_BranchOffice_MailingAddress_is_valid__Should_return_the_address()
			{
				var addressTyp = LetterAddressType.BranchOffice;
				var jurisdiction = new Jurisdiction
				{
					BranchOffice = new Office
					{
						MailingAddress = Constants.MvbaAddress.AsDomainAddress
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeSameInstanceAs(jurisdiction.BranchOffice.MailingAddress);
			}

			[Test][Retry(2)]
			public void Given_FieldOffice_and_Jurisdiction_FieldOffice_is_null__Should_return_null()
			{
				var addressTyp = LetterAddressType.FieldOffice;
				var jurisdiction = new Jurisdiction
				{
					FieldOffice = null
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_FieldOffice_and_Jurisdiction_FieldOffice_MailingAddress_is_not_valid__Should_return_null()
			{
				var addressTyp = LetterAddressType.FieldOffice;
				var jurisdiction = new Jurisdiction
				{
					FieldOffice = new Office
					{
						MailingAddress = new Address
						{
							Street = null
						}
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_FieldOffice_and_Jurisdiction_FieldOffice_MailingAddress_is_null__Should_return_null()
			{
				var addressTyp = LetterAddressType.FieldOffice;
				var jurisdiction = new Jurisdiction
				{
					FieldOffice = new Office
					{
						MailingAddress = null
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_FieldOffice_and_Jurisdiction_FieldOffice_MailingAddress_is_valid__Should_return_the_address()
			{
				var addressTyp = LetterAddressType.FieldOffice;
				var jurisdiction = new Jurisdiction
				{
					FieldOffice = new Office
					{
						MailingAddress = Constants.MvbaAddress.AsDomainAddress
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeSameInstanceAs(jurisdiction.FieldOffice.MailingAddress);
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_and_Jurisdiction_MailingAddress_is_not_valid__Should_return_null()
			{
				var addressTyp = LetterAddressType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					MailingAddress = new Address
					{
						Street = null
					}
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_and_Jurisdiction_MailingAddress_is_null__Should_return_null()
			{
				var addressTyp = LetterAddressType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					MailingAddress = null
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_Jurisdiction_and_Jurisdiction_MailingAddress_is_valid__Should_return_the_address()
			{
				var addressTyp = LetterAddressType.Jurisdiction;
				var jurisdiction = new Jurisdiction
				{
					MailingAddress = Constants.MvbaAddress.AsDomainAddress
				};
				var result = addressTyp.GetAddressIfValid(jurisdiction);
				result.ShouldBeSameInstanceAs(jurisdiction.MailingAddress);
			}
		}
	}
}