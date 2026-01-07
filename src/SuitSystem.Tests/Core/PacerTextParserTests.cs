using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.PacerData;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class PacerTextParserTests
	{
		[TestFixture]
		public class Given_the_pacer_data_from_Adkins : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Adkins;
			private BankruptcyCase _bankruptcyCase;
			private Notification _result;

			protected override void Before_First_Test()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Northern",
						Division = "Abilene"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				_bankruptcyCase = new BankruptcyCase();
				_result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, _bankruptcyCase);
			}

			[Test][Retry(2)]
			public void Should_fully_populate_attorney_references_to_attorney_info_for_terminated_participants()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Attorneys.Count.ShouldBeEqualTo(4, "incorrect number of attorneys for the Trustee");
				var attorney1 = trustee.Attorneys.First(x => x.Name == "Rochelle McCullough, LLP");
                // ReSharper disable once PossibleNullReferenceException
                attorney1.Address.Street.ShouldBeEqualTo("325 N. St. Paul St., Ste. 4500");
			}

			[Test][Retry(2)]
			public void Should_have_parsed_without_error()
			{
				_result.IsValid.ShouldBeTrue(_result.ToString);
			}

			[Test][Retry(2)]
			public void Should_identify_the_Trustee()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Name.ShouldBeEqualTo("Harvey Leon Morton");
			}

			[Test][Retry(2)]
			public void Should_identify_the_attorneys_for_the_Trustee()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Attorneys.Count.ShouldBeEqualTo(4, "incorrect number of attorneys for the Trustee");
			}

			[Test][Retry(2)]
			public void Should_match_the_json_result()
			{
				PacerDataReader.VerifyContent(_bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_AmericanAirlines : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.AmericanAirlines;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.NewYork,
						District = "Southern",
						Division = "Manhattan"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_Arctic : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Arctic;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Delaware,
						Division = "Wilmington"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_BonnieWhite : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.BonnieWhite;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Northern",
						Division = "Amarillo"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_ChannavyYang : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.ChannavyYang;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Northern",
						Division = "Abilene"
					});

				Repository.SaveOrUpdate(new BankruptcyPacerNameCorrection
					{
						PacerName = "Walter 12,13 OCheskey",
						CorrectedName = "Walter OCheskey"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_DavidTaylor : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.DavidTaylor;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Northern",
						Division = "Dallas"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_DavidsonProSe : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.DavidsonProSe;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Eastern",
						Division = "Tyler"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_DeelDelaware : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.DeelDelaware;
			private BankruptcyCase _bankruptcyCase;
			private Notification _result;

			protected override void Before_First_Test()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Delaware,
						Division = "Wilmington"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				_bankruptcyCase = new BankruptcyCase();
				_result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, _bankruptcyCase);
			}

			[Test][Retry(2)]
			public void Should_have_parsed_without_error()
			{
				_result.IsValid.ShouldBeTrue(_result.ToString);
			}

			[Test][Retry(2)]
			public void Should_identify_2_Creditor_Committee_participants()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Creditor Committee").ToList();
				participants.Count.ShouldBeEqualTo(2, "incorrect number of other parties");
				participants.First().Name.ShouldBeEqualTo("Official Committee of Unsecured Creditors of Magic Brands, LLC, et al");
			}

			[Test][Retry(2)]
			public void Should_identify_the_Claims_Agent_as_a_participant()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.ParticipantType == BankruptcyParticipantType.ClaimsAgent).ToList();
				participants.Count.ShouldBeEqualTo(1, "incorrect number of other parties");
				participants.First().Name.ShouldBeEqualTo("Kurtzman Carson Consultants LLC");
			}

			[Test][Retry(2)]
			public void Should_identify_the_Liquidating_Trust_as_a_participant()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Liquidating Trust").ToList();
				participants.Count.ShouldBeEqualTo(1, "incorrect number of other parties");
				participants.First().Name.ShouldBeEqualTo("Deel Liquidating Trust");
			}

			[Test][Retry(2)]
			public void Should_identify_the_Liquidating_Trustee_as_a_participant()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Liquidating Trustee").ToList();
				participants.Count.ShouldBeEqualTo(1, "incorrect number of other parties");
				participants.First().Name.ShouldBeEqualTo("Liquidating Trustee");
			}

			[Test][Retry(2)]
			public void Should_identify_the_attorneys_for_the_Trustee()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Attorneys.Count.ShouldBeEqualTo(2, "incorrect number of attorneys for the Trustee");
			}

			[Test][Retry(2)]
			public void Should_match_the_json_result()
			{
				PacerDataReader.VerifyContent(_bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_GregoryHunt : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.GregoryHunt;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Northern",
						Division = "Fort Worth"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_Harrison : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Harrison;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Tennessee,
						District = "MIDDLE",
						Division = "Nashville"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_JoeBaker : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.JoeBaker;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Northern",
						Division = "Wichita Falls"
					});

				Repository.SaveOrUpdate(new BankruptcyPacerNameCorrection
					{
						PacerName = "Walter OCheskey1",
						CorrectedName = "Walter OCheskey"
					});
				Repository.SaveOrUpdate(new BankruptcyPacerNameCorrection
					{
						PacerName = "Walter 12,13 OCheskey",
						CorrectedName = "Walter OCheskey"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_Keeley : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Keeley;
			private BankruptcyCase _bankruptcyCase;
			private Notification _result;

			protected override void Before_First_Test()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.NorthDakota,
						District = null,
						Division = "Fargo"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				_bankruptcyCase = new BankruptcyCase();
				_result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, _bankruptcyCase);
			}

			[Test][Retry(2)]
			public void Should_have_parsed_without_error()
			{
				_result.IsValid.ShouldBeTrue(_result.ToString);
			}

			[Test][Retry(2)]
			public void Should_identify_the_Petitioning_Creditor_as_a_participant()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Petitioning Creditor").ToList();
				participants.Count.ShouldBeEqualTo(2, "incorrect number of other parties");
				participants.First().Name.ShouldBeEqualTo("John Keeley");
			}

			[Test][Retry(2)]
			public void Should_identify_the_Trustee()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Name.ShouldBeEqualTo("Kip M. Kaler");
			}

			[Test][Retry(2)]
			public void Should_identify_the_attorneys_for_the_Trustee()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Attorneys.Count.ShouldBeEqualTo(3, "incorrect number of attorneys for the Trustee");
			}

			[Test][Retry(2)]
			public void Should_identify_the_attorneys_for_the_first_Petitioning_Creditor()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Petitioning Creditor").ToList();
				var participant = participants.First(x => x.Name == "John Keeley");
				participant.Attorneys.Count.ShouldBeEqualTo(2, "incorrect number of attorneys for John Keeley");
				participant.Attorneys.Count(x => x.Name == "Kathleen Harrell-Latham").ShouldBeEqualTo(0, "unexpectedly included a terminated attorney");
			}

			[Test][Retry(2)]
			public void Should_identify_the_participant_types_of_all_attorneys_for_the_first_Petitioning_Creditor_as_certain()
			{
				var participants = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Petitioning Creditor").ToList();
				var participant = participants.First(x => x.Name == "John Keeley");
				foreach (var attorney in participant.Attorneys)
				{
					attorney.ParticipantTypeIsUncertain.ShouldBeFalse(attorney.Name + " unexpectedly has uncertain status");
				}
			}

			[Test][Retry(2)]
			public void Should_match_the_json_result()
			{
				PacerDataReader.VerifyContent(_bankruptcyCase, _fileNameWithoutPath);
			}

			[Test][Retry(2)]
			public void Should_not_identify_the_participant_type_of_one_of_the_attorneys_for_the_Trustee_as_uncertain()
			{
				var trustee = _bankruptcyCase.Trustee;
                // ReSharper disable once PossibleNullReferenceException
                trustee.Attorneys.Count.ShouldBeEqualTo(3, "incorrect number of attorneys for the Trustee");
				var result = trustee.Attorneys.First(x => x.Name == "Jason R Searcy");
				result.ParticipantTypeIsUncertain.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_parse_the_debtor()
			{
				_bankruptcyCase.Debtors.Count().ShouldBeEqualTo(1, "incorrect number of debtors");
				var debtor = _bankruptcyCase.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Keeley and Grabanski Land Partnership");
			}

			[Test][Retry(2)]
			public void Should_parse_the_debtor_attorney()
			{
				_bankruptcyCase.Debtors.Count().ShouldBeEqualTo(1, "incorrect number of debtors");
				var debtor = _bankruptcyCase.Debtors.First();
				debtor.Attorneys.Count.ShouldBeEqualTo(1, "incorrect number of debtor attorneys");
				debtor.Attorneys.First().Name.ShouldBeEqualTo("DeWayne Johnston");
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_LillieBoudreaux : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.LillieBoudreaux;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Eastern",
						Division = "Beaumont"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_LostRivers : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.LostRivers;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Idaho,
						Division = "Pocatello"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_Mauldin : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Mauldin;
			private BankruptcyCase _bankruptcyCase;
			private Notification _result;

			protected override void Before_First_Test()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Arkansas,
						District = "Western",
						Division = "Texarkana"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				_bankruptcyCase = new BankruptcyCase();
				_result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, _bankruptcyCase);
			}

			[Test][Retry(2)]
			public void Should_have_parsed_without_error()
			{
				_result.IsValid.ShouldBeTrue(_result.ToString);
			}

			[Test][Retry(2)]
			public void Should_match_the_json_result()
			{
				PacerDataReader.VerifyContent(_bankruptcyCase, _fileNameWithoutPath);
			}

			[Test][Retry(2)]
			public void Should_parse_the_debtor_attorney()
			{
				_bankruptcyCase.Debtors.Count().ShouldBeEqualTo(2, "incorrect number of debtors");
				var debtor = _bankruptcyCase.Debtors.First(x => x.Name == "Micah J Mauldin");
				debtor.Attorneys.Count.ShouldBeEqualTo(1, "incorrect number of debtor attorneys");
				debtor.Attorneys.First().Name.ShouldBeEqualTo("David V. Ruff, II");
			}

			[Test][Retry(2)]
			public void Should_parse_the_debtors()
			{
				_bankruptcyCase.Debtors.Count().ShouldBeEqualTo(2, "incorrect number of debtors");
				var debtor = _bankruptcyCase.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Micah J Mauldin");
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_Old_Canal : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.OldCanal;
			private BankruptcyCase _bankruptcyCase;
			private Notification _result;

			protected override void Before_First_Test()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.California,
						District = "Central",
						Division = "Santa Ana"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				_bankruptcyCase = new BankruptcyCase();
				_result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, _bankruptcyCase);
			}

			[Test][Retry(2)]
			public void Should_combine_duplicate_attorneys()
			{
				var creditors = _bankruptcyCase.OtherParties.Where(x => x.CustomParticipantType == "Petitioning Creditor").ToList();

				var hybrid = creditors.First(x => x.Name == "Hybrid Capital Management Group");
				// ReSharper disable once IdentifierTypo
				var hybridRawlins = hybrid.Attorneys.First(x => x.Name == "Justin E Rawlins");

				// ReSharper disable once IdentifierTypo
				var winstonStrawn = creditors.First(x => x.Address?.Street?.Contains("Winston & Strawn") ?? false);
				// ReSharper disable IdentifierTypo
				var winstonStrawnRawlins = winstonStrawn.Attorneys.First(x => x.Name == "Justin E Rawlins");
				// ReSharper restore IdentifierTypo

				hybridRawlins.ShouldBeSameInstanceAs(winstonStrawnRawlins);
			}

			[Test][Retry(2)]
			public void Should_have_parsed_without_error()
			{
				_result.IsValid.ShouldBeTrue(_result.ToString);
			}

			[Test][Retry(2)]
			public void Should_match_the_json_result()
			{
				PacerDataReader.VerifyContent(_bankruptcyCase, _fileNameWithoutPath);
			}

			[Test][Retry(2)]
			public void Should_parse_the_debtors()
			{
				_bankruptcyCase.Debtors.Count().ShouldBeEqualTo(1, "incorrect number of debtors");
				var debtor = _bankruptcyCase.Debtors.First();
				debtor.Name.ShouldBeEqualTo("Old Canal Financial Corporation");
			}

			[Test][Retry(2)]
			public void Should_parse_the_trustee()
			{
                // ReSharper disable once PossibleNullReferenceException
                _bankruptcyCase.Trustee.Name.ShouldBeEqualTo("Weneta M Kosmala (TR)");
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_RobertHornbuckle : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.RobertHornbuckle;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Eastern",
						Division = "Tyler"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_StarlaSmith : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.StarlaSmith;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Texas,
						District = "Eastern",
						Division = "Tyler"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		// ReSharper disable once IdentifierTypo
		public class Given_the_pacer_data_from_Thaxton : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Thaxton;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Delaware,
						Division = "Delaware"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}

		[TestFixture]
		public class Given_the_pacer_data_from_Joplin : IntegrationTestBase
		{
			private readonly string _fileNameWithoutPath = PacerDataFileNames.Joplin;

			[Test][Retry(2)]
			public void Should_correctly_parse_all_supported_elements_in_the_file()
			{
				Repository.SaveOrUpdate(new BankruptcyCourt
					{
						State = State.Missouri,
						District = "Western",
						Division = "Joplin"
					});

				var text = PacerDataReader.ReadPacerDataFile(_fileNameWithoutPath);
				var bankruptcyCase = new BankruptcyCase();
				var result = IoCUtility.GetInstance<TryPopulateBankruptcyCaseFromPacerText>().Populate(text, bankruptcyCase);
				result.IsValid.ShouldBeTrue(result.ToString);
				PacerDataReader.VerifyContent(bankruptcyCase, _fileNameWithoutPath);
			}
		}
	}
}