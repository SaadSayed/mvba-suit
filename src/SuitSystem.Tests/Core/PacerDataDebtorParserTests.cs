using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataDebtorParserTests
	{
		[TestFixture]
		public class Given_a_corporate_debtor_with_akas_and_fkas_separated_from_their_markers : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_CorporateTaxId()
			{
				var debtor = _case.Debtors.First();
				debtor.CorporateTaxId.ShouldBeEqualTo("38-0572515");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "300 Renaissance Center",
					                               City = "Detroit",
					                               State = State.GetFor("MI"),
					                               ZipCode = "48265",
					                               ZipPlus = "3000"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Motors Liquidation Company");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(8);
				var alternateName = debtor.OtherNames.OrderBy(x => x.Name).First();

				alternateName.Name.ShouldBeEqualTo("Automotive Market Research");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string pacer = @"Debtor
Motors Liquidation Company 
300 Renaissance Center 
Detroit, MI 48265-3000 
Tax ID / EIN: 38-0572515
aka
GMC Truck Division
aka
Automotive Market Research
aka
NAO Fleet Operations
aka
National Car Rental
aka
GM Corporation
aka
National Car Sales
aka
GM Corporation-GM Auction Department
fka
General Motors Corporation";
				var groups = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(pacer).ToList();

				_case = new BankruptcyCase();
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				parser.Populate(_case, groups.First(), false);
			}
		}

		[TestFixture]
		public class Given_a_corporate_debtor_with_an_aka : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_CorporateTaxId()
			{
				var debtor = _case.Debtors.First();
				debtor.CorporateTaxId.ShouldBeEqualTo("75-1825172");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "4333 Amon Carter Boulevard MD5675",
					                               City = "Fort Worth",
					                               State = State.GetFor("TX"),
					                               ZipCode = "76155"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("AMR Corporation, et al");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(1);
				var alternateName = debtor.OtherNames.First();

				alternateName.Name.ShouldBeEqualTo("AMR");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_a_corporate_debtor_with_an_fka : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_CorporateTaxId()
			{
				var debtor = _case.Debtors.First();
				debtor.CorporateTaxId.ShouldBeEqualTo("04-3438989");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "5700 Mopac Expressway South Suite C300",
					                               City = "Austin",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78749"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Deel, LLC, et al.,");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Magic Brands LLC., et al.,");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.FKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Magic Restaurants, LLC");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.FKA);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DeelDelaware);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_a_corporate_debtor_with_mixed_case_state_code : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_CorporateTaxId()
			{
				var debtor = _case.Debtors.First();
				debtor.CorporateTaxId.ShouldBeEqualTo("03-0470470");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "Attn Gregory A Fernandez 22647 Old Canal Rd",
					                               City = "Yorba Linda",
					                               State = State.California,
					                               ZipCode = "92887"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Old Canal Financial Corporation");
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Old Canal Financial Corporation 
Attn Gregory A Fernandez 
22647 Old Canal Rd 
Yorba Linda, Ca 92887 
LOS ANGELES-CA 
Tax ID / EIN: 03-0470470";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.Last(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_a_joint_debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-2912");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "2523 Spring Meadow Drive",
					                               City = "Sachse",
					                               State = State.GetFor("TX"),
					                               ZipCode = "75048"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("David M Taylor");
			}

			[Test][Retry(2)]
			public void Should_set_the_participant_type_to__Debtor()
			{
				var debtor = _case.Debtors.First();
				debtor.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Key);
				debtor.ParticipantType.Description.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Description);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.Last(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-3965");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "2523 Spring Meadow Drive",
					                               City = "Sachse",
					                               State = State.GetFor("TX"),
					                               ZipCode = "75048"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Catharine J Taylor");
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.DavidTaylor);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Co_DASH_Debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Co-Debtor 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Debtor 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Debtor_DASH_in_DASH_Possession : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Debtors-in-Possession 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Debtors_in_Possession : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Debtors in Possession 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Estate_of_the_Post_DASH_Confirmation_Debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Estate of the Post-Confirmation Debtor 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Joint_Debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Joint Debtor 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_Reorganized_Debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, Reorganized Debtor 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_whose_name_ends_with_COMMA_debtor : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9745");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "110 Midnight Sun Drive",
					                               City = "Spicewood",
					                               State = State.GetFor("TX"),
					                               ZipCode = "78669"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Cynthia Lou Nowlin");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Cyndy Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Cynthia Nowlin");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Cynthia Lou Nowlin, debtor 
110 Midnight Sun Drive 
Spicewood, TX 78669 
BURNET-TX 
903-522-0187 
SSN / ITIN: xxx-xx-9745
aka Cynthia Nowlin
aka Cyndy Nowlin
";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_with_SSN_and_TaxID : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_CorporateTaxId()
			{
				var debtor = _case.Debtors.First();
				debtor.CorporateTaxId.ShouldBeEqualTo("75-2383933");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-2022");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "201 East Round Grove Road #337",
					                               City = "Lewisville",
					                               State = State.GetFor("TX"),
					                               ZipCode = "75067"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Kevin Rhett Davis");
			}

			[Test][Retry(2)]
			public void Should_put_fdba_in_the_case_other_names()
			{
				_case.OtherBusinessNames.Count.ShouldBeEqualTo(1);
				var alternateName = _case.OtherBusinessNames.First();
				alternateName.Name.ShouldBeEqualTo("Kevin R. Davis, DDS");
				alternateName.NameType.ShouldBeEqualTo(AlternateBusinessNameType.FDBA);
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor
Kevin Rhett Davis
201 East Round Grove Road #337
Lewisville, TX 75067
SSN: xxx-xx-2022
Tax id: 75-2383933
fdba Kevin R. Davis, DDS";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.Last(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}
		[TestFixture]
		public class Given_an_individual_debtor_marked_with__debtor_1 : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-4245");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
												   Street = "204 S Oliver",
												   City = "Joplin",
												   State = State.GetFor("MO"),
												   ZipCode = "64801"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Teressa Ann Brockway");
			}

			protected override void Before_First_Test()
			{
				const string lines = @"Debtor 1
Teressa Ann Brockway 
204 S Oliver 
Joplin, MO 64801 
JASPER-MO 
SSN / ITIN: xxx-xx-4245";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.Last(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_with_a_dba : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-6489");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "PO Box 4593",
					                               City = "Palestine",
					                               State = State.GetFor("TX"),
					                               ZipCode = "75802"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Robert Lee Hornbuckle");
			}

			[Test][Retry(2)]
			public void Should_put_dba_in_the_case_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(0);

				_case.OtherBusinessNames.Count.ShouldBeEqualTo(1);

				var alternateName = _case.OtherBusinessNames.First();
				alternateName.Name.ShouldBeEqualTo("Jack of All Trades Lawn Care");
				alternateName.NameType.ShouldBeEqualTo(AlternateBusinessNameType.DBA);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.RobertHornbuckle);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_with_aka_and_dba : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-2129");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "PO Box 4593",
					                               City = "Palestine",
					                               State = State.GetFor("TX"),
					                               ZipCode = "75802"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Linda Kay Hornbuckle");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Linda Bolten Hornbuckle");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Linda Kay Bolton");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			[Test][Retry(2)]
			public void Should_put_dba_in_the_case_other_names()
			{
				_case.OtherBusinessNames.Count.ShouldBeEqualTo(1);
				var alternateName = _case.OtherBusinessNames.First();
				alternateName.Name.ShouldBeEqualTo("Good Samaritan World Prayer");
				alternateName.NameType.ShouldBeEqualTo(AlternateBusinessNameType.DBA);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.RobertHornbuckle);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.Last(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_with_an_fdba : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-7737");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "13117 Padre Ave.",
					                               City = "Fort Worth",
					                               State = State.GetFor("TX"),
					                               ZipCode = "76244"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Gregory Allen Hunt");
			}

			[Test][Retry(2)]
			public void Should_put_fdba_in_the_case_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(0);

				_case.OtherBusinessNames.Count.ShouldBeEqualTo(1);

				var alternateName = _case.OtherBusinessNames.First();
				alternateName.Name.ShouldBeEqualTo("Hi-Line Construction Services");
				alternateName.NameType.ShouldBeEqualTo(AlternateBusinessNameType.FDBA);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.GregoryHunt);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}

		[TestFixture]
		public class Given_an_individual_debtor_with_multiple_akas : IntegrationTestBase
		{
			private BankruptcyCase _case;

			[Test][Retry(2)]
			public void Should_parse_1_debtor()
			{
				_case.Debtors.Count().ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_SSN()
			{
				var debtor = _case.Debtors.First();
				debtor.SSN.ShouldBeEqualTo("xxx-xx-9142");
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_address()
			{
				var debtor = _case.Debtors.First();
				debtor.Address.ShouldBeEqualTo(new Address
				                               {
					                               Street = "5890 Amos Lane",
					                               City = "Beaumont",
					                               State = State.GetFor("TX"),
					                               ZipCode = "77713"
				                               });
			}

			[Test][Retry(2)]
			public void Should_populate_the_debtor_name()
			{
				var debtor = _case.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Lillie W. Boudreaux");
			}

			[Test][Retry(2)]
			public void Should_populate_the_other_names()
			{
				var debtor = _case.Debtors.First();
				debtor.OtherNames.Count.ShouldBeEqualTo(2);
				var orderedOtherNames = debtor.OtherNames.OrderBy(x => x.Name).ToList();
				var alternateName = orderedOtherNames.First();
				alternateName.Name.ShouldBeEqualTo("Lillie Mae Boudreaux");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);

				alternateName = orderedOtherNames.Last();
				alternateName.Name.ShouldBeEqualTo("Lillie Williams Boudreaux");
				alternateName.NameType.ShouldBeEqualTo(AlternateNameType.AKA);
			}

			protected override void Before_First_Test()
			{
				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.LillieBoudreaux);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataDebtor>();
				var group = grouped.First(parser.IsMatch);

				_case = new BankruptcyCase();
				parser.Populate(_case, group, false);
			}
		}
	}
}