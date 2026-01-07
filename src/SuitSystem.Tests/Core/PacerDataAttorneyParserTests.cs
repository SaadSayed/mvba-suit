using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataAttorneyParserTests
	{
		[TestFixture]
		public class Given_a_simple_attorney : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAttorney>();
				var group = grouped.First(group1 => parser.IsMatch(group1));

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}

			[Test][Retry(2)]
			public void Should_find_1_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_address()
			{
				var attorney = _case.Attorneys.First();
				attorney.Address.ShouldBeEqualTo(new Address
					{
						Street = "12770 Coit Road, Suite 1100",
						City = "Dallas",
						State = State.GetFor("TX"),
						ZipCode = "75251"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_email()
			{
				var attorney = _case.Attorneys.First();
				attorney.Email.ShouldBeEqualTo("njohnson@spectorjohnson.com");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_fax()
			{
				var attorney = _case.Attorneys.First();
				attorney.Fax.ShouldBeEqualTo(new Phone
					{
						Number = "214-237-3380"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_firm_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.FirmName.ShouldBeEqualTo("Spector & Johnson, PLLC");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.Name.ShouldBeEqualTo("Nathan Matthew Johnson");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_phone()
			{
				var attorney = _case.Attorneys.First();
				attorney.Phone.ShouldBeEqualTo(new Phone
					{
						Number = "972-239-4260"
					});
			}
		}

		[TestFixture]
		public class Given_an_attorney_marked_see_above : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var parser = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>();
				_case = new BankruptcyCase();
				parser.Populate(lines, _case);
			}

			[Test][Retry(2)]
			public void Should_reuse_the_previous_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class Given_an_attorney_who_is_a_Common_Bankruptcy_Attorney : IntegrationTestBase
		{
			private BankruptcyCase _case;
			private Address _commonAddress;
			private string _commonEmailAddress;
			private string _commonFaxNumber;
			private string _commonFirmName;
			private string _commonPhoneNumber;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAttorney>();
				var group = grouped.First(group1 => parser.IsMatch(group1));

				_commonFaxNumber = "515-555-1212";
				_commonPhoneNumber = "512-942-5502";
				_commonEmailAddress = "a@b.com";
				_commonFirmName = "Bob's";
				_commonAddress = new Address
					{
						Street = "123 Main St.",
						City = "Dallas",
						State = State.Texas,
						ZipCode = "78765",
						ZipPlus = "1231"
					};
				var commonBankruptcyAttorney = new CommonBankruptcyAttorney
					{
						Address = _commonAddress,
						FirmName = _commonFirmName,
						Name = "Nathan Matthew Johnson",
						Phone = new Phone
							{
								Number = _commonPhoneNumber
							},
						Fax = new Phone
							{
								Number = _commonFaxNumber
							},
						Email = _commonEmailAddress
					};
				Repository.Save(commonBankruptcyAttorney);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}

			[Test][Retry(2)]
			public void Should_find_1_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_address()
			{
				var attorney = _case.Attorneys.First();
				attorney.Address.ShouldBeEqualTo(_commonAddress);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_email()
			{
				var attorney = _case.Attorneys.First();
				attorney.Email.ShouldBeEqualTo(_commonEmailAddress);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_fax()
			{
				var attorney = _case.Attorneys.First();
                // ReSharper disable once PossibleNullReferenceException
                attorney.Fax.Number.ShouldBeEqualTo("5155551212");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_firm_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.FirmName.ShouldBeEqualTo(_commonFirmName);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.Name.ShouldBeEqualTo("Nathan Matthew Johnson");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_phone()
			{
				var attorney = _case.Attorneys.First();
                // ReSharper disable once PossibleNullReferenceException
                attorney.Phone.Number.ShouldBeEqualTo("5129425502");
			}
		}

		[TestFixture]
		public class Given_an_attorney_with__usa__in_the_address : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DeelDelaware);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAttorney>();
				var group = grouped.First(group1 => parser.IsMatch(group1));

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}

			[Test][Retry(2)]
			public void Should_find_1_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_address()
			{
				var attorney = _case.Attorneys.First();
				attorney.Address.ShouldBeEqualTo(new Address
					{
						Street = "One Rodney Square, P.O. Box 551",
						City = "Wilmington",
						State = State.GetFor("DE"),
						ZipCode = "19899"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_email()
			{
				var attorney = _case.Attorneys.First();
				attorney.Email.ShouldBeEqualTo("defranceschi@rlf.com");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_fax()
			{
				var attorney = _case.Attorneys.First();
				attorney.Fax.ShouldBeEqualTo(new Phone
					{
						Number = "302-651-7701"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_firm_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.FirmName.ShouldBeEqualTo("Richards, Layton & Finger");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.Name.ShouldBeEqualTo("Daniel J. DeFranceschi");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_phone()
			{
				var attorney = _case.Attorneys.First();
				attorney.Phone.ShouldBeEqualTo(new Phone
					{
						Number = "302-651-7700"
					});
			}
		}

		[TestFixture]
		public class Given_an_attorney_without_a_firm_name_and_2_address_lines : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.LostRivers);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAttorney>();
				var group = grouped.First(group1 => parser.IsMatch(group1));

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}

			[Test][Retry(2)]
			public void Should_find_1_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_not_populate_the_attorney_firm_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.FirmName.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_address()
			{
				var attorney = _case.Attorneys.First();
				attorney.Address.ShouldBeEqualTo(new Address
					{
						Street = "1513 Tyrell Lane, Suite 130",
						City = "Boise",
						State = State.GetFor("ID"),
						ZipCode = "83706"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_email()
			{
				var attorney = _case.Attorneys.First();
				attorney.Email.ShouldBeEqualTo("dbc@dbclarklaw.com");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_fax()
			{
				var attorney = _case.Attorneys.First();
				attorney.Fax.ShouldBeEqualTo(new Phone
					{
						Number = "208-475-2055"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.Name.ShouldBeEqualTo("D Blair Clark");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_phone()
			{
				var attorney = _case.Attorneys.First();
				attorney.Phone.ShouldBeEqualTo(new Phone
					{
						Number = "208-475-2050"
					});
			}
		}

		[TestFixture]
		public class Given_an_attorney_with_email_address_in_angle_brackets : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor 1
Teressa Ann Brockway 
204 S Oliver 
Joplin, MO 64801  
JASPER-MO 
SSN / ITIN: xxx-xx-4245

represented by

Norman E. Rouse 
Collins, Webster & Rouse 
5957 E. 20th Street 
Joplin, MO 64801 
417-782-2222 
Fax : 417-782-1003 
Email: twelch@cwrcave.com <mailto:twelch@cwrcave.com>
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAttorney>();
				var group = grouped.First(group1 => parser.IsMatch(group1));

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}

			[Test][Retry(2)]
			public void Should_find_1_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_firm_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.FirmName.ShouldBeEqualTo("Collins, Webster & Rouse");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_address()
			{
				var attorney = _case.Attorneys.First();
				attorney.Address.ShouldBeEqualTo(new Address
					{
						Street = "5957 E. 20th Street",
						City = "Joplin",
						State = State.Missouri,
						ZipCode = "64801"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_email()
			{
				var attorney = _case.Attorneys.First();
				attorney.Email.ShouldBeEqualTo("twelch@cwrcave.com");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.Name.ShouldBeEqualTo("Norman E. Rouse");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_phone()
			{
				var attorney = _case.Attorneys.First();
				attorney.Phone.ShouldBeEqualTo(new Phone
					{
						Number = "417-782-2222"
					});
			}
			[Test][Retry(2)]
			public void Should_populate_the_attorney_fax()
			{
				var attorney = _case.Attorneys.First();
				attorney.Fax.ShouldBeEqualTo(new Phone
					{
						Number = "417-782-1003"
					});
			}
		}
		[TestFixture]
		public class Given_an_attorney_without_a_firm_name_and_3_address_lines : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Brian Scott High 
4774 Jackson Road 
Krum, TX 72649 
DENTON-TX 
SSN / ITIN: xxx-xx-5706
dba North Star Carriage
dba North Star Ranch

William F. Kunofsky 
10300 N. Central Expressway 
Suite 252 
Dallas, TX 75231 
(214) 369-1040 
Email: ecffilings@debtfighters.com";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataAttorney>();
				var group = grouped.First(group1 => parser.IsMatch(group1));

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}

			[Test][Retry(2)]
			public void Should_find_1_attorney()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_not_populate_the_attorney_firm_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.FirmName.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_address()
			{
				var attorney = _case.Attorneys.First();
				attorney.Address.ShouldBeEqualTo(new Address
					{
						Street = "10300 N. Central Expressway Suite 252",
						City = "Dallas",
						State = State.Texas,
						ZipCode = "75231"
					});
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_email()
			{
				var attorney = _case.Attorneys.First();
				attorney.Email.ShouldBeEqualTo("ecffilings@debtfighters.com");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_name()
			{
				var attorney = _case.Attorneys.First();
				attorney.Name.ShouldBeEqualTo("William F. Kunofsky");
			}

			[Test][Retry(2)]
			public void Should_populate_the_attorney_phone()
			{
				var attorney = _case.Attorneys.First();
				attorney.Phone.ShouldBeEqualTo(new Phone
					{
						Number = "214-369-1040"
					});
			}
		}

		[TestFixture]
		public class Given_an_indeterminate_segment_followed_by_a_non_lead_attorney : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				const string lines = @"Creditor Committee
Official Committee of Unsecured Creditors    represented by    Charlene D. Davis 
Bayard, P.A. 
222 Delaware Avenue, Suite 900 
P.O. Box 25130 
Wilmington, DE 19899 
302 655-5000 
Fax : 302-658-6395 
Email: bankserve@bayardlaw.com

Christopher Page Simon 
Cross & Simon, LLC 
913 North Market Street, 11th Floor 
Wilmington, DE 19899 
302-777-4200 
Fax : 302-777-4224 
Email: csimon@crosslaw.com 
TERMINATED: 01/06/2005

Diane Anderson 
Moses & Singer 
TERMINATED: 05/30/2006

Eric Michael Sutty 
Bayard, P.A. 
222 Delaware Avenue 
Suite 900 
Wilmington, DE 19899 
302-655-5000 
Fax : 302-658-6395 
Email: bankserve@bayardlaw.com

GianClaudio Finizio 
Bayard, P.A. 
(302) 655-5000

J. William Porter 
Parker Poe Adams & Bernstein LLP 
401 S. Tryon Street 
Suite 3000 
Charlotte, NC 28202 
704-372-9000 
Fax : 704-334-4706 
Email: billporter@parkerpoe.com
";
				var parser = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>();
				_case = new BankruptcyCase();
				parser.Populate(lines, _case);
			}

			[Test][Retry(2)]
			public void Should_capture_the_firm_name_of_questionable_individual()
			{
				// due to a following phone number
				var attorney = _case.Attorneys.First(x => x.Name == "GianClaudio Finizio");
				attorney.FirmName.ShouldBeEqualTo("Bayard, P.A.");
			}

			[Test][Retry(2)]
			public void Should_find_4_attorneys()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(4);
			}

			[Test][Retry(2)]
			public void Should_not_mark_the_questionable_individual_as_questionable()
			{
				// due to the non-lead attorney that follows it
				var attorney = _case.Attorneys.First(x => x.Name == "GianClaudio Finizio");
				attorney.ParticipantTypeIsUncertain.ShouldBeFalse();
			}
		}

		[TestFixture]
		public class Given_an_indeterminate_segment_followed_by_nothing : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				const string lines = @"Creditor Committee
Official Committee of Unsecured Creditors    represented by    Charlene D. Davis 
Bayard, P.A. 
222 Delaware Avenue, Suite 900 
P.O. Box 25130 
Wilmington, DE 19899 
302 655-5000 
Fax : 302-658-6395 
Email: bankserve@bayardlaw.com

Christopher Page Simon 
Cross & Simon, LLC 
913 North Market Street, 11th Floor 
Wilmington, DE 19899 
302-777-4200 
Fax : 302-777-4224 
Email: csimon@crosslaw.com 
TERMINATED: 01/06/2005

Diane Anderson 
Moses & Singer 
TERMINATED: 05/30/2006

Eric Michael Sutty 
Bayard, P.A. 
222 Delaware Avenue 
Suite 900 
Wilmington, DE 19899 
302-655-5000 
Fax : 302-658-6395 
Email: bankserve@bayardlaw.com

J. William Porter 
Parker Poe Adams & Bernstein LLP 
401 S. Tryon Street 
Suite 3000 
Charlotte, NC 28202 
704-372-9000 
Fax : 704-334-4706 
Email: billporter@parkerpoe.com

Joseph M. Barry 
(See above for address) 
TERMINATED: 09/27/2005

Kathryn D. Sallie 
Bayard, P.A. 
222 Delaware Aveunue 
Suite 900, PO Box 25130 
Wilmington, DE 19899 
302-655-5000 
Fax : 302-658-6395 
Email: bankserve@bayardlaw.com

Mary E. Augustine 
Bifferato Gentilotti 
800 N. King St. 
Plaza Level 
Wilmington, DE 19801 
302-429-1900 
Fax : 302-429-8600 
Email: maugustine@bglawde.com

Michael L. Vild 
The Bayard Firm 
222 Delaware Avenue 
Suite 900 
Wilmington, DE 19899
usa 
302 655-5000 
Fax : 302-658-6395 
Email: bankserve@bayardfirm.com 
TERMINATED: 01/06/2005

William L. Esser, IV
";
				var parser = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>();
				_case = new BankruptcyCase();
				parser.Populate(lines, _case);
			}

			[Test][Retry(2)]
			public void Should_find_6_attorneys()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(6);
			}

			[Test][Retry(2)]
			public void Should_mark_the_indeterminate_segment_as_questionable()
			{
				// due to the non-lead attorney that follows it
				var attorney = _case.Attorneys.First(x => x.Name == "William L. Esser, IV");
				attorney.ParticipantTypeIsUncertain.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class Given_an_uncertain_attorney_followed_by_a_non_lead_attorney : IntegrationTestBase
		{
			private BankruptcyCase _case;

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
SSI Group Holding Corp. 
4004 Belt Line Road 
Suite 160 
Addison, TX 75001 
OUTSIDE HOME STATE 
Tax ID / EIN: 26-2750158

 represented by  Adam T. Berkowitz 
Proskauer Rose LLP 
1585 Broadway 
New York, NY 10036 
212-969-3469 
Fax : 212-969-2900 
Email: aberkowitz@proskauer.com

Mark E. Felger 
Cozen O'Connor 
1201 N. Market Street, Ste 1400 
Wilmington, DE 19801
usa 
302-295-2087 
Fax : 302-295-2013 
Email: mfelger@cozen.com

Scott K. Rutsky 
Proskaur Rose LLP 
1585 Brodway 
New York, NY 10036-8299 
212 696 3000

Simon E. Fraser 
Cozen O'Connor 
1201 North Market Street, Suite 1400 
Wilmington, DE 19801 
302-295-2000 
Fax : 302-295-2013 
Email: sfraser@cozen.com
";
				var parser = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>();
				_case = new BankruptcyCase();
				parser.Populate(lines, _case);
			}

			[Test][Retry(2)]
			public void Should_find_4_attorneys()
			{
				_case.Attorneys.Count.ShouldBeEqualTo(4);
			}

			[Test][Retry(2)]
			public void Should_not_mark_the_questionable_individual_as_questionable()
			{
				// due to the non-lead attorney that follows it
				var attorney = _case.Attorneys.First(x => x.Name == "Scott K. Rutsky");
				attorney.ParticipantTypeIsUncertain.ShouldBeFalse();
			}
		}
	}
}