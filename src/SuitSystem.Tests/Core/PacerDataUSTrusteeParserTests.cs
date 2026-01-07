using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataUSTrusteeParserTests
	{
		[TestFixture]
		public class Given_a_US_trustee_who_is_a_Common_Bankruptcy_Trustee : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Address _commonAddress;
			private string _commonPhoneNumber;
			private Participant _usTrustee;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataUSTrustee>();
				var group = grouped.First(parser.IsMatch);

				_commonPhoneNumber = "512-942-5502";
				_commonAddress = new Address
					{
						Street = "123 Main St.",
						City = "Dallas",
						State = State.Texas,
						ZipCode = "78765",
						ZipPlus = "1231"
					};
				var commonBankruptcyTrustee = new CommonBankruptcyTrustee
					{
						Address = _commonAddress,
						Name = "UST U.S. Trustee",
						Phone = new Phone
							{
								Number = _commonPhoneNumber
							}
					};
				Repository.Save(commonBankruptcyTrustee);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
				_usTrustee = _case.USTrustee;
			}

			[Test][Retry(2)]
			public void Should_create_the_trustee()
			{
				_usTrustee.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_address_from_the_Common_data()
			{
				_usTrustee.Address.ShouldBeEqualTo(_commonAddress);
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_name()
			{
				_usTrustee.Name.ShouldBeEqualTo("UST U.S. Trustee");
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_phone_from_the_Common_data()
			{
                Debug.Assert(_usTrustee.Phone != null);
				_usTrustee.Phone.Number.ShouldBeEqualTo("5129425502");
			}
		}

		[TestFixture]
		public class Given_a_simple_US_trustee : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Participant _usTrustee;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataUSTrustee>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
				_usTrustee = _case.USTrustee;
			}

			[Test][Retry(2)]
			public void Should_create_the_trustee()
			{
				_usTrustee.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_address()
			{
				_usTrustee.Address.ShouldBeEqualTo(new Address
					{
						Street = "1100 Commerce Street Room 976",
						City = "Dallas",
						State = State.GetFor("TX"),
						ZipCode = "75242",
						ZipPlus = "1496"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_name()
			{
				_usTrustee.Name.ShouldBeEqualTo("UST U.S. Trustee");
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_phone()
			{
				_usTrustee.Phone.ShouldBeEqualTo(new Phone
					{
						Number = "214-767-8967"
					});
			}

			[Test][Retry(2)]
			public void Should_set_the_service_type_to_electronic()
			{
				_usTrustee.ServiceType = BankruptcyServiceType.ElectronicNotification;
			}
		}
	}
}