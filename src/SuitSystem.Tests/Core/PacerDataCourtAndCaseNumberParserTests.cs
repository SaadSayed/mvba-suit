using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Pacer;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerDataCourtAndCaseNumberParserTests
	{
		[TestFixture]
		public class Given_a_Case_that_already_has_a_Case_Number : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_replace_the_existing_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Nevada,
					                      District = "NEVADA",
					                      Division = "LAS VEGAS"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
Nevada District of Nevada (Las Vegas)
Bankruptcy Petition #: 11-12312";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				const string existingCaseNumber = "12-34567";
				var @case = new BankruptcyCase
				            {
					            CaseNumber = existingCaseNumber
				            };
				parser.Populate(@case, group, false);
				@case.CaseNumber.ShouldNotBeNull();
				@case.CaseNumber.ShouldBeEqualTo(existingCaseNumber);
			}
		}

		[TestFixture]
		public class Given_a_Case_that_already_has_a_Court : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_replace_the_existing_court()
			{
				var existingBankruptcyCourt = new BankruptcyCourt
				                              {
					                              State = State.Texas,
					                              District = "CHINA"
				                              };
				Repository.SaveOrUpdate(existingBankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
Nevada District of Nevada (Las Vegas)
Bankruptcy Petition #: 11-12312";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase
				            {
					            Court = existingBankruptcyCourt
				            };
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(existingBankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_Court_without_the_first_PACER_line : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_replace_the_existing_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Texas,
					                      District = "Eastern",
					                      Division = "Sherman"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"Eastern District of Texas (Sherman)
Bankruptcy Petition #: 20-41171";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldBeEqualTo(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_Court_with_the_word_Division_in_the_parentheses_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_replace_the_existing_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Indiana,
					                      District = "Northern",
					                      Division = "South Bend"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
Northern District of Indiana (South Bend Division)
Bankruptcy Petition #: 09-30111-hcd";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldBeEqualTo(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_Court_with_the_word_Divisional_in_the_parentheses_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_replace_the_existing_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Mississippi,
					                      District = "Southern",
					                      Division = "Jackson"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
Southern District of Mississippi (Jackson Divisional Office)
Bankruptcy Petition #: 13-03267-ee";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldBeEqualTo(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_city_names : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_court()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Washington,
					                      District = "Eastern",
					                      Division = "Spokane",
					                      City = "Spokane"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"UNITED STATES BANKRUPTCY COURT
EASTERN DISTRICT OF WASHINGTON (Spokane/Yakima)
Bankruptcy Petition #: 04-08409-JAR7";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_city_name : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_court()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Idaho,
					                      District = "",
					                      Division = "Coeur d'Alene",
					                      City = "Coeur d'Alene"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of Idaho [LIVE] (Coeur dAlene)
Bankruptcy Petition #: 07-20204-TLM";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_district_name : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Nevada,
					                      District = "Nevada",
					                      Division = "Las Vegas"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
Nevada District of Nevada (Las Vegas)
Bankruptcy Petition #: 11-12312";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("11-12312");
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_district_name_and_extra_text : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_court()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.NewHampshire,
					                      District = "",
					                      Division = "",
					                      City = "Manchester"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of New Hampshire Live Database (Manchester)
Bankruptcy Petition #: 02-10394-JMD";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_division_name : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Texas,
					                      District = "Northern",
					                      Division = "Fort Worth"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.GregoryHunt);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("11-43742");
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_state_name : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.NewYork,
					                      District = "Southern",
					                      Division = "Manhattan"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.AmericanAirlines);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);

				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("11-15463");
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_state_name_that_includes_the_word__District : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_determine_the_court()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.DistrictOfColumbia,
					                      District = "",
					                      City = "Washington, D.C."
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
United States Bankruptcy Court for the District of Columbia (Washington, D.C.)
Bankruptcy Petition #: 05-00300";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);

				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_a_multiple_word_state_name_without_the_word__District : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_find_the_court()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.NewMexico,
					                      District = "",
					                      Division = "",
					                      City = "Albuquerque"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. BANKRUPTCY COURT
New Mexico (Albuquerque)
Bankruptcy Petition #: 09-11931-s11";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_no_district_name : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Idaho,
					                      Division = "Pocatello"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.LostRivers);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);

				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("10-40344");
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_the_prefix_word__Old__in_the_division_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.PuertoRico,
					                      Division = "San Juan"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of Puerto Rico (Old San Juan)
Bankruptcy Petition #: 10-04124-ESL11";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("10-04124");
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_division__New_York__in_the_division_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_division_to__Manhattan()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.NewYork,
					                      Division = "Manhattan"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of New York (New York)
Bankruptcy Petition #: 10-04124-ESL11";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}
		[TestFixture]
		public class Given_a_group_for_a_court_with_division__New_York_City__in_the_division_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_division_to__Manhattan()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.NewYork,
					                      Division = "Manhattan"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of New York (New York City)
Bankruptcy Petition #: 10-04124-ESL11";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}
		[TestFixture]
		public class Given_a_group_for_a_court_with_the_prefix_word__Ft_DOT_SPACE__in_the_division_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_division_to__Fort__plus_remainder_of_division_string()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.PuertoRico,
					                      Division = "Fort Juan"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of Puerto Rico (Ft. Juan)
Bankruptcy Petition #: 10-04124-ESL11";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
			}
		}

		[TestFixture]
		public class Given_a_group_for_a_court_with_the_suffix_word_Office_in_the_division_section : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Nebraska,
					                      Division = "Lincoln"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. Bankruptcy Court
District of Nebraska (Lincoln Office)
Bankruptcy Petition #: 11-12312";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("11-12312");
			}
		}

		[TestFixture]
		public class Given_a_group_where_all_but_the_division_are_capitalized : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Nebraska,
					                      Division = "Lincoln"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"U.S. BANKRUPTCY COURT
DISTRICT OF NEBRASKA (Lincoln)
BANKRUPTCY PETITION #: 11-12312";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);
				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("11-12312");
			}
		}

		[TestFixture]
		public class Given_a_group_where_the_case_number_has_a_colon : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Arkansas,
					                      District = "Western",
					                      Division = "Texarkana"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.Mauldin);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);

				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("12-70721");
			}
		}

		[TestFixture]
		public class Given_a_group_where_the_court_name_is_all_caps : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Tennessee,
					                      District = "MIDDLE",
					                      Division = "Nashville"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				var lines = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.Harrison);
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);

				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("12-01147");
			}
		}
		[TestFixture]
		public class Given_a_group_where_the_court_name_is_not_in_the_first_line : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_set_the_court_and_case_number()
			{
				var bankruptcyCourt = new BankruptcyCourt
				                      {
					                      State = State.Texas,
					                      District = "Eastern",
					                      Division = "Sherman"
				                      };
				Repository.SaveOrUpdate(bankruptcyCourt);

				const string lines = @"Last Updated: 11/11/2018 10:02 am
United States Bankruptcy Court
Eastern District of Texas (Sherman)
Bankruptcy Petition #: 18-42355";
				var grouped = TryPopulateBankruptcyCaseFromPacerText.CreateGroups(lines);

				var parser = IoCUtility.GetInstance<MapPacerDataCourtAndCaseNumber>();
				var group = grouped.First(parser.IsMatch);

				var @case = new BankruptcyCase();
				parser.Populate(@case, group, false);
				@case.Court.ShouldNotBeNull();
				@case.Court.ShouldBeSameInstanceAs(bankruptcyCourt);
				@case.CaseNumber.ShouldBeEqualTo("18-42355");
			}
		}
	}
}