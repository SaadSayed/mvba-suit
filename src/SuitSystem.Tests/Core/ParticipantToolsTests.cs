using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas;

using Defendant = SuitSystem.Core.Domain.Defendant;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Tests.Core
{
	[UsedImplicitly]
	public class ParticipantToolsTests
	{
		[TestFixture]
		public class When_asked_to_GetMatchDetail
		{
			[Test][Retry(2)]
			public void Given_Independent_School_District_in_ours_and_I_DOT_S_DOT_D_DOT_in_theirs__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "DEVINE, I.S.D.",
				};

				const string ourName = "Devine Independent School District";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
			}
			[Test][Retry(2)]
			public void Given_dashed_word_in_ours_becomes_1_word_in_theirs__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "AMERICAN VOTECH ACADEMY INC",
				};

				const string ourName = "American Vo-Tech Academy, Inc.";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
			}

			[Test][Retry(2)]
			public void Given_county_sheriff_name__should_match_to_title()
			{
				// XGPPDM
				"sheriff-names".TryGetFromSessionStorage(() => new List<LawOfficerEFileModel>
				{
					new LawOfficerEFileModel("Bill E. Waybourn", false, "Tarrant", LawOfficerType.Sheriff.Description)
				});

				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Tarrant County Sheriff",
				};

				const string ourName = "Honarable Bill E. Waybourn";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(3);
			}
			[Test][Retry(2)]
			public void Given_person_2_words_in_ours_becomes_1_word_in_theirs__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "SHAVEQUA SMITH",
				};

				const string ourName = "Sha Vequa Smith";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_person_2_initials_in_ours_becomes_1_word_in_theirs__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "JE ROGERS",
				};

				const string ourName = "J. E. Rogers";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_organization_2_words_in_ours_becomes_1_word_in_theirs__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = false,
					OrganizationName = "CAPITAL ONE NA",
				};

				const string ourName = "Capital One, N.A.";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(3);
			}
			[Test][Retry(2)]
			public void Given_1_word_in_ours_becomes_2_words_in_theirs__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "John de Leon",
				};

				const string ourName = "John deLeon";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_1_extra_non_stop_word_in_suit__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Medina County",
				};

				const string ourName = "The County of Medina, Texas";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_3_extra_non_stop_words_in_suit__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "City Of Celina",
				};

				const string ourName = "City of Celina, a municipal corporation";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
			}
			[Test][Retry(2)]
			public void Given_same_order_but_efiletexas_uses_5_character_abbreviation__should_count_the_abbreviation()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "HORSESHOE BAY MAINT FUND INC",
				};

				const string ourName = "Horseshoe Bay Maintenance Fund, Inc.";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(5);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_same_order_but_efiletexas_uses_2_character_abbreviation__should_count_the_abbreviation()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "REEVES CO HOSPITAL DISTRICT",
				};

				const string ourName = "Reeves County Hospital District";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_same_order_but_efiletexas_uses_3_character_abbreviation__should_count_the_abbreviation()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "EASTLAND COUNTY APPRAISAL DIS",
				};

				const string ourName = "Eastland County Appraisal District";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_same_order_but_efiletexas_uses_4_character_abbreviation__should_count_the_abbreviation()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "CHEROKEE COUNTY APPRAISAL DIST",
				};

				const string ourName = "Cherokee County Appraisal District";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_ampersand_surrounded_by_spaces_vs_not_surrounded_by_spaces__should_match_100_percent()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "K&B NICHOLS FAMILY",
				};

				const string ourName = "K & B Nichols Family";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_stop_words__should_only_count_non_stop_words_in_percentage()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Medina County",
				};

				const string ourName = "The County of Medina, Texas";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
				match.Percentage.ShouldBeEqualTo(("Medina".Length + "County".Length)/(decimal)("Medina".Length + "County".Length+"Texas".Length));
			}
			[Test][Retry(2)]
			public void Given_name_with_ISD__should_expand_before_matching()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Medina Independent School District",
				};

				const string ourName = "Medina ISD";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_CCD__should_expand_before_matching()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Collin County CCD",
				};

				const string ourName = "Collin College";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(2);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_CISD__should_expand_before_matching()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "KIRBYVILLE C.I.S.D.",
				};

				const string ourName = "Kirbyville Consolidated Independent School District";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(5);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_Independent_School_District_vs_name_with_ISD__should_expand_ISD_before_matching()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Medina ISD",
				};

				const string ourName = "Medina Independent School District";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_Internal_Revenue_Service_vs_name_with_IRS__should_expand_IRS_before_matching()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "U.S.OF A. THROUGH I.R.S. U.S.",
				};

				const string ourName = "Internal Revenue Service";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(3);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_name_with_APOSTROPHE_s_vs_s_APOSTROPHE__should_drop_the_apostrophe_before_matching()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "WHITE BLUFF PROPERTY OWNER'S ASSOCIATION, INC.",
				};

				const string ourName = "White Bluff Property Owners' Association, INC."; // ZJDMYF
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(6);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_one_of_their_words_is_missing_a_letter_at_the_end__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "EMERGENCY SERVICE DISTRICT #1",
				};

				const string ourName = "Emergency Services District #1";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_one_of_their_words_has_the_wrong_last_letter__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "WILLIAM HARROLD KINSER",
				};

				const string ourName = "William Harroll Kinser";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(3);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_one_of_their_words_has_an_extra_letter__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "PHILLIP N FINDFROCK",
				};

				const string ourName = "Phillip N. Finfrock";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(3);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_one_of_their_words_is_missing_a_letter__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "PHILIP N FINFROCK",
				};

				const string ourName = "Phillip N. Finfrock";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(3);
				match.Percentage.ShouldBeEqualTo(1);
			}
			[Test][Retry(2)]
			public void Given_one_of_their_words_two_adjacent_letters_that_are_swapped__should_match()
			{
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "VANDERBILT MORTAGGE AND FINANCE, INC.",
				};
			
				const string ourName = "Vanderbilt Mortgage and Finance, Inc.";
				var match = ParticipantTools.GetMatchDetail(participant, ourName);
				match.NumMatchingParts.ShouldBeEqualTo(4);
				match.Percentage.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_GetMatchingEFilingCaseParticipantForSuitParty
		{
			[Test][Retry(2)]
			public void Given_our_organization_name_in_their_person_object__should_match()
			{
				// cherokee/netdata problem
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = " TEXAS",
					PersonSurnameSpecified = true,
					PersonSurname = "THE COUNTY OF CHEROKEE"
				};

				const string ourName = "The County of Cherokee, Texas";
				var caseParticipants = new[] { participant };
				var match = ParticipantTools.GetMatchingEFilingCaseParticipantForSuitParty(caseParticipants, ourName, 1);
				match.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Given_our_organization_name_matches_only_two_words_in_their_object__should_match()
			{
				// cherokee/netdata problem
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = " TEXAS",
					PersonSurnameSpecified = true,
					PersonSurname = "THE COUNTY OF CHEROKEE"
				};

				const string ourName = "Cherokee County Appraisal District";
				var caseParticipants = new[] { participant };
				var match = ParticipantTools.GetMatchingEFilingCaseParticipantForSuitParty(caseParticipants, ourName, 1);
				match.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Given_our_person_name_in_their_person_object__should_match()
			{
				// cherokee/netdata problem
				var participant = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = "Derry",
					PersonSurnameSpecified = true,
					PersonSurname = "Hinton"
				};

				const string ourName = "Derry Hinton";
				var caseParticipants = new[] { participant };
				var match = ParticipantTools.GetMatchingEFilingCaseParticipantForSuitParty(caseParticipants, ourName, 2);
				match.ShouldNotBeNull();
			}

			[Test][Retry(2)]
			public void Given_two_potential_matches_in_their_person_object__should_match_the_one_with_the_most_words_in_common_with_ours()
			{
				// cherokee/netdata problem
				var participant1 = new CaseParticipant
				{
					IsIndividual = true,
					PersonGivenNameSpecified = true,
					PersonGivenName = " TEXAS",
					PersonSurnameSpecified = true,
					PersonSurname = "THE COUNTY OF CHEROKEE"
				};
				// cherokee/netdata problem
				var participant2 = new CaseParticipant
				{
					IsIndividual = false,
					OrganizationName = "Cherokee County Appraisal District"
				};

				const string ourName = "The County of Cherokee, Texas";
				var caseParticipants = new[] { participant1, participant2 };
				var match = ParticipantTools.GetMatchingEFilingCaseParticipantForSuitParty(caseParticipants, ourName, 1);
				match.ShouldNotBeNull();
				ReferenceEquals(match, participant1).ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_MatchSuitDefendantsToEFilingCaseParticipants : IntegrationTestBase
		{ 
			[Test][Retry(2)]
			public void Given_defendant_name_has_initials__should_match_case_participant_with_initials_without_spaces()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant {
						Guid = "5aadc5b0-b2fa-49ac-ac3b-c2ec5415909b",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "B.",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "F.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Small",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Defendants.Add(new Defendant { Name = "B.F. Small", DefendantType = SuitDefendantType.Individual }); // should match

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(1);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[0]);
			}

			[Test][Retry(2)]
			public void Given_defendant_name_appears_multiple_times__should_not_mask_a_better_match()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "13535348-d74f-4113-8b21-974d6a11934c",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "John",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "O'Connell",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "9469b58d-6b06-4689-b890-69eb9ecbe75b",
						IsIndividual = false,
						OrganizationName = "Central Appraisal District of Taylor County",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "82bd310c-ff9d-48f3-884e-1fdb89a1cfb8",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Luiz",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "Lauro",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Gonzales",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "be4aed6e-56e6-4adb-8aa2-581951d613a6",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Rosalinda",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "Gonzales",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "e4704d6e-6d61-416a-9540-a8989410e3b8",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "John",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "G.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Blaney",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Defendants.Add(new Defendant { Name = "Luiz Lauro Gonzales", DefendantType = SuitDefendantType.Individual }); // should match
				@case.Defendants.Add(new Defendant { Name = "Francisco Javier Gonzalez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "John G. Blaney", DefendantType = SuitDefendantType.Individual }); // should match
				@case.Defendants.Add(new Defendant { Name = "Luiz Lauro Gonzales", DefendantType = SuitDefendantType.Individual });

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(2);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[2]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Defendants[2]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[4]);
			}

			[Test][Retry(2)]
			public void Given_defendant_has_multiple_partial_matches_in_suit__should_use_best_matches()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "01718deb-7934-4c46-9763-d7d44796dcc2",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Matthew",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "Tepper",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "19808fb8-7c3a-4ba5-b38d-02e50a6cacce",
						IsIndividual = false,
						OrganizationName = "The County of Wharton, Texas",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "4a96fa12-c9d2-40ac-a9a3-2388c4a87653",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Gilbert",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "J.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Valdez",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "9ec0a6dd-2040-448c-989f-f891abaf3206",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Miguel",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "Valdez",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "6735a5dc-415a-4d2d-80e1-1fddcd47a5de",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Lucy",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "V.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Flores",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "5a713344-7bd3-4dd9-8927-d955886a8890",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Millie",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "V.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Pena",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Defendants.Add(new Defendant { Name = "Gilbert J. Valdez", DefendantType = SuitDefendantType.Individual }); // should match
				@case.Defendants.Add(new Defendant { Name = "Miguel Valdez, Jr.", DefendantType = SuitDefendantType.Individual });  // ambiguous
				@case.Defendants.Add(new Defendant { Name = "Lucy V. Flores", DefendantType = SuitDefendantType.Individual }); // should match
				@case.Defendants.Add(new Defendant { Name = "Millie V. Pena", DefendantType = SuitDefendantType.Individual }); // should match
				@case.Defendants.Add(new Defendant { Name = "Maria Valdez Alaniz", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Joe Valdez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Ben Valdez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Rosie Valdez Rivera", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Pete Valdez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Lucio Valdez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Stella Valdez Perez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Henry Richard Valdez", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Miguel Valdez, Sr.", DefendantType = SuitDefendantType.Individual }); // ambiguous

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(4);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[2]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Defendants[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[3]);
				result[2].Item1.ShouldBeSameInstanceAs(@case.Defendants[2]);
				result[2].Item2.ShouldBeSameInstanceAs(caseParticipants[4]);
				result[3].Item1.ShouldBeSameInstanceAs(@case.Defendants[3]);
				result[3].Item2.ShouldBeSameInstanceAs(caseParticipants[5]);
			}
			[Test][Retry(2)]
			public void Given_defendant_is_legitimately_duplicated__should_match_each_once()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "facb26f0-f931-493d-a847-8c046047cff5",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "TEPPER",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "39943577-5a63-4149-b872-72392c675667",
						IsIndividual = false,
						OrganizationName = "THE COUNTY OF GUADALUPE, TEXAS",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "37c64a06-9557-41e8-b519-a646efcf7177",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "TEPPER",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "f7683224-4dce-48fa-9ce9-e2fd6ac37480",
						IsIndividual = false,
						OrganizationName = "The County of Comal, Texas",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "d6b1928f-0c5b-46c5-89ee-ae43d51767e2",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "BILL",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "J.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "KLINGEMANN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "809d0a52-2528-4e76-ad55-2b3dfa5a6e13",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "William",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "Heath",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "48829ac8-db54-4b8b-950d-8d4efed47cbb",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Kena",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "Heath",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "4bb89035-59b4-47d2-91f3-9975ac2faff3",
						IsIndividual = false,
						OrganizationName = "Green Point Credit, L.L.C.",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "6854",
					},
					new CaseParticipant
					{
						Guid = "c9dfb926-6c0b-437a-b212-be5637a44512",
						IsIndividual = false,
						OrganizationName = "Ditech Financial, LLC",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "6854",
					},
					new CaseParticipant
					{
						Guid = "27b2c16e-7d6d-46cb-97e4-82c8c388e139",
						IsIndividual = false,
						OrganizationName = "Ditech Financial, LLC",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "6854",
					},
					new CaseParticipant
					{
						Guid = "728454b6-834a-4068-8680-a2c73bdc512e",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "afa8a309-c7e8-4afd-aeed-38cd47f54f87",
						IsIndividual = false,
						OrganizationName = "RSLR Properties, LLP",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "1f5e49c1-3230-49bd-ab79-39a4c2120540",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "NATALIE",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "D.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "PAUL",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "1ae8d8fa-8864-4e90-9ade-6fd6113c2750",
						IsIndividual = false,
						OrganizationName = "Ditech Financial LLC",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "6854",
					}
				};

				var @case = new Case();
				@case.Defendants.Add(new Defendant { Name = "Green Point Credit, L.L.C.", Information = "successor by merger to Greenpoint Credit Corporation", DefendantType = SuitDefendantType.LimitedLiabilityCompany });
				@case.Defendants.Add(new Defendant { Name = "Ditech Financial, LLC", Information = "successor in interest to Greenpoint Credit, LLC", DefendantType = SuitDefendantType.LimitedLiabilityCompany });
				@case.Defendants.Add(new Defendant { Name = "Ditech Financial, LLC", DefendantType = SuitDefendantType.LimitedLiabilityCompany });

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(3);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[7]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Defendants[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[8]);
				result[2].Item1.ShouldBeSameInstanceAs(@case.Defendants[2]);
				result[2].Item2.ShouldBeSameInstanceAs(caseParticipants[9]);
			}

			[Test][Retry(2)]
			public void Given_their_defendant_name_is_all_in_one_field__Should_be_able_to_match()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "61982dcf-edbf-4cdc-b2e5-5557297e1436",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "322ea25d-9a6c-4d1e-a770-f7a239086cd2",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "BALMORHEA CITY, TOWN OF",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					},
					new CaseParticipant
					{
						Guid = "98475ec8-a0db-4301-8e02-76722752d44e",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "PARKER W JOHNSON",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "82b4c889-2916-4a00-be25-fa91bfed99f2",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "CAMMARANO, CRISTI",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2854",
					},
					new CaseParticipant
					{
						Guid = "574728ae-cfb9-48b3-b868-c6654a6b4c60",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "83a76684-86e5-47d0-8816-1c38d7a17934",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "BALMORHEA ISD",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					},
					new CaseParticipant
					{
						Guid = "ff11bbb2-2a99-4693-868b-a43fca32aa47",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "fe97c53e-1fa9-4363-a66c-554cfda29605",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "REEVES CO HOSPITAL DISTRICT",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					},
					new CaseParticipant
					{
						Guid = "3a584ab9-a519-497c-b9ce-b5b0f7eb279a",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "08ab180c-a63b-4f83-aed6-0ec3f7e5dc6e",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "REEVES CO GROUND WATER CONSERVATION DISTRICT",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					}
				};

				var @case = new Case();
				@case.Defendants.Add(new Defendant { Name = "Cristi Cammarano", DefendantType = SuitDefendantType.Individual });

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(1);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[3]);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_match_a_multiple_defendants()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "554011b2-e1ad-4667-a327-ef3227c51ac4",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "NOE",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "M.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "REYES",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "abf4e2e4-69fe-4dda-975c-60394a6700eb",
						IsIndividual = false,
						OrganizationName = "The County of Bastrop, Texas",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "1a2a34c6-07ac-4076-bb1b-e02c65895ad3",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "William",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "H",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Jenkins",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "6985a309-58a8-4df3-8eab-f1fa0d386f7d",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Charles",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "E.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Dorsett",
						PersonSurnameSpecified = true,
						RoleCode = "157493",
					},
					new CaseParticipant
					{
						Guid = "b6b8d461-3ae3-4512-bc80-462dd9750341",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Denise",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "H.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Morrison",
						PersonSurnameSpecified = true,
						RoleCode = "157493",
					},
					new CaseParticipant
					{
						Guid = "fa6d4fdf-09f3-4b2a-a410-baf7f7a344e5",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Charleen",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "N.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Dorsett",
						PersonSurnameSpecified = true,
						RoleCode = "157493",
					},
					new CaseParticipant
					{
						Guid = "448148f2-afe7-4279-9cb2-61b67aa5303e",
						IsIndividual = false,
						OrganizationName = "Indian Lake Owners Association",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "157384",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Bastrop, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Defendants.Add(new Defendant { Name = "Charles E. Dorsett", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Denise H. Morrison", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Charleen N. Dorsett", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Indian Lake Owners Association", DefendantType = SuitDefendantType.GenericBusiness });

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(4);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[3]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Defendants[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[4]);
				result[2].Item1.ShouldBeSameInstanceAs(@case.Defendants[2]);
				result[2].Item2.ShouldBeSameInstanceAs(caseParticipants[5]);
				result[3].Item1.ShouldBeSameInstanceAs(@case.Defendants[3]);
				result[3].Item2.ShouldBeSameInstanceAs(caseParticipants[6]);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_match_defendants_with_partial_names()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "0e5fe4d7-6f70-4400-8dbb-0ed60034a50d",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "M. ELIZABETH",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VAUGHN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "d84e771d-43b8-4b0f-9bc6-2030b6540544",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = " TEXAS",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "THE COUNTY OF CHEROKEE",
						PersonSurnameSpecified = true,
						RoleCode = "136253",
					},
					new CaseParticipant
					{
						Guid = "85a0ad18-04c2-4807-9b85-80a0203a41f8",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "M. ELIZABETH",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VAUGHN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "ebcad711-4da6-46e0-bad4-97f8f11753f6",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurname = "CHEROKEE COUNTY APPRAISAL DIST",
						PersonSurnameSpecified = true,
						RoleCode = "136253",
					},
					new CaseParticipant
					{
						Guid = "123b4274-da14-429b-a953-02d734ae6ad6",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "KELLEY D.",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "HARRIS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "de2dc47b-030d-46e6-8ba2-4e7ac795ef97",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "REBECCA L.",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "HARRIS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "1ad9d064-275c-4290-b3b9-52c6a8554c43",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "JAMIE",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "SILVER",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "a3114fb1-fbbf-4c15-96c2-bdcf1eee24ea",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VANDERBILT MORTGAGE AND FINANC",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Cherokee, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "Cherokee County Appraisal District", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Defendants.Add(new Defendant { Name = "Kelley D. Harris", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Rebecca L. Harris", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Vanderbilt Mortgage and Finance, Inc.", DefendantType = SuitDefendantType.Corporation });

				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(3);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Defendants[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[4]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Defendants[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[5]);
				result[2].Item1.ShouldBeSameInstanceAs(@case.Defendants[2]);
				result[2].Item2.ShouldBeSameInstanceAs(caseParticipants[7]);
			}

			[Test][Retry(2)]
			public void Given_hundreds_of_defendants__should_still_be_very_fast()
			{
				var caseParticipants = JsonReaderWriter.DeserializeFromJsonString<List<CaseParticipant>>(CaseParticipantsJson);
				caseParticipants.Count.ShouldBeEqualTo(383);
				var defendantNames = JsonReaderWriter.DeserializeFromJsonString<List<string>>(DefendantNamesJson);
				defendantNames.Count.ShouldBeEqualTo(383);
				ThreadExtensions.RemoveKey("sheriff-names");
				var sheriffs = "sheriff-names".TryGetFromSessionStorage(() =>
				{
					var lawOfficerEFileModels = JsonReaderWriter.DeserializeFromJsonString<IList<LawOfficerEFileModel>>(LawOfficerEfileModelsJson);
					return lawOfficerEFileModels;
				});
				sheriffs.Count.ShouldBeEqualTo(370);
				var @case = new Case();
				foreach (var defendantName in defendantNames)
				{
					@case.Defendants.Add(new Defendant
					{
						Name = defendantName, 
						Information = Guid.NewGuid().ToString() // so duplicate names result in different defendants
					});
				}

				@case.Defendants.Count.ShouldBeEqualTo(383); // note 3 duplicates resolved by Information guid

				var stopwatch = new Stopwatch();
				stopwatch.Start();
				var result = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(383);
				stopwatch.Elapsed.TotalSeconds.ShouldBeLessThan(10);
			}

		}

		[TestFixture]
		public class When_asked_to_MatchSuitPartiesToEFilingCaseParticipants : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_multiple_parties_with_shortened_words__Should_be_able_to_match()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "61982dcf-edbf-4cdc-b2e5-5557297e1436",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "322ea25d-9a6c-4d1e-a770-f7a239086cd2",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "BALMORHEA CITY, TOWN OF",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					},
					new CaseParticipant
					{
						Guid = "98475ec8-a0db-4301-8e02-76722752d44e",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "PARKER W JOHNSON",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "82b4c889-2916-4a00-be25-fa91bfed99f2",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "CAMMARANO, CRISTI",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2854",
					},
					new CaseParticipant
					{
						Guid = "574728ae-cfb9-48b3-b868-c6654a6b4c60",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "83a76684-86e5-47d0-8816-1c38d7a17934",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "BALMORHEA ISD",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					},
					new CaseParticipant
					{
						Guid = "ff11bbb2-2a99-4693-868b-a43fca32aa47",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "fe97c53e-1fa9-4363-a66c-554cfda29605",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "REEVES CO HOSPITAL DISTRICT",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					},
					new CaseParticipant
					{
						Guid = "3a584ab9-a519-497c-b9ce-b5b0f7eb279a",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "MATTHEW TEPPER",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "08ab180c-a63b-4f83-aed6-0ec3f7e5dc6e",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "REEVES CO GROUND WATER CONSERVATION DISTRICT",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "2884",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "Reeves County Hospital District", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "Reeves County Ground Water Conservation District", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "The County of Reeves, Texas", PartyType = SuitCaseEntityType.Intervenor });
				@case.Parties.Add(new Party { Name = "Balmorhea Independent School District", PartyType = SuitCaseEntityType.Intervenor });
				@case.Parties.Add(new Party { Name = "The City of Balmorhea, Texas", PartyType = SuitCaseEntityType.Intervenor });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(4);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Parties[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[7]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Parties[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[9]);
				result[2].Item1.ShouldBeSameInstanceAs(@case.Parties[3]);
				result[2].Item2.ShouldBeSameInstanceAs(caseParticipants[5]);
				result[3].Item1.ShouldBeSameInstanceAs(@case.Parties[4]);
				result[3].Item2.ShouldBeSameInstanceAs(caseParticipants[1]);
			}

			[Test][Retry(2)]
			public void Given_two_CaseParticipants_with_identical_names__should_match_the_first()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "e4ad488c-ade4-4d89-b35d-bf4e801ed28e",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "HARVEY",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "M.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "ALLEN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "a8dcc6be-efcb-45b2-a492-ea7c0ae18b61",
						IsIndividual = false,
						OrganizationName = "The County of Henderson, Texas",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "cc7b5cbe-53dd-4a34-90ad-1f8eb353f265",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "JOYCE",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "M",
						PersonMiddleNameSpecified = true,
						PersonSurname = "HOBBS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "4f1f4e9b-3b78-4fc3-a269-db1253fbda28",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "EMILY",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "HOBBS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "2bb95a9b-b6b3-44fb-a7dd-60781279ae5b",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "TRACY",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "HOBBS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "89d29187-6bb1-44df-86f8-b0b620f73470",
						IsIndividual = false,
						OrganizationName = "MALAKOFF INDEPENDENT SCHOOL DISTRICT",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "4176",
					},
					new CaseParticipant
					{
						Guid = "7e341357-a891-40d2-80e9-71e5239f4422",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Alison",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "C",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Wylie",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "a44c89b0-5022-4505-9c4c-eab78cc41a2a",
						IsIndividual = false,
						OrganizationName = "Malakoff Independent School District",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "e52a6546-e120-476f-b72e-638af90aef05",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Joyce",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "Hobbs",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "73a41c44-ed99-4c89-bccb-547c9fef3312",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "GERRI",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "TAYLOR",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Henderson, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "Malakoff Independent School District", PartyType = SuitCaseEntityType.Intervenor });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(2);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Parties[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[1]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Parties[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[5]);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_match_a_single_plaintiff()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "554011b2-e1ad-4667-a327-ef3227c51ac4",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "NOE",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "M.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "REYES",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "abf4e2e4-69fe-4dda-975c-60394a6700eb",
						IsIndividual = false,
						OrganizationName = "The County of Bastrop, Texas",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "1a2a34c6-07ac-4076-bb1b-e02c65895ad3",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "William",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "H",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Jenkins",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "6985a309-58a8-4df3-8eab-f1fa0d386f7d",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Charles",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "E.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Dorsett",
						PersonSurnameSpecified = true,
						RoleCode = "157493",
					},
					new CaseParticipant
					{
						Guid = "b6b8d461-3ae3-4512-bc80-462dd9750341",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Denise",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "H.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Morrison",
						PersonSurnameSpecified = true,
						RoleCode = "157493",
					},
					new CaseParticipant
					{
						Guid = "fa6d4fdf-09f3-4b2a-a410-baf7f7a344e5",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "Charleen",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "N.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "Dorsett",
						PersonSurnameSpecified = true,
						RoleCode = "157493",
					},
					new CaseParticipant
					{
						Guid = "448148f2-afe7-4279-9cb2-61b67aa5303e",
						IsIndividual = false,
						OrganizationName = "Indian Lake Owners Association",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "157384",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Bastrop, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Defendants.Add(new Defendant { Name = "Charles E. Dorsett", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Denise H. Morrison", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Charleen N. Dorsett", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Indian Lake Owners Association", DefendantType = SuitDefendantType.GenericBusiness });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(1);
				// ordered by name length desc, then name
				result.Single().Item1.ShouldBeSameInstanceAs(@case.Parties.Single());
				result.Single().Item2.ShouldBeSameInstanceAs(caseParticipants[1]);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_match_a_single_plaintiff_and_intervenor()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "7bfe731e-cdca-47ab-85ce-a3888c6098c0",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "HARVEY",
						PersonGivenNameSpecified = true,
						PersonMiddleName = "M.",
						PersonMiddleNameSpecified = true,
						PersonSurname = "ALLEN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "b2ed1d14-2017-47b8-bade-d61aa16b2ff8",
						IsIndividual = false,
						OrganizationName = "The County of Henderson, Texas",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
					new CaseParticipant
					{
						Guid = "9980e698-fbeb-4cd9-9dfb-9d4e3c66c635",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "ELVIS",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "LANGLEY",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "75c59fb0-9566-4161-981e-c28e273355ce",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "SHELLEY",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "LANGLEY",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "e8d06a76-b5fa-4ac8-bf21-4f5dca6f4386",
						IsIndividual = false,
						OrganizationName = "BROWNSBORO INDEPENDENT SCHOOL DISTRICT",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "4176",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Henderson, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "Brownsboro Independent School District", PartyType = SuitCaseEntityType.Intervenor });
				@case.Defendants.Add(new Defendant { Name = "Elvis Langley", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Shelley Langley", DefendantType = SuitDefendantType.Individual });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(2);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Parties[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[1]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Parties[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[4]);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_match_two_plaintiffs_with_common_words()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "0e5fe4d7-6f70-4400-8dbb-0ed60034a50d",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "M. ELIZABETH",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VAUGHN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "d84e771d-43b8-4b0f-9bc6-2030b6540544",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = " TEXAS",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "THE COUNTY OF CHEROKEE",
						PersonSurnameSpecified = true,
						RoleCode = "136253",
					},
					new CaseParticipant
					{
						Guid = "85a0ad18-04c2-4807-9b85-80a0203a41f8",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "M. ELIZABETH",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VAUGHN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "ebcad711-4da6-46e0-bad4-97f8f11753f6",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurname = "CHEROKEE COUNTY APPRAISAL DIST",
						PersonSurnameSpecified = true,
						RoleCode = "136253",
					},
					new CaseParticipant
					{
						Guid = "123b4274-da14-429b-a953-02d734ae6ad6",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "KELLEY D.",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "HARRIS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "de2dc47b-030d-46e6-8ba2-4e7ac795ef97",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "REBECCA L.",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "HARRIS",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "1ad9d064-275c-4290-b3b9-52c6a8554c43",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "JAMIE",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "SILVER",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "a3114fb1-fbbf-4c15-96c2-bdcf1eee24ea",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VANDERBILT MORTGAGE AND FINANC",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Cherokee, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "Cherokee County Appraisal District", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Defendants.Add(new Defendant { Name = "Kelley D. Harris", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Rebecca L. Harris", DefendantType = SuitDefendantType.Individual });
				@case.Defendants.Add(new Defendant { Name = "Vanderbilt Mortgage and Finance, Inc.", DefendantType = SuitDefendantType.Corporation });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(2);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Parties[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[1]);
				result[1].Item1.ShouldBeSameInstanceAs(@case.Parties[1]);
				result[1].Item2.ShouldBeSameInstanceAs(caseParticipants[3]);
			}
			[Test][Retry(2)]
			public void Given_party_has_multiple_potential_matches_in_suit__should_use_best_matches()
			{
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "4193800a-4735-4f8c-8964-2b287eec1c26",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "M. ELIZABETH",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "VAUGHN",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "88b717bd-7699-4be5-b374-0b8020b6490b",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurname = "COUNTY OF CHEROKEE",
						PersonSurnameSpecified = true,
						RoleCode = "136253",
					},
					new CaseParticipant
					{
						Guid = "fa8fd4c7-85a6-457e-87f9-09461f836d18",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "JAMIE",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "SILVER",
						PersonSurnameSpecified = true,
						RoleCode = "ATTY",
					},
					new CaseParticipant
					{
						Guid = "cb760c09-232d-49d5-8517-7f1cdbf56516",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "LLC",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "GREEN TREE SERVICING",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "5264a161-e12b-4758-88a8-43c8e7364a90",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "DERRICK D.",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "DONNELL",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					},
					new CaseParticipant
					{
						Guid = "2b8dec91-e7e9-430b-b2ff-722906e67fd1",
						IsIndividual = true,
						OrganizationName = null,
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenName = "CHERYL",
						PersonGivenNameSpecified = true,
						PersonMiddleNameSpecified = false,
						PersonSurname = "WHITE",
						PersonSurnameSpecified = true,
						RoleCode = "3387",
					}
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "The County of Cherokee, Texas", PartyType = SuitCaseEntityType.Plaintiff });
				@case.Parties.Add(new Party { Name = "Cherokee County Appraisal District", PartyType = SuitCaseEntityType.Intervenor });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(1);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Parties[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[1]);
			}
			[Test][Retry(2)]
			public void Given_party_matches_suit_co_plaintiff__should_use_it()
			{
				// NMLFCF
				var caseParticipants = new[]
				{
					new CaseParticipant
					{
						Guid = "38e7dc43-275f-4fa4-a17e-fdb5c021f297",
						IsIndividual = false,
						OrganizationName = "City of Waco - Municipal Liens",
						PersonEmail = null,
						PersonFullNameSpecified = false,
						PersonGivenNameSpecified = false,
						PersonMiddleNameSpecified = false,
						PersonSurnameSpecified = false,
						RoleCode = "3426",
					},
				};

				var @case = new Case();
				@case.Parties.Add(new Party { Name = "City of Waco - Municipal Liens", PartyType = SuitCaseEntityType.CoPlaintiff });

				var result = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
				result.Count.ShouldBeEqualTo(1);
				result[0].Item1.ShouldBeSameInstanceAs(@case.Parties[0]);
				result[0].Item2.ShouldBeSameInstanceAs(caseParticipants[0]);
			}
		}

		private static string DefendantNamesJson = @"{
  ""$type"": ""System.Collections.Generic.List`1[[System.String, mscorlib]], mscorlib"",
  ""$values"": [
    ""Roscoe Choyce"",
    ""Erie Brashears Choyce"",
    ""Sallie Choyce Tanner"",
    ""Rachel Tanner Lane"",
    ""Juanita Lane Lacy"",
    ""Velmon Garden"",
    ""Percy Lane, Jr."",
    ""L. C. Lane"",
    ""Frank Lane"",
    ""Charlie Mae Lane"",
    ""Eddie Joe Coleman"",
    ""Alberta Lane Spillman"",
    ""Shirley Faye Spillman"",
    ""Roberta Gordon"",
    ""Gloria McHenry"",
    ""Milton Gordon"",
    ""Robert E. Gordon"",
    ""Jennie V. Drayden"",
    ""Ada B. Fuller"",
    ""Jeffrey Tanner Coleman"",
    ""Ethel Tanner Bennett"",
    ""Doris Tanner Walton"",
    ""Julia Tanner Webb"",
    ""Adam Tanner"",
    ""Omery J. Tanner, Sr."",
    ""Omery J. Tanner, Jr."",
    ""Estella Tunner Prade"",
    ""James Tanner"",
    ""Annie Mae Tanner Houston"",
    ""Reginald Campbell"",
    ""Roosevelt Tanner"",
    ""Erie Grant"",
    ""Eugene Horton Choyce"",
    ""Pearline Choyce Jones"",
    ""William Jennings Choyce"",
    ""Betty Choyce Webb"",
    ""Ruth Choyce Mallory"",
    ""David Choyce"",
    ""Sarah Lee Choyce"",
    ""James Henry Choyce"",
    ""Charlene Choyce Walker"",
    ""William J. Walker"",
    ""Ann Choyce"",
    ""Dimmie Choyce"",
    ""Eliza Choyce Strange"",
    ""Willie Mae Strange Mayes"",
    ""Henry Strange"",
    ""Calvin C. Strange"",
    ""Pearlie Beatrice Strange Anderson"",
    ""Leatha Ann Anderson Hodge"",
    ""Tommie T. Strange Patterson"",
    ""James Strange"",
    ""Annie Mae Strange"",
    ""Alex Strange, Jr."",
    ""Leola Choyce Daniels"",
    ""Larett Daniels Jones"",
    ""Booker T. Daniels"",
    ""Sadie B. Daniels"",
    ""Carl Daniels"",
    ""Erie Lee Daniels"",
    ""Joe Clyde Richardson"",
    ""Delphine Gordon"",
    ""DeMarcus Gordon"",
    ""Arzelle Daniels Williams"",
    ""George Daniels"",
    ""Charles Leon Daniels, Sr."",
    ""Ernest F. Choyce"",
    ""E. F. Choyce, Jr."",
    ""Charlie Mae Choyce Ingram"",
    ""Charley Choyce, Sr."",
    ""Pauline Choyce Everett"",
    ""Clifford Everett"",
    ""George Everett, Jr."",
    ""Gillis Choyce"",
    ""Leon Choyce"",
    ""Tanya Choyce Williams"",
    ""Latonya Choyce Bentley"",
    ""Victor Choyce"",
    ""Andrea Choyce McDonald"",
    ""Tomika Choyce Osby"",
    ""Deterion Choyce Lively"",
    ""Shirley Choyce Turner"",
    ""Charley Choyce, Jr."",
    ""Ruby Annette Choyce"",
    ""Tangela Nowell Banks"",
    ""Ethel Urleen Choyce"",
    ""Dora Marie Cooper"",
    ""William Cooper"",
    ""Ulysses Choyce"",
    ""Bobby Jean Choyce"",
    ""Helen Marie Walker Forte"",
    ""Regina Walker"",
    ""Alonzo Choyce"",
    ""Calvin Choyce"",
    ""Burlee Choyce"",
    ""Coria Choyce"",
    ""Annie Jean Choyce Stephens"",
    ""Maude Choyce"",
    ""Roy James Davis"",
    ""Cleveland Choyce"",
    ""Irvin Choyce"",
    ""Avie Choyce"",
    ""Jennie V. Choice"",
    ""John H. Choyce"",
    ""Winston Choyce"",
    ""Memoria Choyce Daniels"",
    ""Gueffery Winston Daniels"",
    ""Clarice Abercrombie"",
    ""Betty Joanne Anderson"",
    ""Arthur Choyce"",
    ""Kinley Choyce"",
    ""Eula M. Phillip"",
    ""Winifred Choyce"",
    ""Niclus Choyce"",
    ""Glonda Evette Choyce Marks"",
    ""Kimberly Denise Choyce James"",
    ""Arthur Keith James"",
    ""Ladarius Vernard Choyce"",
    ""Sanswalez Denzell Choyce"",
    ""Berniece Choyce"",
    ""Howard Choyce"",
    ""Tony Choyce"",
    ""Tyrone Choyce"",
    ""W. E. Choyce"",
    ""Harry D. Choyce"",
    ""Willie Earl Choyce"",
    ""Darlene Choyce Davis"",
    ""Diane Choyce Phillips"",
    ""Kathrine Annette Choyce Lang"",
    ""Hyrtice Choyce"",
    ""Hyrtice Don Choyce"",
    ""Verbena Ruth Choyce King"",
    ""Eliza Marie Choyce"",
    ""Juanita Choyce Ray"",
    ""James E. Ray"",
    ""Ruth Hazel Choyce Brooks"",
    ""Deaster Brooks Prince"",
    ""Korenda Brooks"",
    ""Idell Choyce"",
    ""Ada Mae Choyce Andrews"",
    ""James W. Choyce"",
    ""John Choyce"",
    ""Jimmy Choyce"",
    ""Jimmy Choyce, Jr."",
    ""Shawn Choyce"",
    ""Idell Choyce, Jr."",
    ""L. C. Choyce"",
    ""Finley Choyce"",
    ""Newton Choyce"",
    ""Peter Choyce"",
    ""Mae Francis Choyce Salter"",
    ""Deborah A. Salter"",
    ""Sherry Lee Salter"",
    ""Finley Choyce, Jr."",
    ""Robert Choyce"",
    ""R. C. Choyce"",
    ""Juliaetta Robinson"",
    ""Walter Robinson"",
    ""Sean Robinson"",
    ""Michael Robinson"",
    ""Katherine Jones"",
    ""Margie Marie Green"",
    ""Johnny A. Choyce"",
    ""Willie F. Choyce Glover"",
    ""Columbus Choyce"",
    ""James J. Jackson"",
    ""Sammie Faye Blake"",
    ""OkTex Oil and Gas, Inc."",
    ""P&A Oil Company"",
    ""Westchester Assets Company, LTD"",
    ""Dessie Higgs"",
    ""Carrie Moore"",
    ""Dilworth Gordon"",
    ""Lee Ardis Gordon"",
    ""Francis Hicks"",
    ""Mary Louise Johnson"",
    ""James Gordon"",
    ""Larry Lane"",
    ""Charles Gordon"",
    ""Brenda Anderson"",
    ""Sharon Gordon"",
    ""Alberta Lane"",
    ""Marvin Bowers"",
    ""Henry G. Coleman"",
    ""Winifred Joyce Jones"",
    ""Linda Lane"",
    ""Warreen Washington"",
    ""JoAnn Graves"",
    ""Delois Haggerty"",
    ""Roy James Bennett"",
    ""William Bennett"",
    ""Richard Bennett"",
    ""Willie Fred Bennett"",
    ""Melvin Spillman"",
    ""Anthony Hill"",
    ""Rachel Annette Stephen"",
    ""Gwendolyn Smoots"",
    ""Doris Marie Gordon Cherry"",
    ""Detrice Bailey"",
    ""Mozelle Long"",
    ""Albert L. Gordon"",
    ""Bobby Gordon"",
    ""Robyn R. Gordon"",
    ""Robert E. Gordon, Jr."",
    ""Tevin C. Gordon"",
    ""Jerry W. Gordon"",
    ""Dorothy Tigner"",
    ""Betty Howard"",
    ""Laynetta Justice"",
    ""Doris Drayden-Walker"",
    ""Lewis Jame Dryden"",
    ""Gloria Lane"",
    ""Oleather Mitchell"",
    ""Marget Tyson"",
    ""Leatrice Tanner Brown"",
    ""Vicky Tanner"",
    ""Preston Tanner"",
    ""Omery Tanner, III."",
    ""Ronald Tanner"",
    ""Ernest Choyce"",
    ""Benjamin Choyce"",
    ""Diece Choyce"",
    ""Cedric Choyce"",
    ""William Choyce, Jr."",
    ""Lamont Choyce"",
    ""Subrena Choyce"",
    ""Vincent Eugene Webb"",
    ""Jonas Larry Crawford"",
    ""Gwendolyn E. Choyce"",
    ""James E. Choyce"",
    ""Andrea Choyce"",
    ""Eleasia R. Choyce"",
    ""Clifton Choyce"",
    ""Timmothy E. Choyce"",
    ""Joyce Walker Smith"",
    ""Edward L. Smith"",
    ""Debra L. Walker"",
    ""Linda K. Walker"",
    ""Dwayne E. Walker"",
    ""Cynthia Walker"",
    ""Claudia A. Payne"",
    ""Gregory N. Walker"",
    ""Sandra G. Powell"",
    ""Betty Louise Anderson Washington"",
    ""Demetri Anderson"",
    ""Sheila Ann Robey Bailey"",
    ""Jeffery Daniels"",
    ""Michael Daniels"",
    ""Darrell Wayne Daniels"",
    ""Stacy Minter"",
    ""Tracy Williams"",
    ""Anthony Gordon"",
    ""James Gordon, Jr."",
    ""Stephanie Gordon"",
    ""Angela Daniels"",
    ""Nora L. Daniels"",
    ""Ernest Lee Williams"",
    ""Mary Ann Joshua Thompson"",
    ""George E. Daniels"",
    ""Lonzetta Williams Hill"",
    ""Sandra Jean Daniels Adams"",
    ""Brenda Joyce Daniels Reece"",
    ""George E. Daniels"",
    ""Charles Leon Daniels, Jr."",
    ""Kynishia Renee Daniels"",
    ""Brian Christian Daniels"",
    ""Beverly Renee Daniels Hall"",
    ""Larry D. Daniels"",
    ""Sandra Denise Daniels Cullens"",
    ""Reginald Eugene Daniels, Sr."",
    ""Yolanda Kay Daniels Roberts"",
    ""Marion Everett Sanders"",
    ""Carolyn Everett Noland"",
    ""Freddie Lee Everett"",
    ""Eugene Everett"",
    ""Jahrule Everett"",
    ""Zepora Everett"",
    ""DeJuan Everett"",
    ""Demonia Choyce Box"",
    ""Leona Choyce Long"",
    ""John Choyce"",
    ""James Choyce"",
    ""Jerry Choyce"",
    ""Larry Choyce"",
    ""Mabel Choyce"",
    ""Dora Mae Choyce Williams"",
    ""Louise Choyce Garth"",
    ""Diane Choyce Torrence"",
    ""Johnnie Mae Nowell Bounds"",
    ""Jermaine Askew"",
    ""Bryan Jones"",
    ""Artavious Brown"",
    ""Devontae Pierson"",
    ""Botynna Jones"",
    ""Arquisha Brown"",
    ""Fredrick Cooper"",
    ""Reginald Cooper, Jr."",
    ""Yolanda Cooper"",
    ""Kathleen Batts"",
    ""Gail L. Choyce"",
    ""Charline Starks"",
    ""Reginald L. Choyce"",
    ""Marvin Earl Choyce"",
    ""Kenneth Choyce"",
    ""Byran Choyce"",
    ""Donald Walker"",
    ""Lee Walker"",
    ""Timothy Walker"",
    ""Howard Daniels, Jr."",
    ""Carolyn Sue Frazier"",
    ""Tommy Choyce"",
    ""Gloria Stauts"",
    ""Arthur Choyce, Jr."",
    ""Eddie James Choyce"",
    ""Charlie Choyce"",
    ""James Earl Choyce"",
    ""Ladelsha Marlsha Choyce"",
    ""Sandra Choyce"",
    ""Eugene Hay"",
    ""Tony Choyce, Jr."",
    ""Monique Choyce"",
    ""Ramon Choyce"",
    ""Trent Choyce"",
    ""Winston Earnest Choyce, III."",
    ""Willie Earl Choyce, Jr."",
    ""Willie Pearl Choyce Smith"",
    ""Regina McLoed"",
    ""Safiya Neal"",
    ""Sareel Neal"",
    ""Lanetta Davis"",
    ""Calvin Choyce"",
    ""Lovevelle Lang"",
    ""Enja Lang"",
    ""Zim Jackson"",
    ""Sim Jackson"",
    ""Fredrick Burton"",
    ""Belenthia Choyce Epps"",
    ""Verbenia Choyce Cobbs"",
    ""Jewerlanda Greer"",
    ""Quovadis D. King"",
    ""Clint B. King"",
    ""Raymond B. Choyce"",
    ""Carolyn Ray"",
    ""Anthony E. Ray"",
    ""Antoinette Ray"",
    ""Raymond Raynard Choyce"",
    ""Herbert Choyce"",
    ""Floyd Choyce"",
    ""Sharlene Choyce"",
    ""Helen Choyce Powell Dixon"",
    ""Ray N. Brooks"",
    ""Brenda Brooks"",
    ""Donna J. Brooks"",
    ""Carlos Carley"",
    ""Shirley Andrews Lee"",
    ""Ada Shorter"",
    ""Peggy Silmon"",
    ""Sandy Delaine Choyce"",
    ""Carol Choyce"",
    ""Larry E. Choyce"",
    ""Darrie W. Choyce"",
    ""Sandra Kay Choyce Latimer"",
    ""Reginald G. Choyce"",
    ""Nelson R. Choyce"",
    ""Ronald Scovil, Jr."",
    ""Johnathan Finley Choyce, III."",
    ""David R. Choyce"",
    ""Armando Robinson"",
    ""Hugh Robinson"",
    ""Sikeyaa Robinson"",
    ""Russia Robinson"",
    ""Charles Robinson"",
    ""Betty Robinson"",
    ""Michele Robinson"",
    ""Janet Robinson"",
    ""Jennifer Jones"",
    ""Willie Hill Evans"",
    ""Elik Strange"",
    ""Rebecca R. Bell"",
    ""George Purser Ritchey, III"",
    ""Steven Bennett Ritchey"",
    ""Claire Weston Bell, Jr."",
    ""Joseph Waskom Bell""
  ]
}";

		private static string CaseParticipantsJson = @"{
  ""$type"": ""System.Collections.Generic.List`1[[TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling]], mscorlib"",
  ""$values"": [
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6fdb6e02-f666-49c5-8e8c-e2fc8c61b3a5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Roscoe"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""db7249b2-9bde-4fce-bd87-1abcc952261b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Erie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Brashears"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""168f5d36-7a32-4a28-b818-48a17e3c5085"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sallie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0d4baea1-e988-4703-a5f2-e3afa15a9f4a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Rachel"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e0940cb1-2481-4647-95ab-e8435eb47b12"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Juanita"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lane"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lacy"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8a62def8-3726-4686-b3f5-7acef2865f29"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Velmon"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Garden"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7b8425db-0eb9-4956-8cc4-bca7dcbdb180"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Percy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4fba79a9-7c36-4940-8444-e03e7d7db398"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""L."",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""C."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2f86cd57-c3a7-46f5-b44a-520ad566fa1a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Frank"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""bff52517-04ac-43f7-86f2-ba72fff0b2b6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charlie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""defcc3ef-852c-4d4f-91d5-42472fe7ec1f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eddie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Joe"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Coleman"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e21f2857-ebf5-4c22-8a1e-7ac9c8a2eeeb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Alberta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lane"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Spillman"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ac8e6f7e-8a80-4293-b24b-bbfc5d202554"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Shirley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Faye"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Spillman"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6b07ab1a-4615-45fc-9a5e-ea83f1ae1a7b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Roberta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4e7d2f43-67f8-4090-98c2-0784a72e2079"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gloria"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""McHenry"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0ba95a85-7f28-4ec8-931b-28c2d2de031e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Milton"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b0c46230-e5e1-4972-82cd-9be2b94a366e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Robert"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9d35043e-fc00-4486-8545-36cd2f80f068"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jennie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""V."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Drayden"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6fe6c7d5-68e2-42dc-9f1f-7538a4b61e22"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ada"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""B."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Fuller"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7ed59703-a206-42e1-b887-69dc176bcea8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jeffrey"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Coleman"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4574c5ad-3acc-4f47-8f37-81bedabb1236"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ethel"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bennett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3c596fbc-7334-4a3a-adb7-b96d23a1079a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Doris"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walton"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""5b43411b-cad7-4a14-bb28-db2146adf5cb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Julia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Webb"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""69fa9fdb-8785-4e67-9455-35867c7ad7ef"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Adam"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7606e3fa-18b7-4a39-ae53-373788136858"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Omery"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""J."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f33b251e-e341-49e3-8a73-73c0dc697902"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Omery"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""J."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9a96ae82-b778-4afb-9dc4-b71b9deaa5ff"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Estella"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tunner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Prade"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4eb4242b-e2aa-4ba5-880f-f85e7d9d2283"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""181a45b4-c5e7-475c-b9d7-ebef141e4606"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Annie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Houston"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""61a18aed-358a-494c-a8be-d5a72c7d8424"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Reginald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Campbell"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""de61ffe7-3e1f-4934-91b6-cb8a7efdd509"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Roosevelt"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6bd51bf0-bae2-41c3-a99c-a3cbbe32fe91"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Erie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Grant"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cadabc29-b77c-4a67-991c-5e187e8791a6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eugene"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Horton"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4c9ff55c-aa52-4385-a156-501ca930cbe7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Pearline"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8cee3d92-e9fd-462c-8f25-86ca0990e848"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""William"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Jennings"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""dff3d600-4928-4bb7-8142-43371c1d5fe1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Betty"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Webb"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7128cefe-d307-4d3b-bf41-d9dce88120ee"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ruth"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Mallory"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9ac3fe20-6e3d-4838-9ef8-3b88625e7a77"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""David"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""74bb18fe-92f2-4f72-9170-59f24453d6d1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sarah"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lee"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""183f6a65-34b9-4dd9-a030-09011aba5359"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Henry"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""91ba088b-bf9b-4b23-a3a6-ea0586fad568"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charlene"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""09a9f9d2-df14-479e-9cab-99d5047b1934"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""William"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""J."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""65c823ee-3643-4ea8-a581-68436d871878"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ann"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6fe4d888-cf2b-4a3d-bd6f-ede5e4ffbdd2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dimmie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6448516a-00b6-408a-b595-47fb821c8a2f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eliza"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""59c969a3-91b1-4d0f-8738-539601af94d1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae Strange"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Mayes"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""96d4c076-d402-4b7f-a3c6-f3520aba0a6a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Henry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""55ca5b73-b736-4719-9ec5-0669526404a6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Calvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""C."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6ca041b3-e697-49b2-ac0b-4865103a4b73"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Pearlie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Beatrice Strange"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Anderson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""20f9c298-1708-4c18-acc0-e010abc7e108"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Leatha"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Ann Anderson"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Hodge"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d6c21168-dee2-4a4b-9912-e27cd670e0ab"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tommie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""T. Strange"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Patterson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""bc9046ce-d4ad-4b90-be56-a9b801c7b502"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7a0c95ba-1b8d-4426-9c84-f6c45656d33e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Annie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""daeb614a-52eb-4fa9-b14e-c1afe89632fe"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Alex"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""12da0c1c-4c71-441a-b772-d9eecb453ea9"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Leola"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""38584011-6f64-415a-b94a-4990a590c3a9"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Larett"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e37155dc-8f42-4190-9701-d32ab91153fd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Booker"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""T."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""58f01b65-b75f-465c-b037-efa21f6597f7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sadie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""B."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""719888af-e9c2-4174-8b32-d9c77836c354"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carl"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""988f2f5f-1d8f-4499-a1f2-8829b6e96cd0"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Erie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lee"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""49c53fea-c070-424e-9015-52dddadfa0bd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Joe"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Clyde"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Richardson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""967f0255-b9d4-447a-9f02-b828377036e2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Delphine"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""19c4145e-c336-454f-87b3-77da8f643308"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""DeMarcus"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ee44350d-7d90-470e-a49c-bcafedbef644"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Arzelle"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Williams"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""5c5b3a5f-5c82-4660-ac54-e6a1ac324600"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""George"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0e00ce7b-deb0-4da9-8b6d-a67880050e92"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charles"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Leon"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cfffec63-52ca-4e1d-8921-b9ac51ab8eb6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ernest"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""F."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""26dea904-d2ed-4ca1-aa01-a892dd239620"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""E."",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""F."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8a254c27-7ab4-4ed9-aa94-6268dc844648"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charlie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Ingram"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""72b78f2e-3aa1-43f9-9a84-d456cc179c9e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""904fffdc-ca82-40e4-97ba-c0e96a993368"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Pauline"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f96076ce-e3f6-44a1-9c53-8b81f871f0fd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Clifford"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9e4462ad-e4da-4702-84ca-c315049354cd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""George"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c43a61cc-1338-4f38-9b06-6e74c4ee52c9"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gillis"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""07d40a9d-3fe9-4ea4-a1c2-5ff63c144d45"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Leon"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f1d020b4-3457-445d-8bb7-d878bd82016b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tanya"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Williams"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a6eeb8f8-f22d-45e4-8804-567e4082352e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Latonya"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bentley"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""804a257e-9674-4083-88b7-9dd47f48760d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Victor"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1ef91ff2-21f3-4fa6-8f08-cab8f4414912"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Andrea"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""McDonald"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""491c3a94-5076-4ca1-acab-19f0e9d3f3f2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tomika"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Osby"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""220f9359-605a-4bfd-b1f3-7a24c5c86e7a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Deterion"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lively"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""33e05b26-9ddc-4d27-bfb1-2cbdcfce5e55"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Shirley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Turner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2fce5ce0-6e97-4ed5-9b9a-9dff85dbad96"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c8f75dc9-8178-4540-834e-4bfdff44936f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ruby"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Annette"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2809c544-cecb-408a-b6ea-0cd8216ba083"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tangela"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Nowell"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Banks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6719cd2f-6f03-47a3-afa0-477845eccb97"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ethel"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Urleen"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0e9ae1e2-5368-4bce-8e52-b37dbfdd6e35"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dora"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Marie"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Cooper"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e4f0b963-c4af-4ebe-a35f-a15cc041dc39"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""William"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Cooper"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""babd0664-fa38-4708-b048-9af12c64c0b8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ulysses"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e563dd13-c4f5-42d2-a2ff-2be5314ddf97"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Bobby"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Jean"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c4793e9a-1c4a-4fa6-ac03-2efca37c9550"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Helen"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Marie Walker"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Forte"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a6912be9-8066-4c20-b7c7-964a253c7d63"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Regina"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""59efc9b5-d1c6-4ec8-9cc6-09e614d384e4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Alonzo"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c6769f07-f2e7-49d4-a534-d6906f618e1f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Calvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7460cdc0-eed2-4b91-b76b-f363ddea6f45"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Burlee"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a61ecab3-37d8-4582-827e-10a5f46dddcf"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Coria"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""79230c78-76b9-4231-9250-0ffc2a2b5c4b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Annie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Jean Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Stephens"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0c6a2f9c-a78c-4c01-8629-13a4a643c3bf"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Maude"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3881c5bb-b5be-4dae-b754-3397bcff216f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Roy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""James"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Davis"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""324d3166-332e-4dcc-bade-5167556f4fba"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Cleveland"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2e5b7040-9735-4033-97a2-8591c6f75026"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Irvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c17968de-2d79-4b80-817d-101aba51e347"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Avie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""69b6567e-6129-4dd5-b3c9-6dce9a384999"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jennie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""V."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choice"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""20208a29-9280-462d-b733-4772248e4fbd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""John"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""H."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7088c15b-0542-4c7c-bef1-dad3733b24bc"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Winston"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cdb705d8-9430-4774-91a8-e8f99dcbd5aa"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Memoria"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""592ebc4c-e04a-4e57-8ef6-2f36177501e2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gueffery"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Winston"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3ca00af8-6426-4ccb-a833-6d756beab125"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Clarice"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Abercrombie"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3d787471-7c5d-4e4e-866c-581e4d7918bf"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Betty"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Joanne"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Anderson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f2bfc975-ed79-4cb9-97f5-611d4c6a1535"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Arthur"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fc515ccc-4b94-4210-a228-386bd24ec6c5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Kinley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""dc04e3cf-2351-462a-9598-a1dc7935bc2c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eula"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""M."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Phillip"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c7b2a637-2cc2-4da3-9790-db88d0f248d1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Winifred"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""374b4d63-86a8-4c4a-b64a-d5294b344a41"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Niclus"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cb0d692f-d2a4-49da-b55a-1026c6f64748"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Glonda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Evette Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Marks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cba1b8b1-775f-48c9-9100-d0cdcd2e95a3"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Kimberly"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Denise Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""James"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1ca029b2-d353-424a-9d94-8c32c0ceabfa"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Arthur"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Keith"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""James"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""637f6e44-26b3-415a-9082-fbadbadfecdd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ladarius"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Vernard"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cc467663-a681-44d9-bc27-7495eb60d6c7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sanswalez"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Denzell"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""03840d68-f8a9-42c6-aa30-4e2908d70fa9"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Berniece"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7da63122-ad8c-4fb8-9b9a-4ce99ec13dce"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Howard"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""92cfa411-5885-4825-97d2-68522b33ed41"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tony"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2179bd70-78d1-4868-a6ae-cd8268d0c8da"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tyrone"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""554520c7-1293-4376-9da3-2824fc8e9634"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""W."",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""5edee716-6a4f-4420-9a2a-4be2c6a11a4a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Harry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""D."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""89801a93-dcee-4bf8-ba6f-a9527bd61e2c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Earl"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""67a32dd0-a5f0-476b-b309-78eb8b9c3949"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Darlene"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Davis"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2b413e4f-c3d2-4e30-9002-552fcf2064f8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Diane"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Phillips"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""95cbf833-9b81-4226-a787-97eab43a8d91"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Kathrine"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Annette Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lang"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1b39faa7-67b6-4f4a-b44e-99693ea66c8e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Hyrtice"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2f29108f-7d5b-4bd9-84e8-24fa2f9afa78"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Hyrtice"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Don"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""68b962ce-cccb-4a02-beaa-4decced48468"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Verbena"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Ruth Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""King"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b1466d0c-1dea-48ce-8c5f-60c316edd0da"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eliza"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Marie"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b3397678-2c96-4eba-a715-db3f0696572e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Juanita"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Ray"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""858f8a76-6b53-4aa9-a405-ef11803db186"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Ray"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1c0d67be-d9e3-4ba9-8957-0e998fbd896c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ruth"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Hazel Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Brooks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7ab435bf-f610-4437-b57f-2dc478b976c4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Deaster"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Brooks"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Prince"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""29250eab-0304-4752-aa7a-c5d043cb92b8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Korenda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Brooks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""69ce6291-cfab-43a4-9e6f-2dd393ca6cbd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Idell"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""644813e8-faf2-437e-8c9f-61268e67629e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ada"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Andrews"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cd1aebfc-e84d-47a4-bcc8-b631490675eb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""W."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9ab5e7ee-f4fb-4905-9a82-8c9bdd241ea4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""John"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fdcb55c6-2eba-4eaa-a766-3d64b5633e5f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jimmy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d66ed070-55d1-465a-b1da-bc83c75ac739"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jimmy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""586b631e-9a11-4701-9764-52b113fedb43"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Shawn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fca78837-1b9d-4ada-9293-b8702eeb5159"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Idell"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""22bce063-bc5a-4e6d-8f50-43df7d2b8148"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""L."",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""C."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4c8fed7e-ff6f-4bcf-9cf2-9e80309271b5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Finley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""144abc86-c19f-4f43-a9e1-76b755aab891"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Newton"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c1564385-460e-43ce-aa0f-defbee6ed834"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Peter"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""bcbc3b12-a6b4-41df-a537-48c58d2e92a8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Mae"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Francis Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Salter"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b4dae272-7941-4635-a154-c8ff417a4948"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Deborah"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""A."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Salter"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""60b557a7-7ff0-45e1-ada4-a720a80e69b7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sherry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lee"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Salter"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""17c26193-a6e7-41c8-8461-e5b727490b81"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Finley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0b304790-f239-462f-9e15-647c33064123"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Robert"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""003845c5-8f81-40e4-8f66-653f6649ba49"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""R."",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""C."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b1f735be-baa6-4a2f-aac2-55bd6f728b9d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Juliaetta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8c2831f2-b89b-4e7b-8793-806eb7ed919c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Walter"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3c30843e-e719-4ce3-ae40-5955e104cf82"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sean"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e3644be8-a4ab-486b-acb4-fd4394e2dc99"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Michael"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""831cae16-355f-4531-af7c-891d7ff1a20a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Katherine"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c9c11d61-7924-421f-93d8-f282ab59c760"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Margie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Marie"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Green"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""90853d69-472a-455c-b64c-a5db43eaaeef"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Johnny"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""A."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b3d06dc6-1137-4a27-a218-8b8a71a2e9ef"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""F. Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Glover"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""932f9bc2-d2d8-4e09-8cd7-1fd6eeb4092c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Columbus"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f0822acc-875d-450c-bfd3-a88c900cdbc3"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""J."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Jackson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2ba95787-fe2a-494b-a458-9cc568506f4d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sammie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Faye"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Blake"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3ed74739-3b19-4e43-8f25-2f5b71d48c17"",
      ""IsIndividual"": false,
      ""OrganizationName"": ""OkTex Oil and Gas, Inc."",
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenNameSpecified"": false,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurnameSpecified"": false,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""936983a9-d5da-4b89-a89c-03b83cd63b28"",
      ""IsIndividual"": false,
      ""OrganizationName"": ""P&A Oil Company"",
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenNameSpecified"": false,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurnameSpecified"": false,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0550b49a-1fb4-4d57-92bd-988ae9302d3f"",
      ""IsIndividual"": false,
      ""OrganizationName"": ""Westchester Assets Company, LTD"",
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenNameSpecified"": false,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurnameSpecified"": false,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b436caeb-972c-42b0-9c3e-65be3cc41140"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dessie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Higgs"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""67d5f45e-8bc8-4af4-bc83-bf5ddeb6a5b4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carrie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Moore"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""20dc6d10-28f6-4298-81c8-ab2978065bf1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dilworth"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f13277ab-1c1f-4c9d-8662-e35365481ae7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lee"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Ardis"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e527582a-0411-4ded-beea-9e355b31b864"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Francis"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Hicks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cd28a3cf-9352-41c8-abb1-3513252c89e1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Mary"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Louise"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Johnson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4d6fa34f-22b9-4e02-a440-3b9853bbfb97"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""431eb127-bad2-4151-8186-82d65b782430"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Larry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a743bff7-be58-4885-8969-c73044221572"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charles"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""019ec649-9750-4b8e-a84c-4e936ac0c9d6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Brenda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Anderson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a0e2a724-819a-4531-80c3-618c42eb85fd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sharon"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9dd068ee-62a7-41d8-84c8-0b7ab66cb832"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Alberta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1680d70c-aa00-40b9-a137-51fd0c9f697a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Marvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Bowers"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""03567b32-473d-40bd-bce7-a3f1b8fd9301"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Henry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""G."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Coleman"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0c26cbe1-673c-4438-9d60-627fa1f5ac39"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Winifred"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Joyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""92d7faee-9a90-4011-80ee-734bb5995c64"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Linda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""60f0b6e7-9ffb-4c14-8064-49727fc6ca89"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Warreen"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Washington"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f8b2f5ca-8068-4599-bfc2-c690d1b51062"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""JoAnn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Graves"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""701f3732-1931-49fa-83ae-0b415fe14a31"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Delois"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Haggerty"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b1467685-a49e-4084-9763-88ce2a0663c7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Roy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""James"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bennett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""55470fb4-c141-4d08-8404-b84a1396111c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""William"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Bennett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""faa6e118-afc3-49a7-80b8-9c0d134d24db"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Richard"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Bennett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""37b41f72-1d35-42a2-b1ca-ce4e5292e06e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Fred"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bennett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4bc3b8cb-cee3-4477-bef7-fc9638e174bc"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Melvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Spillman"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f1ff24ac-9cdd-4cab-82e7-f26464fc9564"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Anthony"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Hill"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e65fe236-a287-44bd-862f-8e1f41ba9b89"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Rachel"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Annette"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Stephen"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""beb22398-11f0-4e29-bc93-2d840c787a0d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gwendolyn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Smoots"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e77a264d-d2c5-4488-9caf-7d385e6a2118"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Doris"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Marie Gordon"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Cherry"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""71f08062-ac3a-4532-9777-c27ed4e8a4da"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Detrice"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Bailey"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2d90ba6e-13d4-4276-a692-e0c08f9f8456"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Mozelle"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Long"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""35abf77f-ac52-46bc-bea6-d5c2dd8d9565"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Albert"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""L."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4a1ed7fe-545e-4af1-ba61-4c96b23e5f8e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Bobby"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""75e0ff36-a1ff-47ae-9990-d2fefb5e1f95"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Robyn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""R."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ed0a86d2-9387-4f24-9bd9-ee9e530e22ce"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Robert"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2b512825-4274-4135-b356-2b81be541525"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tevin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""C."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1322e016-5cad-450d-bf26-a5f31b56af1a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jerry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""W."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""71afb4bd-0ac6-4bb7-bfcf-d731cba292cb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dorothy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tigner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""18d82d2a-42db-4233-8d49-ae9a7ca34db0"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Betty"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Howard"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6d7b3de5-b204-4967-99b9-64c60a4a6667"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Laynetta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Justice"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8fef819c-3a0a-467c-b04a-0d155008a01f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Doris"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Drayden-Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f23327a6-a63c-446a-b723-d6312705141e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lewis"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Jame"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Dryden"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1da67f99-c029-4530-9384-e97c33c4ade2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gloria"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lane"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e93df1b5-3a7c-4b82-86d1-b98a32aac726"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Oleather"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Mitchell"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7cda78b3-1c9f-41ba-9d2f-4a1fa1fe1e0a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Marget"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tyson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9cd0eabc-dd58-4006-b6ef-9f4b6e6b65a5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Leatrice"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Tanner"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Brown"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""dc6e8887-f2de-4e54-a1fc-620403aea9ae"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Vicky"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""71e48fc5-4fc2-4a5f-b079-ebee24218057"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Preston"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""22e20c2b-1404-4aaf-8987-87b539075c81"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Omery"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f5350ad0-b537-4b47-84a2-c779912cfb90"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ronald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Tanner"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cd0154f0-7270-40a1-817f-17875deea372"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ernest"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""afed9c7d-80c1-4802-bba5-aee21ee25c7d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Benjamin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e750ca54-07b4-4b49-a4ec-1c1d21447506"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Diece"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""90c41e2a-d7f7-4a3f-a570-a626a1cbd175"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Cedric"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""bbac9d3d-18c9-4988-9aff-1eeda0599e70"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""William"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""43097820-15db-4d12-83c9-770b90202fc1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lamont"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fec9bf16-14b5-4a7c-9ec7-dfe72ad2773d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Subrena"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c61e12d3-6d15-4b94-a23c-6f2a231a12ea"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Vincent"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Eugene"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Webb"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""92b6b10f-db5c-4060-9222-41235e52349f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jonas"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Larry"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Crawford"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""da4b49c1-2983-499e-bd16-79bc9fe564ca"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gwendolyn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d1fe99f0-9be3-47e7-a5f9-f25e20275aa4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6b433aaf-3b23-42b7-84a5-3baf67b2dbc6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Andrea"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8cae214d-070d-46ad-8982-bfbe67b53f30"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eleasia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""R."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2d159eb8-e07f-4e4a-a3b6-6289bf65422c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Clifton"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""468d718b-ad9a-4ce4-aa0c-b0e9f77769cc"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Timmothy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c8d5a9e0-8283-41df-a162-5caf68e3fcad"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Joyce"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Walker"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Smith"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f601e535-83bf-4db3-96be-25ff9666411c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Edward"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""L."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Smith"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""680eefa0-4458-4b1c-9f21-07589c9bad7b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Debra"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""L."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7152266e-15da-4410-837f-01e56062cbbf"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Linda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""K."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a0d7d94e-3100-4995-b951-c3fe04b6654d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dwayne"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8bbd957b-6a6b-4638-8394-9280283c610f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Cynthia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a050bc15-3254-4430-a2be-9fcdf8a1efd4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Claudia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""A."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Payne"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""37409a7d-f63d-496a-84bc-a103d6a504c3"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gregory"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""N."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7e4b10e4-6110-4121-9e70-3d4ed51a5650"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sandra"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""G."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Powell"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b29080d5-d02e-4c86-9911-0380699f63eb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Betty"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Louise Anderson"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Washington"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4f4b8aca-470b-41f0-b29e-1d2e07a88d5e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Demetri"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Anderson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""158af54a-8bd0-45ea-b4d3-e1abcbbb6b51"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sheila"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Ann Robey"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bailey"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8160c953-c6d1-4d55-931b-97dc4b9b07ef"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jeffery"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ac844c21-c2b5-4cfd-a433-3c6a3ce7a30c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Michael"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a1246060-d770-4507-a7a1-f61434cc33cb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Darrell"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Wayne"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""59d28520-653f-4b06-b0ab-60b960fea665"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Stacy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Minter"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2d78973e-e26c-4069-ab7b-1737ac9b6906"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tracy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Williams"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fdbacb06-6def-41c5-824d-269c2faeba9d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Anthony"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""34482e56-96fb-469a-ba92-d04ce47f8dbb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""811daa38-6732-4b6e-bd7f-ca070ebc53f6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Stephanie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Gordon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fa5d2119-e905-4580-a97d-ba6c7453c3e7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Angela"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""da1f608a-e468-4715-b48b-887576d30040"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Nora"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""L."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1d3d9e5d-3a35-4edd-b9c4-d85ae1271446"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ernest"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lee"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Williams"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""90252b56-5e91-4cda-ab4c-8d6cd474a9dd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Mary"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Ann Joshua"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Thompson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f3f640b6-9e99-44a2-aa77-4d132a88c0c6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""George"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""491b4c80-673f-4b4a-a6fd-0b82a54663df"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lonzetta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Williams"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Hill"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3f585fd0-a122-4c41-b27c-496bbf09b325"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sandra"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Jean Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Adams"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""58043c05-b9aa-4c8a-ae01-015525b8d54c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Brenda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Joyce Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Reece"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d8f06629-5221-4928-b6a5-040bfd47640e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""George"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6f1a0931-203e-4e6b-b971-2a23d59d5066"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charles"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Leon"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""863e8772-4650-47fa-b706-ba6b94effaed"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Kynishia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Renee"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ef278669-e217-4f29-ab16-54a29b09da76"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Brian"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Christian"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""834fb53a-296d-4dfa-8392-6ee47a7f5dbe"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Beverly"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Renee Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Hall"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""35193a91-5b02-40a8-ac25-4e80cea97747"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Larry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""D."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""04404050-c071-4057-aba3-bc2e7c1af647"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sandra"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Denise Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Cullens"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3f5662c9-5403-4944-be12-7c37c5ef91c5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Reginald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Eugene"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ea8ff470-1130-49bb-b8dd-8a9cc77702aa"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Yolanda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Kay Daniels"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Roberts"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""92321ffc-51a5-4d33-be13-a3ffc8d57d92"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Marion"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Everett"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Sanders"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7f96b8e2-1c99-4ea4-82c6-545acecbece6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carolyn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Everett"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Noland"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""954d0333-c0a8-425d-a22d-f052087f0ae0"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Freddie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Lee"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""01f5da20-7afb-42e9-b1ef-b21f8c0278de"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eugene"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e9be3672-d85e-4da9-82b3-9a839f349623"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jahrule"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e4d66e92-c1ae-476b-ae15-d0f67c916d7f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Zepora"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""97428084-be5e-46c8-a309-230991b9acf0"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""DeJuan"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Everett"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7d2d2f2d-aed7-477a-8186-32df4c70b768"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Demonia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Box"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0828122b-f1e7-49cc-8f97-03d15f1d03eb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Leona"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Long"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fe3730ef-bee1-4dd5-99ab-e4746528aa5e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""John"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""71d91c01-3812-4ce9-bf2e-44b4802a87ae"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""49b2b374-1f7f-4313-9a99-0d6c8ca56fbe"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jerry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d4ca23b4-cc95-4759-bdb4-167ea37a3f1a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Larry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""aca089c2-606c-4077-abb5-e64debe0c38d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Mabel"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8820eae2-a7a2-44fd-ba6a-c0aec2c86a6e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Dora"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Williams"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9d5e582f-bdbe-44c0-a8a3-bfe5415b067b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Louise"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Garth"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d3e40d9f-8e8c-480f-8ac4-c190504026be"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Diane"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Torrence"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1a145a2a-70f0-471b-9b94-adb9b5a16e8a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Johnnie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Mae Nowell"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bounds"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""18dcc0ea-a7b6-4164-9840-c0494162e1af"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jermaine"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Askew"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fe3aa2fe-cf5e-47f4-9189-b2ebe3611242"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Bryan"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e78bfce5-9ce8-423d-b85d-17ad9b0f4079"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Artavious"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Brown"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b1fd7540-2b9c-41e6-a6fe-011f67b84174"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Devontae"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Pierson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""10a3556b-6a86-4a23-825e-55251fd9fb20"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Botynna"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""81fbb6dc-d5e2-4dc7-978e-31a16fdadd11"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Arquisha"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Brown"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2a3c0031-ea96-41e6-8670-7a0b52dc93a0"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Fredrick"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Cooper"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""228a51b2-3225-4955-933e-f5423aa20d1d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Reginald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Cooper"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""659cea6a-6db6-4613-ab49-2621e49f66bf"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Yolanda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Cooper"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""904a62c9-59fa-4695-97b7-cf5bcead2ad2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Kathleen"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Batts"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""0f44321a-5f88-4ef0-a7a0-884b33c1a340"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gail"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""L."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d67cffc1-8a33-4fca-b54f-33ed6b1c3bdf"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charline"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Starks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""37eda436-2bbf-4bdb-b9f5-ec749338ba03"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Reginald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""L."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""04654841-a8cc-4661-a070-2f0adc020505"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Marvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Earl"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a571e80b-49ee-4d9c-a1b2-2d2de5424905"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Kenneth"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e476bb0e-0974-4448-8fe6-789a2404456c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Byran"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""991e86cc-0ff7-4e2c-8572-8500cb441aeb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Donald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fb955898-a353-49c9-9254-7477791c0358"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lee"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""421be7d5-f842-4da6-8b44-df14f0e1cdba"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Timothy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Walker"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a372ca1f-d78a-4750-868f-6395cb8bc336"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Howard"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Daniels"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""73dff45f-45d2-4ef9-bd19-c5af10ca7015"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carolyn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Sue"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Frazier"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ce7d6c29-6ba6-4194-a6d7-9cb593779d5e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tommy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""46cf6bcb-a43b-4a93-b94c-29349955b153"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Gloria"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Stauts"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""30780a75-02d6-4b08-b432-163fb35c595c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Arthur"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ccf62daf-23e1-44a0-97f3-309f8717c318"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eddie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""James"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9828ac32-db49-4703-b5ac-164a7fbd9770"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charlie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""bec7572f-e117-42e2-a8af-d34697e315d7"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""James"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Earl"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""32636cc2-8f17-4cf6-a031-3bf787404c71"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ladelsha"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Marlsha"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""95a1d2f8-e46d-49a1-8cf4-d23d382cadeb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sandra"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""38efa08e-53c3-45bc-b989-3b062170ef16"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Eugene"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Hay"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d1aa86a3-73e3-4a92-b427-e29da3f883a6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Tony"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""546cdce6-01d9-4f7b-97e3-eee45123f5eb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Monique"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4553a2ab-88d8-41e1-8fdd-f845a7977565"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ramon"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""063f6f43-88e0-4e10-aeea-b496ac9a4a33"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Trent"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""cd38d537-b4ca-40dc-aa57-1a5d20b797c4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Winston"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Earnest"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d0d846c4-b191-40e4-b93a-fab34c765ad0"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Earl"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7b10eed1-d7f6-4842-b540-2a836139b0e1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Pearl Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Smith"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7588cb9a-b78f-45a7-ab94-c091ac4383c9"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Regina"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""McLoed"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ec8a4c73-5fd4-410f-ad30-7abe3f18f263"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Safiya"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Neal"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""fc74b811-8e42-46c6-950a-aa2b5ba1c15e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sareel"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Neal"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d827e313-357d-4150-806e-f0099e89eb99"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lanetta"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Davis"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c788d867-e9a1-4b14-9c56-7af0a36deec5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Calvin"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""1e4eeca5-4a64-47fa-a71f-fa8f4d772192"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Lovevelle"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lang"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8b4131e0-aa17-48b9-9497-791d9a3f13bd"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Enja"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Lang"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d1a7f2ad-10a5-483f-8c7c-67964eefc562"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Zim"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Jackson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""97903b88-ff67-4a5e-a6ca-1ddc259e2691"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sim"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Jackson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c90103d5-28f7-44f8-821d-670614a9e5f5"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Fredrick"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Burton"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""92a55285-3f99-439d-a0dc-d209ee3fc35e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Belenthia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Epps"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""22b2338e-8182-4390-9194-5410183f9f9b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Verbenia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Cobbs"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b754bf37-8465-4052-8444-37943d3c014f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jewerlanda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Greer"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""2896dace-148d-4382-ad64-7fa95a413c0c"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Quovadis"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""D."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""King"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a66b1929-5749-438f-8989-281f1a796f1b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Clint"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""B."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""King"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8ee4888e-5065-4a39-a449-08d65e9092e4"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Raymond"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""B."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""38ff05d6-35f8-45be-a95c-62c2509a1ed1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carolyn"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Ray"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""f06c3223-c8cb-4fa7-a403-057e7d7f445e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Anthony"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Ray"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""556f7f87-6332-48db-9691-0374b800fe47"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Antoinette"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Ray"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9018a0f2-5b03-47e5-a049-b7953ac6b806"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Raymond"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Raynard"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""43a6da69-b540-4b83-b80c-946d16b7e5e8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Herbert"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""32bcf972-4499-441b-9f2a-0a412e1388fb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Floyd"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""bef2fbcd-4af3-4fe6-ab4f-b93a8add1043"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sharlene"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7dce61bf-2b43-47ca-b235-d31c335bbfee"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Helen"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Choyce Powell"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Dixon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c3fad19b-4c7c-4bbc-893b-3b245a032835"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ray"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""N."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Brooks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c06df331-0a6a-484b-8544-a5c131f95429"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Brenda"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Brooks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""11f166a4-aae7-4990-9140-afe5d4a8e0bc"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Donna"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""J."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Brooks"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a65f5159-e6f1-4891-b413-84024f74c70b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carlos"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Carley"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""dd2b3cef-9ddc-4036-a48a-a538a9b56c42"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Shirley"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Andrews"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Lee"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6242c007-d78d-43b1-949d-0d877c353d42"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ada"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Shorter"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""ec2a6fb0-b105-43f4-91e1-008d8964dc21"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Peggy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Silmon"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""24668265-127e-4932-9854-dde3286dfd91"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sandy"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Delaine"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""5747f5ea-6d4a-42cb-97d8-e3e81c93fac6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Carol"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b31e8427-1e08-4467-bd97-29b73d450c9f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Larry"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""E."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""a3494d96-1034-41fc-985d-d46d48d59d64"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Darrie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""W."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3ea05b87-4a45-4fbf-b0b5-4040437a35ca"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sandra"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Kay Choyce"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Latimer"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""48700cab-f451-49fb-82a0-2b97bcbc5201"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Reginald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""G."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""81a753bd-97fa-4d09-b46a-48662e86f164"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Nelson"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""R."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""b292f505-9ef8-40db-ba34-4a031f68403d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Ronald"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Scovil"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""3b0c3d7b-3f05-4239-8436-6d93e0bdc942"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Johnathan"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Finley"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""c79414c0-1f2e-4e8f-b4d1-3b3d74b411eb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""David"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""R."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Choyce"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""983111c4-a187-4ba3-8aab-7539f105d9cb"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Armando"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""21d44804-8566-4335-a154-cd278b5576d8"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Hugh"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""9c87588e-14e8-4077-a171-de06674a017b"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Sikeyaa"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""70f30c49-f53c-4565-959a-cb85ae1d55d2"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Russia"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""d8f7180d-b782-49a2-8de6-0881c5a3c244"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Charles"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""86c6bc8a-6312-447f-a796-c9b9351f870a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Betty"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""7a37d351-7b6d-49d6-83fa-91bc2e65f0ea"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Michele"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""20ccf322-6dea-446a-8a63-290e5236fde6"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Janet"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Robinson"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""e6de9e6d-d90b-4cc6-9ae3-5c242147e421"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Jennifer"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Jones"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4a423912-cec1-4946-afac-c98682fb175d"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Willie"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Hill"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Evans"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""88276878-9aae-4162-8153-6306f4e728da"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Elik"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleNameSpecified"": false,
      ""PersonSurname"": ""Strange"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""074c33b4-c939-4631-841c-c9c3909239b1"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Rebecca"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""R."",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bell"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""96a34c0d-03ac-450b-a29e-e425475dca08"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""George"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Purser"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Ritchey"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""6bef7738-c5e0-459c-8d1c-436f326ff37f"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Steven"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Bennett"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Ritchey"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""8340b30a-b890-4557-a66c-8ea3696abd1e"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Claire"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Weston"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bell"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    },
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.CaseParticipant, TexasCourtFiling"",
      ""Guid"": ""4e5bc1d0-80fe-49d1-991e-c1bc0516714a"",
      ""IsIndividual"": true,
      ""OrganizationName"": null,
      ""PersonEmail"": null,
      ""PersonFullNameSpecified"": false,
      ""PersonGivenName"": ""Joseph"",
      ""PersonGivenNameSpecified"": true,
      ""PersonMiddleName"": ""Waskom"",
      ""PersonMiddleNameSpecified"": true,
      ""PersonSurname"": ""Bell"",
      ""PersonSurnameSpecified"": true,
      ""RoleCode"": ""3387"",
      ""Elapsed"": ""00:00:17.9239146""
    }
  ]
}";

		private static string LawOfficerEfileModelsJson = @"{
  ""$type"": ""System.Collections.Generic.List`1[[SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core]], mscorlib"",
  ""$values"": [
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""K.R. \""Kenny\"" Lemons, Jr."",
      ""Inactive"": false,
      ""CountyName"": ""Clay"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Wayne McCutchen"",
      ""Inactive"": false,
      ""CountyName"": ""Coke"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jorge De La Cruz"",
      ""Inactive"": false,
      ""CountyName"": ""Cochran"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kent Riley"",
      ""Inactive"": false,
      ""CountyName"": ""Collingsworth"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Les Cogdill"",
      ""Inactive"": false,
      ""CountyName"": ""Coleman"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""R.H. \""Curley\"" Wied III"",
      ""Inactive"": false,
      ""CountyName"": ""Colorado"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Reynolds"",
      ""Inactive"": false,
      ""CountyName"": ""Comal"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jim Skinner"",
      ""Inactive"": false,
      ""CountyName"": ""Collin"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Miguel A. Rodriguez"",
      ""Inactive"": false,
      ""CountyName"": ""La Salle"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Chris Pounds"",
      ""Inactive"": false,
      ""CountyName"": ""Comanche"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gary  Maddox"",
      ""Inactive"": false,
      ""CountyName"": ""Lamb"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jesus \""Jess\"" G. Ramos"",
      ""Inactive"": false,
      ""CountyName"": ""Lampasas"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""A.J. \""Andy\"" Louderback"",
      ""Inactive"": false,
      ""CountyName"": ""Jackson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Scott Cass"",
      ""Inactive"": false,
      ""CountyName"": ""Lamar"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dale Schaper"",
      ""Inactive"": false,
      ""CountyName"": ""Grimes"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Bryant"",
      ""Inactive"": false,
      ""CountyName"": ""Yoakum"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ramon Salinas III"",
      ""Inactive"": false,
      ""CountyName"": ""Kenedy"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Alan Rosen"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Wes Male"",
      ""Inactive"": false,
      ""CountyName"": ""Grimes"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Blake Jarvis"",
      ""Inactive"": false,
      ""CountyName"": ""Grimes"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Christopher E. Diaz"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Sherman Eagleton"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Herman"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Phil Sandlin"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Silva R. Trevino"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David  Peterson"",
      ""Inactive"": false,
      ""CountyName"": ""Hays"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""May Walker"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ted Heap"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael Torres"",
      ""Inactive"": false,
      ""CountyName"": ""Hays"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""John Ellen"",
      ""Inactive"": false,
      ""CountyName"": ""Hays"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ron  Hood"",
      ""Inactive"": false,
      ""CountyName"": ""Hays"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ray Helm"",
      ""Inactive"": false,
      ""CountyName"": ""Hays"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert Adams"",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jevonne Pollard"",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Christopher Lynn Bates"",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dana Baker, Sr."",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Eddie J. Collins"",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bryan Werner"",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Chris Pounds"",
      ""Inactive"": false,
      ""CountyName"": ""Comanche"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Edward Wright"",
      ""Inactive"": false,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tracey Gulley"",
      ""Inactive"": false,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ben  Adamcik"",
      ""Inactive"": false,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Johnny Hammons"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bill Gipson, II"",
      ""Inactive"": false,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael Orozco"",
      ""Inactive"": false,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael Truitt"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jerry  Raburn"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""W.R. Flores"",
      ""Inactive"": false,
      ""CountyName"": ""Anderson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Carlos Montalvo"",
      ""Inactive"": false,
      ""CountyName"": ""Hardin"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tim Burch"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Richard Bachus"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Doug Boydston"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Troy Henderson"",
      ""Inactive"": false,
      ""CountyName"": ""Brown"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Roy Parrack"",
      ""Inactive"": false,
      ""CountyName"": ""Brown"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""James Weathers"",
      ""Inactive"": false,
      ""CountyName"": ""Madison"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Charles Turner"",
      ""Inactive"": false,
      ""CountyName"": ""Madison"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael Isbell"",
      ""Inactive"": false,
      ""CountyName"": ""Brown"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert Mullins"",
      ""Inactive"": false,
      ""CountyName"": ""Brown"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Delton Thrasher"",
      ""Inactive"": false,
      ""CountyName"": ""Hood"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""DeWayne  Bush"",
      ""Inactive"": false,
      ""CountyName"": ""Taylor"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""JP Tuck"",
      ""Inactive"": false,
      ""CountyName"": ""Taylor"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Timothy Click"",
      ""Inactive"": false,
      ""CountyName"": ""Terry"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dog Wigington"",
      ""Inactive"": false,
      ""CountyName"": ""Throckmorton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dwight  Kinney"",
      ""Inactive"": false,
      ""CountyName"": ""Taylor"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tim Ingram"",
      ""Inactive"": false,
      ""CountyName"": ""Titus"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bryan Weatherford"",
      ""Inactive"": false,
      ""CountyName"": ""Tyler"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Woody Wallace"",
      ""Inactive"": false,
      ""CountyName"": ""Trinity"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Greg Hamilton"",
      ""Inactive"": false,
      ""CountyName"": ""Travis"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Jones"",
      ""Inactive"": false,
      ""CountyName"": ""Tom Green"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry Webb"",
      ""Inactive"": false,
      ""CountyName"": ""Upshur"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dan W. Brown"",
      ""Inactive"": false,
      ""CountyName"": ""Upton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ruben Nolasco"",
      ""Inactive"": false,
      ""CountyName"": ""Uvalde"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dale Corbett"",
      ""Inactive"": false,
      ""CountyName"": ""Van Zandt"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Clint McRae"",
      ""Inactive"": false,
      ""CountyName"": ""Walker"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Justin Marr"",
      ""Inactive"": false,
      ""CountyName"": ""Victoria"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Joe Frank Martinez"",
      ""Inactive"": false,
      ""CountyName"": ""Val Verde"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mikel Strickland"",
      ""Inactive"": false,
      ""CountyName"": ""Ward"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Otto H. Hanak"",
      ""Inactive"": false,
      ""CountyName"": ""Washington"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Martin Cuellar"",
      ""Inactive"": false,
      ""CountyName"": ""Webb"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Troy Guidry"",
      ""Inactive"": false,
      ""CountyName"": ""Waller"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Shannon Srubar"",
      ""Inactive"": false,
      ""CountyName"": ""Wharton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bill Price"",
      ""Inactive"": false,
      ""CountyName"": ""Wilbarger"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Duke"",
      ""Inactive"": false,
      ""CountyName"": ""Wichita"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Wes Crites"",
      ""Inactive"": false,
      ""CountyName"": ""Wheeler"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jim Stewart"",
      ""Inactive"": false,
      ""CountyName"": ""Wilson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry G. Spence"",
      ""Inactive"": false,
      ""CountyName"": ""Willacy"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike Gleason"",
      ""Inactive"": false,
      ""CountyName"": ""Williamson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Darin Mitchell"",
      ""Inactive"": false,
      ""CountyName"": ""Winkler"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Thomas Castloo"",
      ""Inactive"": false,
      ""CountyName"": ""Wood"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Eusevio E. Salinas Jr."",
      ""Inactive"": false,
      ""CountyName"": ""Zavala"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Alonso M. Lopez"",
      ""Inactive"": false,
      ""CountyName"": ""Zapata"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Patrick Fisher"",
      ""Inactive"": false,
      ""CountyName"": ""Blanco"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""No name entered."",
      ""Inactive"": true,
      ""CountyName"": ""Bexar"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Travis Babcock"",
      ""Inactive"": false,
      ""CountyName"": ""Young"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Lane Akin"",
      ""Inactive"": false,
      ""CountyName"": ""Wise"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Greg Stansell"",
      ""Inactive"": false,
      ""CountyName"": ""Borden"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mickey Chance"",
      ""Inactive"": false,
      ""CountyName"": ""Williamson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jeff Anderson"",
      ""Inactive"": false,
      ""CountyName"": ""Williamson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Matthew Lindemann"",
      ""Inactive"": false,
      ""CountyName"": ""Williamson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""John Johnson"",
      ""Inactive"": false,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Philip Cash"",
      ""Inactive"": false,
      ""CountyName"": ""Montgomery"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Paul Leal"",
      ""Inactive"": false,
      ""CountyName"": ""Williamson"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dana  Miller"",
      ""Inactive"": false,
      ""CountyName"": ""Roberts"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Constable Pct #6"",
      ""Inactive"": true,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Walt Strickland"",
      ""Inactive"": false,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gene DeForest"",
      ""Inactive"": false,
      ""CountyName"": ""Montgomery"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Raul \""Pinky\"" Gonzales"",
      ""Inactive"": false,
      ""CountyName"": ""Refugio"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dale Clark"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David A. Maler"",
      ""Inactive"": false,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Freddie  Cantu"",
      ""Inactive"": true,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""John W. Johnson"",
      ""Inactive"": true,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Freddie Cantu"",
      ""Inactive"": false,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Stan Hickey"",
      ""Inactive"": false,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ryan Gable"",
      ""Inactive"": false,
      ""CountyName"": ""Montgomery"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Christopher Jones"",
      ""Inactive"": false,
      ""CountyName"": ""Montgomery"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""TEst"",
      ""Inactive"": true,
      ""CountyName"": ""Navarro"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rowdy Hayden"",
      ""Inactive"": false,
      ""CountyName"": ""Montgomery"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Chad Miller"",
      ""Inactive"": false,
      ""CountyName"": ""Concho"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Terry Gilbert"",
      ""Inactive"": false,
      ""CountyName"": ""Cooke"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Scott Williams"",
      ""Inactive"": false,
      ""CountyName"": ""Coryell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Andrew Aguilar"",
      ""Inactive"": false,
      ""CountyName"": ""Crane"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Box"",
      ""Inactive"": false,
      ""CountyName"": ""Cottle"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert \""Bob\"" Rodriguez"",
      ""Inactive"": false,
      ""CountyName"": ""Crockett"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ethan Villanueva"",
      ""Inactive"": false,
      ""CountyName"": ""Crosby"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Oscar  Carillo"",
      ""Inactive"": false,
      ""CountyName"": ""Culberson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Shane Stevenson"",
      ""Inactive"": false,
      ""CountyName"": ""Dallam"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Lupe Valdez"",
      ""Inactive"": false,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Matt Hogg"",
      ""Inactive"": false,
      ""CountyName"": ""Dawson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rusty Stewart"",
      ""Inactive"": false,
      ""CountyName"": ""Andrews"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""J. Dale Butler"",
      ""Inactive"": false,
      ""CountyName"": ""Deaf Smith"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Greg Sanches"",
      ""Inactive"": false,
      ""CountyName"": ""Angelina"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ricky Smith"",
      ""Inactive"": false,
      ""CountyName"": ""Delta"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tracy Murphree"",
      ""Inactive"": false,
      ""CountyName"": ""Denton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Staci Williams Beesinger"",
      ""Inactive"": false,
      ""CountyName"": ""Archer"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""William Mills"",
      ""Inactive"": false,
      ""CountyName"": ""Aransas"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Fleta Barnett"",
      ""Inactive"": false,
      ""CountyName"": ""Armstrong"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Soward"",
      ""Inactive"": false,
      ""CountyName"": ""Atascosa"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dan Butts"",
      ""Inactive"": false,
      ""CountyName"": ""Bandera"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Richard Wills"",
      ""Inactive"": false,
      ""CountyName"": ""Bailey"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jack W. Brandes"",
      ""Inactive"": false,
      ""CountyName"": ""Austin"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Alden E. Southmayd, III"",
      ""Inactive"": false,
      ""CountyName"": ""Bee"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Maurice Cook"",
      ""Inactive"": false,
      ""CountyName"": ""Bastrop"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Eddy Lange"",
      ""Inactive"": false,
      ""CountyName"": ""Bell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jason Zeissel"",
      ""Inactive"": false,
      ""CountyName"": ""Baylor"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Javier Salazar"",
      ""Inactive"": false,
      ""CountyName"": ""Bexar"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Don Jackson"",
      ""Inactive"": false,
      ""CountyName"": ""Blanco"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Anthony Lee Malott"",
      ""Inactive"": false,
      ""CountyName"": ""Bosque"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jeff Neal"",
      ""Inactive"": false,
      ""CountyName"": ""Bowie"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Christopher C. Kirk"",
      ""Inactive"": false,
      ""CountyName"": ""Brazos"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ronny  Dodson"",
      ""Inactive"": false,
      ""CountyName"": ""Brewster"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Benny Allison"",
      ""Inactive"": false,
      ""CountyName"": ""Borden"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Charles S. Wagner"",
      ""Inactive"": false,
      ""CountyName"": ""Brazoria"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Urbino \""Benny\"" Martinez"",
      ""Inactive"": false,
      ""CountyName"": ""Brooks"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Calvin Boyd"",
      ""Inactive"": false,
      ""CountyName"": ""Burnet"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Garrett Davis"",
      ""Inactive"": false,
      ""CountyName"": ""Briscoe"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Daniel C. Law"",
      ""Inactive"": false,
      ""CountyName"": ""Caldwell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Thomas Norsworthy"",
      ""Inactive"": false,
      ""CountyName"": ""Burleson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Vance Hill"",
      ""Inactive"": false,
      ""CountyName"": ""Brown"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bobbie Vickery"",
      ""Inactive"": false,
      ""CountyName"": ""Calhoun"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Salvador Rivera"",
      ""Inactive"": false,
      ""CountyName"": ""Castro"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Alan D. McCandless"",
      ""Inactive"": false,
      ""CountyName"": ""Camp"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Omar  Lucio"",
      ""Inactive"": false,
      ""CountyName"": ""Cameron"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry Rowe"",
      ""Inactive"": false,
      ""CountyName"": ""Cass"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Loren Brand"",
      ""Inactive"": false,
      ""CountyName"": ""Carson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Matthew L. Coates"",
      ""Inactive"": false,
      ""CountyName"": ""Erath"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Eric Pechacek"",
      ""Inactive"": false,
      ""CountyName"": ""Callahan"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Johnson"",
      ""Inactive"": false,
      ""CountyName"": ""Fannin"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ricky Scaman"",
      ""Inactive"": false,
      ""CountyName"": ""Falls"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Keith Korenek"",
      ""Inactive"": false,
      ""CountyName"": ""Fayette"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike Brown"",
      ""Inactive"": false,
      ""CountyName"": ""Foard"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Allan Arnwine"",
      ""Inactive"": false,
      ""CountyName"": ""Fisher"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Paul  Raissez"",
      ""Inactive"": false,
      ""CountyName"": ""Floyd"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ricky Jones"",
      ""Inactive"": false,
      ""CountyName"": ""Franklin"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jeremy Shipley"",
      ""Inactive"": false,
      ""CountyName"": ""Freestone"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Albert De Leon"",
      ""Inactive"": false,
      ""CountyName"": ""Frio"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Eric Fagan"",
      ""Inactive"": false,
      ""CountyName"": ""Fort Bend"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Henry Trochesset"",
      ""Inactive"": false,
      ""CountyName"": ""Galveston"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Keith Burnett"",
      ""Inactive"": false,
      ""CountyName"": ""Glasscock"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ronny Pipkin"",
      ""Inactive"": false,
      ""CountyName"": ""Gaines"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Terry Morgan"",
      ""Inactive"": false,
      ""CountyName"": ""Garza"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Matt Atkinson"",
      ""Inactive"": false,
      ""CountyName"": ""Gonzales"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Buddy Mills"",
      ""Inactive"": false,
      ""CountyName"": ""Gillespie"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kirby Brumby"",
      ""Inactive"": false,
      ""CountyName"": ""Goliad"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael Ryan"",
      ""Inactive"": false,
      ""CountyName"": ""Gray"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Don  Sowell"",
      ""Inactive"": false,
      ""CountyName"": ""Grimes"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""J. Keith Gary"",
      ""Inactive"": false,
      ""CountyName"": ""Grayson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Maxey  Cerliano"",
      ""Inactive"": false,
      ""CountyName"": ""Gregg"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert Mahaffee"",
      ""Inactive"": false,
      ""CountyName"": ""Hansford"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Justin Caraway"",
      ""Inactive"": false,
      ""CountyName"": ""Hamilton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Cochran"",
      ""Inactive"": false,
      ""CountyName"": ""Hale"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Arnold  Zwicke"",
      ""Inactive"": false,
      ""CountyName"": ""Guadalupe"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Davis"",
      ""Inactive"": false,
      ""CountyName"": ""Hardin"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Patrick Laughery"",
      ""Inactive"": false,
      ""CountyName"": ""Hardeman"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Thomas Heck"",
      ""Inactive"": false,
      ""CountyName"": ""Hall"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ed Gonzalez"",
      ""Inactive"": false,
      ""CountyName"": ""Harris"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brandon J. Fletcher"",
      ""Inactive"": false,
      ""CountyName"": ""Harrison"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Franky  Scott"",
      ""Inactive"": false,
      ""CountyName"": ""Hartley"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Winston Stephens"",
      ""Inactive"": false,
      ""CountyName"": ""Haskell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gary  Cutler"",
      ""Inactive"": false,
      ""CountyName"": ""Hays"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Nathan Lewis"",
      ""Inactive"": false,
      ""CountyName"": ""Hemphill"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Botie Hillhouse"",
      ""Inactive"": false,
      ""CountyName"": ""Henderson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""J. E. \""Eddie\"" Guera"",
      ""Inactive"": false,
      ""CountyName"": ""Hidalgo"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rodney B. Watson"",
      ""Inactive"": false,
      ""CountyName"": ""Hill"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ray Scifres"",
      ""Inactive"": false,
      ""CountyName"": ""Hockley"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Roger Deeds"",
      ""Inactive"": false,
      ""CountyName"": ""Hood"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Randy Hargrove"",
      ""Inactive"": false,
      ""CountyName"": ""Houston"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Lewis Tatum"",
      ""Inactive"": false,
      ""CountyName"": ""Hopkins"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Stan Parker"",
      ""Inactive"": false,
      ""CountyName"": ""Howard"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kirk Coker"",
      ""Inactive"": false,
      ""CountyName"": ""Hutchinson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Thomas Spurlock"",
      ""Inactive"": false,
      ""CountyName"": ""Jack"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Arvin  West"",
      ""Inactive"": false,
      ""CountyName"": ""Hudspeth"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Randy Meeks"",
      ""Inactive"": false,
      ""CountyName"": ""Hunt"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""W.A. Estes"",
      ""Inactive"": false,
      ""CountyName"": ""Irion"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mitchell Newman"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Zena Stephens"",
      ""Inactive"": false,
      ""CountyName"": ""Jefferson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Daniel J Bueno"",
      ""Inactive"": false,
      ""CountyName"": ""Jim Wells"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Erasmo Alarcon Jr."",
      ""Inactive"": false,
      ""CountyName"": ""Jim Hogg"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""William (Bill) Kitts"",
      ""Inactive"": false,
      ""CountyName"": ""Jeff Davis"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Danny Jimenez"",
      ""Inactive"": false,
      ""CountyName"": ""Jones"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Adam King"",
      ""Inactive"": false,
      ""CountyName"": ""Johnson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Al Auxier"",
      ""Inactive"": false,
      ""CountyName"": ""Kendall"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""William Scogin"",
      ""Inactive"": false,
      ""CountyName"": ""Kent"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rusty  Hierholzer"",
      ""Inactive"": false,
      ""CountyName"": ""Kerr"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bryan Beavers"",
      ""Inactive"": false,
      ""CountyName"": ""Kaufman"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Dwayne Villanueva"",
      ""Inactive"": false,
      ""CountyName"": ""Karnes"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike McWhirter"",
      ""Inactive"": false,
      ""CountyName"": ""King"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gerald T. Yezak"",
      ""Inactive"": false,
      ""CountyName"": ""Robertson"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Hilario  Cantu"",
      ""Inactive"": false,
      ""CountyName"": ""Kimble"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Harold  Eavenson"",
      ""Inactive"": false,
      ""CountyName"": ""Rockwall"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tom  Maddox"",
      ""Inactive"": false,
      ""CountyName"": ""Sabine"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jeff Price"",
      ""Inactive"": false,
      ""CountyName"": ""Rusk"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Carl Squyres"",
      ""Inactive"": false,
      ""CountyName"": ""Runnels"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Greg Capers"",
      ""Inactive"": false,
      ""CountyName"": ""San Jacinto"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert Cartwright"",
      ""Inactive"": false,
      ""CountyName"": ""San Augustine"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Oscar Rivera"",
      ""Inactive"": false,
      ""CountyName"": ""San Patricio"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Greg McGregor"",
      ""Inactive"": false,
      ""CountyName"": ""San Saba"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Trey Wilson"",
      ""Inactive"": false,
      ""CountyName"": ""Scurry"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David R. Doran"",
      ""Inactive"": false,
      ""CountyName"": ""Schleicher"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ted Allen"",
      ""Inactive"": false,
      ""CountyName"": ""Sherman"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Edward Miller"",
      ""Inactive"": false,
      ""CountyName"": ""Shackelford"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Willis Blackwell"",
      ""Inactive"": false,
      ""CountyName"": ""Shelby"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Alan West"",
      ""Inactive"": false,
      ""CountyName"": ""Somervell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rene Fuentes"",
      ""Inactive"": false,
      ""CountyName"": ""Starr"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry R. Smith"",
      ""Inactive"": false,
      ""CountyName"": ""Smith"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Oscar Chavez"",
      ""Inactive"": false,
      ""CountyName"": ""Sutton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tim A. Sanders"",
      ""Inactive"": false,
      ""CountyName"": ""Sterling"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kevin Roach"",
      ""Inactive"": false,
      ""CountyName"": ""Stephens"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bill  Mullen"",
      ""Inactive"": false,
      ""CountyName"": ""Stonewall"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bill E. Waybourn"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ricky Bishop"",
      ""Inactive"": false,
      ""CountyName"": ""Taylor"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Carl R. Bowen"",
      ""Inactive"": false,
      ""CountyName"": ""DeWitt"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Terry Braly"",
      ""Inactive"": false,
      ""CountyName"": ""Dickens"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Keith Hughes"",
      ""Inactive"": false,
      ""CountyName"": ""Terrell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Marion Boyd"",
      ""Inactive"": false,
      ""CountyName"": ""Dimmit"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jim McCaslin"",
      ""Inactive"": false,
      ""CountyName"": ""Swisher"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jason Weger"",
      ""Inactive"": false,
      ""CountyName"": ""Eastland"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Pamela Elliott"",
      ""Inactive"": false,
      ""CountyName"": ""Edwards"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Romeo R. Ramirez"",
      ""Inactive"": false,
      ""CountyName"": ""Duval"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike Griffis"",
      ""Inactive"": false,
      ""CountyName"": ""Ector"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Charles \""Butch\"" Blackburn"",
      ""Inactive"": false,
      ""CountyName"": ""Donley"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brad Norman"",
      ""Inactive"": false,
      ""CountyName"": ""Ellis"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Richard Wiles"",
      ""Inactive"": false,
      ""CountyName"": ""El Paso"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""John H. Siegel"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rueben Garcia"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael R. Campbell"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Clint Burgess"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Danny Thomas"",
      ""Inactive"": false,
      ""CountyName"": ""Travis"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Adan Ballesteros"",
      ""Inactive"": false,
      ""CountyName"": ""Travis"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Stacy Suits"",
      ""Inactive"": false,
      ""CountyName"": ""Travis"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""George Morales"",
      ""Inactive"": false,
      ""CountyName"": ""Travis"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Carlos Lopez"",
      ""Inactive"": false,
      ""CountyName"": ""Travis"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gary Smejkal"",
      ""Inactive"": false,
      ""CountyName"": ""Victoria"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brad Koe"",
      ""Inactive"": false,
      ""CountyName"": ""Kinney"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Richard Kirkpatrick"",
      ""Inactive"": false,
      ""CountyName"": ""Kleberg"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Hunter Embesi"",
      ""Inactive"": false,
      ""CountyName"": ""Knox"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Aaron Burleson"",
      ""Inactive"": false,
      ""CountyName"": ""Victoria"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kenneth  Easley"",
      ""Inactive"": false,
      ""CountyName"": ""Victoria"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""James  Calaway"",
      ""Inactive"": false,
      ""CountyName"": ""Victoria"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Darrell Huffman"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Woodruff"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Joe D. \""Jody\"" Johnson"",
      ""Inactive"": false,
      ""CountyName"": ""Tarrant"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Micah C. Harmon"",
      ""Inactive"": false,
      ""CountyName"": ""Lavaca"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rodney W. Meyer"",
      ""Inactive"": false,
      ""CountyName"": ""Lee"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kevin Ellis"",
      ""Inactive"": false,
      ""CountyName"": ""Leon"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bobby Rader"",
      ""Inactive"": false,
      ""CountyName"": ""Liberty"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Murray Agnew"",
      ""Inactive"": false,
      ""CountyName"": ""Limestone"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Bill Blackburn"",
      ""Inactive"": false,
      ""CountyName"": ""Llano"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kenneth Eggleston"",
      ""Inactive"": false,
      ""CountyName"": ""Lipscomb"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry R. Busby"",
      ""Inactive"": false,
      ""CountyName"": ""Live Oak"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Chris H. Busse"",
      ""Inactive"": false,
      ""CountyName"": ""Loving"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kelly Rowe"",
      ""Inactive"": false,
      ""CountyName"": ""Lubbock"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David McKnight"",
      ""Inactive"": false,
      ""CountyName"": ""Marion"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Wanda Mason"",
      ""Inactive"": false,
      ""CountyName"": ""Lynn"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Travis Neeley"",
      ""Inactive"": false,
      ""CountyName"": ""Madison"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Frank D. Osborne"",
      ""Inactive"": false,
      ""CountyName"": ""Matagorda"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Joe Lancaster"",
      ""Inactive"": false,
      ""CountyName"": ""Mason"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brad Ingram"",
      ""Inactive"": false,
      ""CountyName"": ""Martin"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Emmett Shelton"",
      ""Inactive"": false,
      ""CountyName"": ""McMullen"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Tom Schmerber"",
      ""Inactive"": false,
      ""CountyName"": ""Maverick"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry  Lynch"",
      ""Inactive"": false,
      ""CountyName"": ""McLennan"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Matt Andrews"",
      ""Inactive"": false,
      ""CountyName"": ""McCulloch"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Buck Miller"",
      ""Inactive"": false,
      ""CountyName"": ""Menard"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Randy Brown"",
      ""Inactive"": false,
      ""CountyName"": ""Medina"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Patrick Toombs"",
      ""Inactive"": false,
      ""CountyName"": ""Mitchell"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Marshall Thomas"",
      ""Inactive"": false,
      ""CountyName"": ""Montague"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Criner"",
      ""Inactive"": false,
      ""CountyName"": ""Midland"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike Clore"",
      ""Inactive"": false,
      ""CountyName"": ""Milam"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Rand Herderson"",
      ""Inactive"": false,
      ""CountyName"": ""Montgomery"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Clint Hammond"",
      ""Inactive"": false,
      ""CountyName"": ""Mills"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert Fisk"",
      ""Inactive"": false,
      ""CountyName"": ""Motley"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jason Bridges"",
      ""Inactive"": false,
      ""CountyName"": ""Nacogdoches"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jack Martin"",
      ""Inactive"": false,
      ""CountyName"": ""Morris"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Billy Rowles"",
      ""Inactive"": false,
      ""CountyName"": ""Newton"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""J.E. (Bo) DeArmond"",
      ""Inactive"": false,
      ""CountyName"": ""Moore"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Elmer Tanner"",
      ""Inactive"": false,
      ""CountyName"": ""Navarro"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Warren"",
      ""Inactive"": false,
      ""CountyName"": ""Nolan"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brent Warden"",
      ""Inactive"": false,
      ""CountyName"": ""Oldham"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Terry Bouchard"",
      ""Inactive"": false,
      ""CountyName"": ""Ochiltree"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""J.C. Hooper"",
      ""Inactive"": false,
      ""CountyName"": ""Nueces"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Keith Merritt"",
      ""Inactive"": false,
      ""CountyName"": ""Orange"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brett E. McGuire"",
      ""Inactive"": false,
      ""CountyName"": ""Palo Pinto"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kevin Lake"",
      ""Inactive"": false,
      ""CountyName"": ""Panola"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Larry Fowler"",
      ""Inactive"": false,
      ""CountyName"": ""Parker"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Randy  Geries"",
      ""Inactive"": false,
      ""CountyName"": ""Parmer"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Thomas J. Perkins"",
      ""Inactive"": false,
      ""CountyName"": ""Pecos"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Danny C. Dominguez"",
      ""Inactive"": false,
      ""CountyName"": ""Presidio"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brian Thomas"",
      ""Inactive"": false,
      ""CountyName"": ""Potter"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Byron A. Lyons"",
      ""Inactive"": false,
      ""CountyName"": ""Polk"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""David Traylor"",
      ""Inactive"": false,
      ""CountyName"": ""Rains"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jeff N. Garner"",
      ""Inactive"": false,
      ""CountyName"": ""Reagan"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jimmy Caldwell"",
      ""Inactive"": false,
      ""CountyName"": ""Red River"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Nathan T. Johnson"",
      ""Inactive"": false,
      ""CountyName"": ""Real"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Arturo Granado"",
      ""Inactive"": false,
      ""CountyName"": ""Reeves"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brent Dickson"",
      ""Inactive"": false,
      ""CountyName"": ""Cherokee"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Joe W. Richardson"",
      ""Inactive"": false,
      ""CountyName"": ""Randall"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brian Hawthorne"",
      ""Inactive"": false,
      ""CountyName"": ""Chambers"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Michael \""Mike\"" Pigg"",
      ""Inactive"": false,
      ""CountyName"": ""Childress"",
      ""LawOfficerType"": ""Sheriff""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Phyllis  Morrison"",
      ""Inactive"": false,
      ""CountyName"": ""Walker"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Somervell Constable's Office"",
      ""Inactive"": true,
      ""CountyName"": ""Somervell"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Niles Nichols"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Scott Ferguson"",
      ""Inactive"": false,
      ""CountyName"": ""Bosque"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike Reynolds"",
      ""Inactive"": false,
      ""CountyName"": ""Somervell"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jeff Slaton"",
      ""Inactive"": false,
      ""CountyName"": ""Somervell"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Brantin Carr"",
      ""Inactive"": false,
      ""CountyName"": ""Franklin"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ronnie Steubing"",
      ""Inactive"": false,
      ""CountyName"": ""Blanco"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""PCT 4A CONSTABLE"",
      ""Inactive"": true,
      ""CountyName"": ""Dallas"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Constable Pct #1"",
      ""Inactive"": false,
      ""CountyName"": ""Hunt"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Robert Tschirhart"",
      ""Inactive"": false,
      ""CountyName"": ""Medina"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jim Przybylski"",
      ""Inactive"": false,
      ""CountyName"": ""Medina"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Stephen Duffy"",
      ""Inactive"": false,
      ""CountyName"": ""Medina"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Malcolm Watson"",
      ""Inactive"": false,
      ""CountyName"": ""Medina"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kenny Bode"",
      ""Inactive"": false,
      ""CountyName"": ""Gillespie"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ruben C. Tejeda"",
      ""Inactive"": false,
      ""CountyName"": ""Bexar"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Leticia Vazquez"",
      ""Inactive"": false,
      ""CountyName"": ""Bexar"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Vojvodich"",
      ""Inactive"": false,
      ""CountyName"": ""Bexar"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Kathryn Brown"",
      ""Inactive"": false,
      ""CountyName"": ""Bexar"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Johnny Fields"",
      ""Inactive"": false,
      ""CountyName"": ""Uvalde"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Scott T. Smith"",
      ""Inactive"": false,
      ""CountyName"": ""Limestone"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ray Forrester"",
      ""Inactive"": false,
      ""CountyName"": ""Limestone"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Glenn Shoemaker"",
      ""Inactive"": false,
      ""CountyName"": ""Limestone"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mark Roark"",
      ""Inactive"": false,
      ""CountyName"": ""Limestone"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Albert Martinez"",
      ""Inactive"": false,
      ""CountyName"": ""Jim Wells"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jim Long"",
      ""Inactive"": false,
      ""CountyName"": ""Jim Wells"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Frank Davila, Jr."",
      ""Inactive"": false,
      ""CountyName"": ""Jim Wells"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gerald Arismendez"",
      ""Inactive"": false,
      ""CountyName"": ""Jim Wells"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Jimmy Hensarling"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Ronnie Hutchison"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Gene Hawthorne"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Mike Poindexter"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Constable""
    },
    {
      ""$type"": ""SuitSystem.Core.Models.LawOfficerEFileModel, SuitSystem.Core"",
      ""Name"": ""Joe Sterling"",
      ""Inactive"": false,
      ""CountyName"": ""Jasper"",
      ""LawOfficerType"": ""Constable""
    }
  ]
}";


		[TestFixture]
		public class When_asked_to_prepare_a_participant_name_for_case_title
		{
			[Test][Retry(2)]
			public void Given__Bob_SPACE_ISD__should_produce__bob_independent_school_district()
			{
				var result = "BOB ISD".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("bob independent school district");
			}

			[Test][Retry(2)]
			public void Given__Collin_County_Community_College__should_produce__collin_county_college()
			{
				var result = "Collin County Community College".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("collin county college");
			}

			[Test][Retry(2)]
			public void Given__Comptroller_of_Public_Accounts_of_Texas__should_produce__comptroller_of_public_accounts_of_texas()
			{
				var result = "Comptroller of Public Accounts of Texas".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("comptroller of public accounts of texas");
			}

			[Test][Retry(2)]
			public void Given__County_of_Denton_SPACE_SPACE_Texas__should_produce__county_of_denton()
			{
				var result = "County of Denton  Texas".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("county of denton");
			}

			[Test][Retry(2)]
			public void Given__Denton_County_Texas__should_produce__county_of_denton()
			{
				var result = "Denton County Texas".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("county of denton");
			}

			[Test][Retry(2)]
			public void Given__Kilgore_Junior_College__should_produce__kilgore_college()
			{
				var result = "Kilgore Junior College".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("kilgore college");
			}

			[Test][Retry(2)]
			public void Given__Our_Texas_City__should_produce__our_city()
			{
				var result = "Our Texas City".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("our city");
			}

			[Test][Retry(2)]
			public void Given__Texas_City__should_produce__city()
			{
				var result = "Texas City".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("city");
			}

			[Test][Retry(2)]
			public void Given__The_County_of_Denton_COMMA_Texas__should_produce__county_of_denton()
			{
				var result = "The County of Denton, Texas".PrepareParticipantNameForCaseTitle();
				result.ShouldBeEqualTo("county of denton");
			}
		}
	}
}