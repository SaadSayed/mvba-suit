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
	public class PacerDataTrusteeParserTests
	{
		[TestFixture]
		public class Given_a_terminated_trustee : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Participant _trustee;

			[Test][Retry(2)]
			public void Should_ignore_the_terminated_trustee()
			{
				_trustee.Name.ShouldBeEqualTo("Kent David Ries");
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataTrustee>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
				_trustee = _case.Trustee;
			}
		}

		[TestFixture]
		public class Given_a_trustee_representing_self : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Participant _trustee;

			[Test][Retry(2)]
			public void Should_create_the_trustee()
			{
				_trustee.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_not_add_an_Other_participant()
			{
				var otherParties = _case.OtherParties.ToList();
				otherParties.Any().ShouldBeFalse();
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Trustee
Michael B. Joseph - Chapter 13 Trustee 
824 Market Street 
P.O. Box 1351 
Wilmington, DE 19899-1351 
302-656-0123	represented by 	Michael B. Joseph - Chapter 13 Trustee 
824 Market Street 
P.O. Box 1351 
Wilmington, DE 19899-1351 
302-656-0123 
Email: mjoseph@ch13de.com";

				var parser = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>();
				_case = new BankruptcyCase();
				parser.Populate(lines, _case);
				_trustee = _case.Trustee;
			}
		}

		[TestFixture]
		public class Given_a_trustee_who_is_a_Common_Bankruptcy_Trustee : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Address _commonAddress;
			private string _commonPhoneNumber;
			private Participant _trustee;

			[Test][Retry(2)]
			public void Should_create_the_trustee()
			{
				_trustee.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_not_populate_the_Id()
			{
				_trustee.Id.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_address_from_the_Common_data()
			{
				_trustee.Address.ShouldBeEqualTo(_commonAddress);
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_name()
			{
				_trustee.Name.ShouldBeEqualTo("Robert Yaquinto, Jr");
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_phone_from_the_Common_data()
			{
				_trustee.Phone.ShouldBeEqualTo(new Phone
				                               {
					                               Number = _commonPhoneNumber
				                               });
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataTrustee>();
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
					                              Name = "Robert Yaquinto, Jr",
					                              Phone = new Phone
					                                      {
						                                      Number = _commonPhoneNumber
					                                      }
				                              };
				Repository.Save(commonBankruptcyTrustee);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
				_trustee = _case.Trustee;
			}
		}

		[TestFixture]
		public class Given_a_trustee_with_address : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Participant _trustee;

			[Test][Retry(2)]
			public void Should_create_the_trustee()
			{
				_trustee.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_address()
			{
				_trustee.Address.ShouldBeEqualTo(new Address
				                                 {
					                                 Street = "509 N. Montclair",
					                                 City = "Dallas",
					                                 State = State.GetFor("TX"),
					                                 ZipCode = "75208"
				                                 });
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_name()
			{
				_trustee.Name.ShouldBeEqualTo("Robert Yaquinto, Jr");
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_phone()
			{
				_trustee.Phone.ShouldBeEqualTo(new Phone
				                               {
					                               Number = "214-942-5502"
				                               });
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataTrustee>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
				_trustee = _case.Trustee;
			}
		}

		[TestFixture]
		public class Given_a_trustee_without_address : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Participant _trustee;

			[Test][Retry(2)]
			public void Should_create_the_trustee()
			{
				_trustee.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_address()
			{
				_trustee.Address.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_name()
			{
				_trustee.Name.ShouldBeEqualTo("Chapter 7 Trustee");
			}

			[Test][Retry(2)]
			public void Should_populate_the_trustee_phone()
			{
				_trustee.Phone.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_set_the_service_type_to_electronic()
			{
				_trustee.ServiceType = BankruptcyServiceType.ElectronicNotification;
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DeelDelaware);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataTrustee>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
				_trustee = _case.Trustee;
			}
		}
	}
}