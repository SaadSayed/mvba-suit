using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.eFileTexas;

using TexasCourtFiling.Domain.eFileTexas;

using Address = SuitSystem.Core.Domain.Address;
using Attorney = SuitSystem.Core.Service.eFileTexas.Model.Attorney;
using Defendant = SuitSystem.Core.Domain.Defendant;
using EFileTexasCase = SuitSystem.Core.Service.eFileTexas.Model.EFileTexasCase;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Tests.Core.Service.eFileTexas
{
	[UsedImplicitly]
	public class CaseToCivilCaseFilingConverterTests
	{
		private const string CountyInitialCoPlaintiffFilingCode = "county_initial_CoPlaintiff";
		private const string CountyInitialDefendantFilingCode = "county_initial_Defendant";
		private const string CountyInitialIntervenorFilingCode = "county_initial_Intervenor";
		private const string CountyInitialPlaintiffFilingCode = "county_initial_Plaintiff";
		private const string CourtSubsequentCoPlaintiffFilingCode = "court_subsequent_CoPlaintiff";
		private const string CourtSubsequentDefendantFilingCode = "court_subsequent_Defendant";
		private const string CourtSubsequentIntervenorFilingCode = "court_subsequent_Intervenor";
		private const string CourtSubsequentPlaintiffFilingCode = "court_subsequent_Plaintiff";

		private static Case CreateCase(bool plaintiffCodeIsConfigured = true, bool intervenorCodeIsConfigured = true, bool defendantCodeIsConfigured = true, bool coPlaintiffCodeIsConfigured = true)
		{
			var @case = new Case();
			@case.IsInitialFiling.ShouldBeTrue();
			@case.SuitType = SuitType.Suit;
			@case.CaseTrackingId = null;

			var filingCounty = new County();
			if (plaintiffCodeIsConfigured)
			{
				filingCounty.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                   {
					                                                   CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                   FilingType = EFileTexasFilingType.Initial,
					                                                   PartyType = SuitCaseEntityType.Plaintiff,
					                                                   Code = CountyInitialPlaintiffFilingCode
				                                                   });
			}
			if (intervenorCodeIsConfigured)
			{
				filingCounty.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                   {
					                                                   CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                   FilingType = EFileTexasFilingType.Initial,
					                                                   PartyType = SuitCaseEntityType.Intervenor,
					                                                   Code = CountyInitialIntervenorFilingCode
				                                                   });
			}
			if (defendantCodeIsConfigured)
			{
				filingCounty.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                   {
					                                                   CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                   FilingType = EFileTexasFilingType.Initial,
					                                                   PartyType = SuitCaseEntityType.Defendant,
					                                                   Code = CountyInitialDefendantFilingCode
				                                                   });
			}
			if (coPlaintiffCodeIsConfigured)
			{
				filingCounty.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                   {
					                                                   CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                   FilingType = EFileTexasFilingType.Initial,
					                                                   PartyType = SuitCaseEntityType.CoPlaintiff,
					                                                   Code = CountyInitialCoPlaintiffFilingCode
				                                                   });
			}
			@case.FilingCounty = filingCounty;

			return @case;
		}

		private static void MakeCaseFiled(Case @case, bool plaintiffCodeIsConfigured = true, bool intervenorCodeIsConfigured = true, bool defendantCodeIsConfigured = true, bool coPlaintiffCodeIsConfigured = true)
		{
			var filingCourt = new StateCourt();
			var filingCounty = @case.FilingCounty;
			// ReSharper disable once PossibleNullReferenceException

			if (plaintiffCodeIsConfigured)
			{
				filingCourt.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                  {
					                                                  County = filingCounty,
					                                                  CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                  FilingType = EFileTexasFilingType.Subsequent,
					                                                  PartyType = SuitCaseEntityType.Plaintiff,
					                                                  Code = CourtSubsequentPlaintiffFilingCode
				                                                  });
			}

			if (intervenorCodeIsConfigured)
			{
				filingCourt.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                  {
					                                                  County = filingCounty,
					                                                  CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                  FilingType = EFileTexasFilingType.Subsequent,
					                                                  PartyType = SuitCaseEntityType.Intervenor,
					                                                  Code = CourtSubsequentIntervenorFilingCode
				                                                  });
			}
			if (defendantCodeIsConfigured)
			{
				filingCourt.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                  {
					                                                  County = filingCounty,
					                                                  CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                  FilingType = EFileTexasFilingType.Subsequent,
					                                                  PartyType = SuitCaseEntityType.Defendant,
					                                                  Code = CourtSubsequentDefendantFilingCode
				                                                  });
			}
			if (coPlaintiffCodeIsConfigured)
			{
				filingCourt.EFileTexasPartyTypeConfigurations.Add(new EFileTexasPartyTypeConfiguration
				                                                  {
					                                                  County = filingCounty,
					                                                  CaseType = EFileTexasConfigurationType.SuitCaseType,
					                                                  FilingType = EFileTexasFilingType.Subsequent,
					                                                  PartyType = SuitCaseEntityType.CoPlaintiff,
					                                                  Code = CourtSubsequentCoPlaintiffFilingCode
				                                                  });
			}
			@case.FilingCourt = filingCourt;
			@case.FileDate = new DateTime(2014, 5, 8);
			@case.CauseNumber = "bar";
			@case.IsInitialFiling.ShouldBeFalse();
		}

		[TestFixture]
		public class When_asked_to_ChopNameAtLastSpaceBefore
		{
			[Test][Retry(2)]
			public void Given_the_input_is_null__should_return_null()
			{
				var chopped = ConvertCaseToCivilCaseFiling.ChopNameAtLastSpaceBefore(null, 10);
				chopped.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_input_is_shorter_than_the_requested_length__should_return_the_input()
			{
				const string input = "the quick brown fox";
				const int max = 50;
				var chopped = ConvertCaseToCivilCaseFiling.ChopNameAtLastSpaceBefore(input, max);
				chopped.ShouldBeEqualTo(input);
			}

			[Test][Retry(2)]
			public void Given_the_input_is_longer_than_the_requested_length_and_has_a_space_within_that_length__should_return_the_input_up_to_the_last_space_below_that_length()
			{
				const string input = "the quick brown fox";
				var max = "the quick brown".Length;
				var chopped = ConvertCaseToCivilCaseFiling.ChopNameAtLastSpaceBefore(input, max);
				chopped.ShouldBeEqualTo("the quick");
			}

			[Test][Retry(2)]
			public void Given_the_input_is_longer_than_the_requested_length_and_has_no_spaces_within_that_length__should_chop_the_input_to_the_requested_length()
			{
				const string input = "thequickbrownfox";
				const int max = 10;
				var chopped = ConvertCaseToCivilCaseFiling.ChopNameAtLastSpaceBefore(input, max);
				chopped.ShouldBeEqualTo(input.Substring(0,10));
			}
		}

		[TestFixture]
		public class When_asked_to_add_CoPlaintiffs : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_CoPlaintiffs_have_been_configured__Should_use_active_CoPlaintiffs_that_are_in_SubsequentFilingParticipants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddCoPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var inactiveCoPlaintiff = @case.CoPlaintiffs.First(x => x.Inactive);
				var activeCoPlaintiff = @case.CoPlaintiffs.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveCoPlaintiff.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeCoPlaintiff.Id
				                                          });

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);

				eFileTexasCase.CoPlaintiffs.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_CoPlaintiffs_have_been_configured_and_the_court_wants_values_capitalized__Should_capitalize_the_coplaintiff_fields()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddCoPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var inactiveCoPlaintiff = @case.CoPlaintiffs.First(x => x.Inactive);
				var activeCoPlaintiff = @case.CoPlaintiffs.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveCoPlaintiff.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeCoPlaintiff.Id
				                                          });

// ReSharper disable once PossibleNullReferenceException
				@case.FilingCounty.CapitalizePartyNamesAndAddressesWhenFiling = true;
				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);

				foreach (var coplaintiff in eFileTexasCase.CoPlaintiffs)
				{
					coplaintiff.OrganizationName.ShouldBeEqualTo(coplaintiff.OrganizationName.ToUpper());
				}
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_CoPlaintiffs_have_not_been_configured__Should_use_none_of_the_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(coPlaintiffCodeIsConfigured:false);
				MakeCaseFiled(@case, coPlaintiffCodeIsConfigured:false);
				AddCoPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var inactiveCoPlaintiff = @case.CoPlaintiffs.First(x => x.Inactive);
				var activeCoPlaintiff = @case.CoPlaintiffs.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveCoPlaintiff.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeCoPlaintiff.Id
				                                          });

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);

				eFileTexasCase.CoPlaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddCoPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				eFileTexasCase.CoPlaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_CoPlaintiffs_have_been_configured__Should_use_all_active_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddCoPlaintiffs(@case);
				@case.CaseTrackingId = null;

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);

				var activeCoPlaintiffs = @case.CoPlaintiffs.Where(x => !x.Inactive).ToList();

				eFileTexasCase.CoPlaintiffs.Count.ShouldBeEqualTo(activeCoPlaintiffs.Count);

				eFileTexasCase.CoPlaintiffs.Count(x => !(x.Attorney is null)).ShouldBeEqualTo(activeCoPlaintiffs.Count);
				eFileTexasCase.CoPlaintiffs.All(x => x.RoleCode == CourtSubsequentCoPlaintiffFilingCode).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_CoPlaintiffs_have_not_been_configured__Should_use_none_of_the_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(coPlaintiffCodeIsConfigured:false);
				MakeCaseFiled(@case, coPlaintiffCodeIsConfigured:false);
				AddCoPlaintiffs(@case);
				@case.CaseTrackingId = null;

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				eFileTexasCase.CoPlaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_does_not_allow_filing_into_non_integrated_cases_there_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = false;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddCoPlaintiffs(@case);

				@case.CaseTrackingId = null;

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				eFileTexasCase.CoPlaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_CoPlaintiffs_have_been_configured__Should_use_all_active_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddCoPlaintiffs(@case);

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				var activeCoPlaintiffs = @case.CoPlaintiffs.Where(x => !x.Inactive).ToList();

				eFileTexasCase.CoPlaintiffs.Count.ShouldBeEqualTo(activeCoPlaintiffs.Count);

				eFileTexasCase.CoPlaintiffs.Count(x => !(x.Attorney is null)).ShouldBeEqualTo(activeCoPlaintiffs.Count);
				eFileTexasCase.CoPlaintiffs.All(x => x.RoleCode == CountyInitialCoPlaintiffFilingCode).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_CoPlaintiffs_have_not_been_configured__Should_use_none_of_the_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(coPlaintiffCodeIsConfigured:false);
				AddCoPlaintiffs(@case);

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				eFileTexasCase.CoPlaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_not_include_inactive_CoPlaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddCoPlaintiffs(@case);
				var toRemove = @case.CoPlaintiffs.Where(x => !x.Inactive).ToList();
				foreach (var coPlaintiff in toRemove)
				{
					@case.Parties.Remove(coPlaintiff);
				}

				ConvertCaseToCivilCaseFiling.AddCoPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				eFileTexasCase.CoPlaintiffs.Any().ShouldBeFalse();
			}

			private static void AddCoPlaintiffs(Case @case)
			{
				@case.Parties.Add(new Party
				                  {
					                  Id = 1,
					                  PartyType = SuitCaseEntityType.CoPlaintiff,
					                  Inactive = true, // can not be a CoPlaintiff
					                  ClientType = ClientType.MvbaClient,
					                  Name = "Bob Jones"
				                  });
				@case.Parties.Add(new Party
				                  {
					                  Id = 2,
					                  PartyType = SuitCaseEntityType.CoPlaintiff,
					                  Inactive = false,
					                  ClientType = ClientType.NonMvbaClient, // can not be the result
					                  Name = "Other Jones"
				                  });
				@case.Parties.Add(new Party
				                  {
					                  Id = 3,
					                  PartyType = SuitCaseEntityType.CoPlaintiff,
					                  Inactive = false,
					                  ClientType = ClientType.MvbaClient,
					                  Name = "Mary Smith"
				                  });
				@case.Parties.Any().ShouldBeTrue("Failed to add the CoPlaintiffs -- no natural keys?");
			}
		}

		[TestFixture]
		public class When_asked_to_add_Defendants : IntegrationTestBase
		{
			private ConvertCaseToCivilCaseFiling _converter;

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Defendants_have_been_configured__Should_use_active_Defendants_that_are_in_SubsequentFilingParticipants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddDefendants(@case);

				@case.CaseTrackingId = "bar";

				var inactiveDefendant = @case.Defendants.First(x => x.Inactive);
				var activeDefendant = @case.Defendants.First(x => !x.Inactive);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveDefendant.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeDefendant.Id
				                                          });

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();

				eFileTexasCase.Defendants.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Defendants_have_been_configured_and_the_court_wants_values_capitalized__Should_capitalize_defendant_names()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();

				MakeCaseFiled(@case);
				AddDefendants(@case);

				@case.CaseTrackingId = "bar";

				var inactiveDefendant = @case.Defendants.First(x => x.Inactive);
				var activeDefendant = @case.Defendants.First(x => !x.Inactive);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveDefendant.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeDefendant.Id
				                                          });

// ReSharper disable once PossibleNullReferenceException
				@case.FilingCounty.CapitalizePartyNamesAndAddressesWhenFiling = true;
				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();

				foreach (var defendant in eFileTexasCase.Defendants)
				{
					if (!defendant.IsIndividual && !(defendant.OrganizationName is null))
					{
						defendant.OrganizationName.ShouldBeEqualTo(defendant.OrganizationName.ToUpper());
					}

					if (defendant.IsIndividual && !(defendant.GivenName is null))
					{
						defendant.GivenName.ShouldBeEqualTo(defendant.GivenName.ToUpper());
					}
					if (defendant.IsIndividual && !(defendant.Surname is null))
					{
						defendant.Surname.ShouldBeEqualTo(defendant.Surname.ToUpper());
					}
				}
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Defendants_have_not_been_configured__Should_use_none_of_the_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(defendantCodeIsConfigured:false);
				MakeCaseFiled(@case, defendantCodeIsConfigured:false);
				AddDefendants(@case);

				@case.CaseTrackingId = "bar";

				var inactiveDefendant = @case.Defendants.First(x => x.Inactive);
				var activeDefendant = @case.Defendants.First(x => !x.Inactive);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveDefendant.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeDefendant.Id
				                                          });

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				eFileTexasCase.Defendants.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddDefendants(@case);

				@case.CaseTrackingId = "bar";

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				eFileTexasCase.Defendants.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_Defendants_have_been_configured__Should_use_all_active_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddDefendants(@case);
				@case.CaseTrackingId = null;

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();

				var activeDefendants = @case.Defendants.Where(x => !x.Inactive).ToList();

				eFileTexasCase.Defendants.Count.ShouldBeEqualTo(activeDefendants.Count);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_Defendants_have_not_been_configured__Should_use_none_of_the_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(defendantCodeIsConfigured:false);
				MakeCaseFiled(@case, defendantCodeIsConfigured:false);
				AddDefendants(@case);
				@case.CaseTrackingId = null;

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				eFileTexasCase.Defendants.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_does_not_allow_filing_into_non_integrated_cases_there_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = false;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddDefendants(@case);

				@case.CaseTrackingId = null;

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				eFileTexasCase.Defendants.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_Defendants_have_been_configured__Should_use_all_active_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddDefendants(@case);

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				var activeDefendants = @case.Defendants.Where(x => !x.Inactive).ToList();

				eFileTexasCase.Defendants.Count.ShouldBeEqualTo(activeDefendants.Count);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_Defendants_have_not_been_configured__Should_use_none_of_the_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(defendantCodeIsConfigured:false);
				AddDefendants(@case);

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				eFileTexasCase.Defendants.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_not_include_inactive_Defendants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddDefendants(@case);
				@case.Defendants.ForEach(x => x.Capacity = Capacity.PersonalLiability);

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
				eFileTexasCase.Defendants.Count.ShouldBeEqualTo(@case.Defendants.Count(x=>!x.Inactive));
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_and_the_court_allows_filing_into_non_indexed_cases__Should_return_Error_message_if_no_defendants_are_PersonalLiability_or_NoPersonalLiability()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				@case.CauseNumber = "abc123";
				@case.FileDate = new DateTime(2016, 8, 19);
				AddDefendants(@case);
				var toRemove = @case.Defendants.Where(x => x.Capacity == Capacity.PersonalLiability || x.Capacity == Capacity.NoPersonalLiability).ToList();
				foreach (var defendant in toRemove)
				{
					@case.Defendants.Remove(defendant);
				}

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_and_the_court_does_not_allow_filing_into_non_indexed_cases__Should_not_return_Error_message_if_no_defendants_are_PersonalLiability_or_NoPersonalLiability()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = false;

				var @case = CreateCase();
				@case.CauseNumber = "abc123";
				@case.FileDate = new DateTime(2016, 8, 19);
				AddDefendants(@case);
				var toRemove = @case.Defendants.Where(x => x.Capacity == Capacity.PersonalLiability || x.Capacity == Capacity.NoPersonalLiability).ToList();
				foreach (var defendant in toRemove)
				{
					@case.Defendants.Remove(defendant);
				}

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed__Should_return_Error_message_if_no_defendants_are_PersonalLiability_or_NoPersonalLiability()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				const bool allowFilingIntoNonIndexedCase = false;

				var @case = CreateCase();
				AddDefendants(@case);
				var toRemove = @case.Defendants.Where(x => x.Capacity == Capacity.PersonalLiability || x.Capacity == Capacity.NoPersonalLiability).ToList();
				foreach (var defendant in toRemove)
				{
					@case.Defendants.Remove(defendant);
				}

				var result = _converter.AddDefendants(envelope, @case, eFileTexasCase, allowFilingIntoNonIndexedCase);
				result.Item2.IsValid.ShouldBeFalse();
			}

			private static void AddDefendants(Case @case)
			{
				@case.Defendants.Add(new Defendant
				                     {
					                     Id = 1,
					                     DefendantType = SuitDefendantType.Individual,
					                     Inactive = true, // can not be a Defendant
					                     Name = "Bob Jones",
					                     MailingAddress = new AddressWithCountry
					                                      {
						                                      State = State.Texas
					                                      },
					                     ServicePartyType = ServicePartyType.None,
					                     Capacity = Capacity.PersonalLiability
				                     });
				@case.Defendants.Add(new Defendant
				                     {
					                     Id = 2,
					                     DefendantType = SuitDefendantType.LimitedLiabilityCompany,
					                     Inactive = false,
					                     Name = "Other Jones",
					                     MailingAddress = new AddressWithCountry
					                                      {
						                                      State = State.Texas
					                                      },
					                     ServicePartyType = ServicePartyType.None,
					                     Capacity = Capacity.PersonalLiability
				                     });
				@case.Defendants.Add(new Defendant
				                     {
					                     Id = 3,
					                     DefendantType = SuitDefendantType.Individual,
					                     Inactive = false,
					                     Name = "Mary Smith",
					                     MailingAddress = new AddressWithCountry
					                                      {
						                                      State = State.Texas,
						                                      CountryType = Country.UnitedStates
					                                      },
					                     ServicePartyType = ServicePartyType.None,
					                     Capacity = Capacity.PersonalLiability
				                     });
				@case.Defendants.Any().ShouldBeTrue("Failed to add the Defendants -- no natural keys?");
			}

			protected override void Before_First_Test()
			{
				_converter = IoCUtility.GetInstance<ConvertCaseToCivilCaseFiling>();
				base.Before_First_Test();
			}
		}

		[TestFixture]
		public class When_asked_to_add_Intervenors : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Intervenors_have_been_configured__Should_use_active_Intervenors_that_are_in_SubsequentFilingParticipants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddIntervenors(@case);

				@case.CaseTrackingId = "bar";

				var inactiveIntervenor = @case.Intervenors.First(x => x.Inactive);
				var activeIntervenor = @case.Intervenors.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveIntervenor.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeIntervenor.Id
				                                          });

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();
				result.Item1.OrganizationName.ShouldBeEqualTo(activeIntervenor.Name);

				eFileTexasCase.Intervenors.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Intervenors_have_been_configured_and_the_court_wants_values_capitalized__Should_capitalize_intervenor_info()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddIntervenors(@case);

				@case.CaseTrackingId = "bar";

				var inactiveIntervenor = @case.Intervenors.First(x => x.Inactive);
				var activeIntervenor = @case.Intervenors.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveIntervenor.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeIntervenor.Id
				                                          });

// ReSharper disable once PossibleNullReferenceException
				@case.FilingCounty.CapitalizePartyNamesAndAddressesWhenFiling = true;
				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();
				result.Item1.OrganizationName.ShouldBeEqualTo(activeIntervenor.Name.ToUpper());
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Intervenors_have_not_been_configured__Should_use_none_of_the_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(intervenorCodeIsConfigured:false);
				MakeCaseFiled(@case, intervenorCodeIsConfigured:false);
				AddIntervenors(@case);

				@case.CaseTrackingId = "bar";

				var inactiveIntervenor = @case.Intervenors.First(x => x.Inactive);
				var activeIntervenor = @case.Intervenors.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactiveIntervenor.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activeIntervenor.Id
				                                          });

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Intervenors.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddIntervenors(@case);

				@case.CaseTrackingId = "bar";

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Intervenors.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_Intervenors_have_been_configured__Should_use_all_active_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddIntervenors(@case);
				@case.CaseTrackingId = null;

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();

				var activeIntervenors = @case.Intervenors.Where(x => !x.Inactive).ToList();
				result.Item1.OrganizationName.ShouldBeEqualTo(activeIntervenors.First(x => x.ClientType == ClientType.MvbaClient).Name);

				eFileTexasCase.Intervenors.Count.ShouldBeEqualTo(activeIntervenors.Count);

				var nonMvbaClients = activeIntervenors.Where(x => x.ClientType != ClientType.MvbaClient).ToList();
				eFileTexasCase.Intervenors.Count(x => x.Attorney is null).ShouldBeEqualTo(nonMvbaClients.Count);
				eFileTexasCase.Intervenors.All(x => x.RoleCode == CourtSubsequentIntervenorFilingCode).ShouldBeTrue();

				var mvbaClients = activeIntervenors.Where(x => x.ClientType == ClientType.MvbaClient).ToList();
				eFileTexasCase.Intervenors.Count(x => !(x.Attorney is null)).ShouldBeEqualTo(mvbaClients.Count);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_Intervenors_have_not_been_configured__Should_use_none_of_the_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(intervenorCodeIsConfigured:false);
				MakeCaseFiled(@case, intervenorCodeIsConfigured:false);
				AddIntervenors(@case);
				@case.CaseTrackingId = null;

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Intervenors.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_does_not_allow_filing_into_non_integrated_cases_there_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = false;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddIntervenors(@case);

				@case.CaseTrackingId = null;

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Intervenors.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_Intervenors_have_been_configured__Should_use_all_active_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddIntervenors(@case);

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();
				result.Item2.IsValid.ShouldBeTrue();
				var activeIntervenors = @case.Intervenors.Where(x => !x.Inactive).ToList();
				result.Item1.OrganizationName.ShouldBeEqualTo(activeIntervenors.First(x => x.ClientType == ClientType.MvbaClient).Name);

				eFileTexasCase.Intervenors.Count.ShouldBeEqualTo(activeIntervenors.Count);

				var nonMvbaClients = activeIntervenors.Where(x => x.ClientType != ClientType.MvbaClient).ToList();
				eFileTexasCase.Intervenors.Count(x => x.Attorney is null).ShouldBeEqualTo(nonMvbaClients.Count);
				eFileTexasCase.Intervenors.All(x => x.RoleCode == CountyInitialIntervenorFilingCode).ShouldBeTrue();

				var mvbaClients = activeIntervenors.Where(x => x.ClientType == ClientType.MvbaClient).ToList();
				eFileTexasCase.Intervenors.Count(x => !(x.Attorney is null)).ShouldBeEqualTo(mvbaClients.Count);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_Intervenors_have_not_been_configured__Should_use_none_of_the_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(intervenorCodeIsConfigured:false);
				AddIntervenors(@case);

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Intervenors.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_not_include_inactive_Intervenors()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddIntervenors(@case);
				var toRemove = @case.Intervenors.Where(x => !x.Inactive).ToList();
				foreach (var intervenor in toRemove)
				{
					@case.Parties.Remove(intervenor);
				}

				var result = ConvertCaseToCivilCaseFiling.AddIntervenors(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Intervenors.Any().ShouldBeFalse();
			}

			private static void AddIntervenors(Case @case)
			{
				@case.Parties.Add(new Party
				                  {
					                  Id = 1,
					                  PartyType = SuitCaseEntityType.Intervenor,
					                  Inactive = true, // can not be a Intervenor
					                  ClientType = ClientType.MvbaClient,
					                  Name = "Bob Jones"
				                  });
				@case.Parties.Add(new Party
				                  {
					                  Id = 2,
					                  PartyType = SuitCaseEntityType.Intervenor,
					                  Inactive = false,
					                  ClientType = ClientType.NonMvbaClient, // can not be the result
					                  Name = "Other Jones"
				                  });
				@case.Parties.Add(new Party
				                  {
					                  Id = 3,
					                  PartyType = SuitCaseEntityType.Intervenor,
					                  Inactive = false,
					                  ClientType = ClientType.MvbaClient,
					                  Name = "Mary Smith"
				                  });
				@case.Parties.Any().ShouldBeTrue("Failed to add the Intervenors -- no natural keys?");
			}
		}

		[TestFixture]
		public class When_asked_to_add_Plaintiffs : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Plaintiffs_have_been_configured__Should_use_active_Plaintiffs_that_are_in_SubsequentFilingParticipants()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var inactivePlaintiff = @case.Plaintiffs.First(x => x.Inactive);
				var activePlaintiff = @case.Plaintiffs.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactivePlaintiff.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activePlaintiff.Id
				                                          });

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();
				result.Item1.OrganizationName.ShouldBeEqualTo(activePlaintiff.Name);

				eFileTexasCase.Plaintiffs.Count.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Plaintiffs_have_been_configured__Should_capitalize_the_plaintiff_info()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var inactivePlaintiff = @case.Plaintiffs.First(x => x.Inactive);
				var activePlaintiff = @case.Plaintiffs.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactivePlaintiff.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activePlaintiff.Id
				                                          });

// ReSharper disable once PossibleNullReferenceException
				@case.FilingCounty.CapitalizePartyNamesAndAddressesWhenFiling = true;
				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();
				result.Item1.OrganizationName.ShouldBeEqualTo(activePlaintiff.Name.ToUpper());
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_SubsequentFilingParticipants_and_Plaintiffs_have_not_been_configured__Should_use_none_of_the_Plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(false);
				MakeCaseFiled(@case, false);
				AddPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var inactivePlaintiff = @case.Plaintiffs.First(x => x.Inactive);
				var activePlaintiff = @case.Plaintiffs.First(x => !x.Inactive && x.ClientType == ClientType.MvbaClient);

				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = inactivePlaintiff.Id
				                                          });
				envelope.SubsequentFilingParticipants.Add(new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
				                                          {
					                                          ParticipantId = activePlaintiff.Id
				                                          });

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Plaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_a_tracking_guid_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_Plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddPlaintiffs(@case);

				@case.CaseTrackingId = "bar";

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Plaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_Plaintiffs_have_been_configured__Should_use_all_active_plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddPlaintiffs(@case);
				@case.CaseTrackingId = null;

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();

				var activePlaintiffs = @case.Plaintiffs.Where(x => !x.Inactive).ToList();
				result.Item1.OrganizationName.ShouldBeEqualTo(activePlaintiffs.First(x => x.ClientType == ClientType.MvbaClient).Name);

				eFileTexasCase.Plaintiffs.Count.ShouldBeEqualTo(activePlaintiffs.Count);

				var nonMvbaClients = activePlaintiffs.Where(x => x.ClientType != ClientType.MvbaClient).ToList();
				eFileTexasCase.Plaintiffs.Count(x => x.Attorney is null).ShouldBeEqualTo(nonMvbaClients.Count);
				eFileTexasCase.Plaintiffs.All(x => x.RoleCode == CourtSubsequentPlaintiffFilingCode).ShouldBeTrue();

				var mvbaClients = activePlaintiffs.Where(x => x.ClientType == ClientType.MvbaClient).ToList();
				eFileTexasCase.Plaintiffs.Count(x => !(x.Attorney is null)).ShouldBeEqualTo(mvbaClients.Count);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_allows_filing_into_non_integrated_cases_and_Plaintiffs_have_not_been_configured__Should_use_none_of_the_Plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(false);
				MakeCaseFiled(@case, false);
				AddPlaintiffs(@case);
				@case.CaseTrackingId = null;

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Plaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_been_filed_and_has_no_tracking_guid_but_the_court_does_not_allow_filing_into_non_integrated_cases_there_and_there_are_no_SubsequentFilingParticipants__Should_use_none_of_the_Plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = false;

				var @case = CreateCase();
				MakeCaseFiled(@case);
				AddPlaintiffs(@case);

				@case.CaseTrackingId = null;

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Plaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_Plaintiffs_have_been_configured__Should_use_all_active_plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddPlaintiffs(@case);

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.ShouldNotBeNull();
				var activePlaintiffs = @case.Plaintiffs.Where(x => !x.Inactive).ToList();
				result.Item1.OrganizationName.ShouldBeEqualTo(activePlaintiffs.First(x => x.ClientType == ClientType.MvbaClient).Name);

				eFileTexasCase.Plaintiffs.Count.ShouldBeEqualTo(activePlaintiffs.Count);

				var nonMvbaClients = activePlaintiffs.Where(x => x.ClientType != ClientType.MvbaClient).ToList();
				eFileTexasCase.Plaintiffs.Count(x => x.Attorney is null).ShouldBeEqualTo(nonMvbaClients.Count);
				eFileTexasCase.Plaintiffs.All(x => x.RoleCode == CountyInitialPlaintiffFilingCode).ShouldBeTrue();

				var mvbaClients = activePlaintiffs.Where(x => x.ClientType == ClientType.MvbaClient).ToList();
				eFileTexasCase.Plaintiffs.Count(x => !(x.Attorney is null)).ShouldBeEqualTo(mvbaClients.Count);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_not_been_filed_and_Plaintiffs_have_not_been_configured__Should_use_none_of_the_Plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase(false);
				AddPlaintiffs(@case);

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Plaintiffs.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_not_include_inactive_plaintiffs()
			{
				var envelope = new EFileTexasCaseFilingEnvelope();
				IEFileTexasCase eFileTexasCase = new EFileTexasCase();
				IAttorney leadAttorney = new Attorney();
				const bool allowFilingIntoNonIndexedCase = true;

				var @case = CreateCase();
				AddPlaintiffs(@case);
				var toRemove = @case.Plaintiffs.Where(x => !x.Inactive).ToList();
				foreach (var plaintiff in toRemove)
				{
					@case.Parties.Remove(plaintiff);
				}

				var result = ConvertCaseToCivilCaseFiling.AddPlaintiffs(envelope, @case, eFileTexasCase, leadAttorney, allowFilingIntoNonIndexedCase);
				result.Item1.ShouldBeNull();
				eFileTexasCase.Plaintiffs.Any().ShouldBeFalse();
			}

			private static void AddPlaintiffs(Case @case)
			{
				@case.Parties.Add(new Party
				                  {
					                  Id = 1,
					                  PartyType = SuitCaseEntityType.Plaintiff,
					                  Inactive = true, // can not be a Plaintiff
					                  ClientType = ClientType.MvbaClient,
					                  Name = "Bob Jones"
				                  });
				@case.Parties.Add(new Party
				                  {
					                  Id = 2,
					                  PartyType = SuitCaseEntityType.Plaintiff,
					                  Inactive = false,
					                  ClientType = ClientType.NonMvbaClient, // can not be the result
					                  Name = "Other Jones"
				                  });
				@case.Parties.Add(new Party
				                  {
					                  Id = 3,
					                  PartyType = SuitCaseEntityType.Plaintiff,
					                  Inactive = false,
					                  ClientType = ClientType.MvbaClient,
					                  Name = "Mary Smith"
				                  });
				@case.Parties.Any().ShouldBeTrue("Failed to add the plaintiffs -- no natural keys?");
			}
		}

		[TestFixture]
		public class When_asked_to_create_a_Defendant : IntegrationTestBase
		{
			private ConvertCaseToCivilCaseFiling _converter;

			[Test][Retry(2)]
			public void Given_a_Defendant_with_valid_mailing_address_and_ServicePartyType_None__should_return_a_valid_notification_with_populated_defendant()
			{
				var defendant = new Defendant
				                {
					                Name = "Bob Jones",
					                MailingAddress = new AddressWithCountry
					                                 {
						                                 State = State.Texas
					                                 },
					                DefendantType = SuitDefendantType.Individual,
					                ServicePartyType = ServicePartyType.None,
					                Capacity = Capacity.PersonalLiability
				                };
				var @case = CreateCase();
				@case.Defendants.Add(defendant);
				var result = _converter.CreateDefendant(defendant, @case);
				result.Item2.IsValid.ShouldBeTrue();
				var createdDefendant = result.Item1;
				createdDefendant.GivenName.ShouldBeEqualTo("Bob");
				createdDefendant.Surname.ShouldBeEqualTo("Jones");
				createdDefendant.IsIndividual.ShouldBeTrue();
				createdDefendant.RoleCode.ShouldBeEqualTo(CountyInitialDefendantFilingCode);
			}

			protected override void Before_First_Test()
			{
				_converter = IoCUtility.GetInstance<ConvertCaseToCivilCaseFiling>();
				base.Before_First_Test();
			}
		}

		[TestFixture]
		public class When_asked_to_create_an_Address : IntegrationTestBase
		{
			private ConvertCaseToCivilCaseFiling _converter;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertCaseToCivilCaseFiling>();
			}

			[Test][Retry(2)]
			public void Given_an_address_with_a_State_that_is_not_accepted_by_eFileTexas__should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				foreach (var state in State.GetAll().Where(x => !x.IsSupportedByEFileTexas))
				{
					var result = ConvertCaseToCivilCaseFiling.CreateAddress(new Address
					                                      {
						                                      Street = "700 Jeffrey Way",
						                                      City = "Round Rock",
						                                      State = state,
						                                      ZipCode = "78665",
						                                      ZipPlus = "1231"
					                                      }, courtSpecificFormattingRequirements);
					result.Item2.IsValid.ShouldBeTrue(state.StateCode);
					result.Item1.ShouldBeNull(state.StateCode);
				}
			}

			[Test][Retry(2)]
			public void Given_an_address_without_a_City_and_a_non_null_service_party__should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var result = ConvertCaseToCivilCaseFiling.CreateAddress(new Address
				                                                          {
					                                                          Street = "700 Jeffrey Way",
					                                                          State = State.Texas,
					                                                          ZipCode = "78665",
					                                                          ZipPlus = "1231"
				                                                          }, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_address_without_a_Street_and_a_non_null_service_party__should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var result = ConvertCaseToCivilCaseFiling.CreateAddress(new Address
				                                                          {
					                                                          City = "Round Rock",
					                                                          State = State.Texas,
					                                                          ZipCode = "78665",
					                                                          ZipPlus = "1231"
				                                                          }, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_address_without_a_ZipCode_and_a_non_null_service_party__should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var result = ConvertCaseToCivilCaseFiling.CreateAddress(new Address
				                                                          {
					                                                          Street = "700 Jeffrey Way",
					                                                          City = "Round Rock",
					                                                          State = State.Texas,
					                                                          ZipPlus = "1231"
				                                                          }, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_empty_mailing_address__should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var mailingAddress = new Address();
				var result = ConvertCaseToCivilCaseFiling.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_empty_service_address__should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var serviceAddress = new AddressWithCountry();
				var result = _converter.CreateAddress(serviceAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_fully_populated_address_and_a_non_null_service_party__should_return_a_valid_notification_with_populated_address()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var mailingAddress = new AddressWithCountry
				                     {
					                     CareOf = "c/o",
					                     Street = "700 Jeffrey Way",
					                     City = "Round Rock",
					                     State = State.Texas,
					                     CountryType = Country.UnitedStates,
					                     ZipCode = "78665",
					                     ZipPlus = "1231"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				var mapperTester = new MappingTester<SuitSystem.Core.Service.eFileTexas.Model.Address>();
				var mapResult = mapperTester.Verify(result.Item1, new SuitSystem.Core.Service.eFileTexas.Model.Address
				                                                 {
					                                                 Street = !string.IsNullOrEmpty(mailingAddress.CareOf) ? mailingAddress.CareOf : mailingAddress.Street,
					                                                 Street2 = !string.IsNullOrEmpty(mailingAddress.CareOf) ? mailingAddress.Street : null,
					                                                 City = mailingAddress.City,
					                                                 StateCode = State.Texas.StateCode,
					                                                 PostalCode = mailingAddress.ZipCode,
					                                                 ZipPlus = mailingAddress.ZipPlus,
					                                                 CountryCode = Country.UnitedStates.CountryCode
				                                                 });
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString);
			}

			[Test][Retry(2)]
			public void Given_fully_populated_address_and_a_non_null_service_party_and_the_court_wants_values_capitalized__should_return_a_valid_notification_with_populated_and_formatted_address()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements
				                                          {
					                                          CapitalizePartyNamesAndAddressesWhenFiling = true
				                                          };
				var mailingAddress = new AddressWithCountry
				                     {
					                     CareOf = "c/o",
					                     Street = "700 Jeffrey Way",
					                     City = "Round Rock",
					                     State = State.Texas,
					                     CountryType = Country.UnitedStates,
					                     ZipCode = "78665",
					                     ZipPlus = "1231"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				var mapperTester = new MappingTester<SuitSystem.Core.Service.eFileTexas.Model.Address>();
				var mapResult = mapperTester.Verify(result.Item1, new SuitSystem.Core.Service.eFileTexas.Model.Address
				                                                 {
					                                                 Street = mailingAddress.CareOf.ToUpper(),
					                                                 Street2 = mailingAddress.Street.ToUpper(),
					                                                 City = mailingAddress.City.ToUpper(),
					                                                 StateCode = State.Texas.StateCode,
					                                                 PostalCode = mailingAddress.ZipCode,
					                                                 ZipPlus = mailingAddress.ZipPlus,
					                                                 CountryCode = Country.UnitedStates.CountryCode
				                                                 });
                mapResult.IsValid.ShouldBeTrue(mapResult.ToString);
			}

			[Test][Retry(2)]
			public void Given_fully_populated_address_and_a_non_null_service_party_and_the_court_wants_punctuation_removed__should_return_a_valid_notification_with_populated_and_formatted_address()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements
				                                          {
					                                          RemovePunctuationFromPartyNamesAndAddressesWhenFiling = true
				                                          };
				var mailingAddress = new AddressWithCountry
				                     {
					                     CareOf = "c/o",
					                     Street = "700 Jeffrey Way #100",
					                     City = "Round & Rock",
					                     State = State.Texas,
					                     CountryType = Country.UnitedStates,
					                     ZipCode = "78665",
					                     ZipPlus = "1231"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				var mapperTester = new MappingTester<SuitSystem.Core.Service.eFileTexas.Model.Address>();
				var mapResult = mapperTester.Verify(result.Item1, new SuitSystem.Core.Service.eFileTexas.Model.Address
				                                                 {
					                                                 Street = new string(mailingAddress.CareOf.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray()),
					                                                 Street2 = new string(mailingAddress.Street.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray()),
					                                                 City = new string(mailingAddress.City.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray()),
					                                                 StateCode = State.Texas.StateCode,
					                                                 PostalCode = mailingAddress.ZipCode,
					                                                 ZipPlus = mailingAddress.ZipPlus,
					                                                 CountryCode = Country.UnitedStates.CountryCode
				                                                 });
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString);
			}

			[Test][Retry(2)]
			public void Given_fully_populated_address_and_a_non_null_service_party_and_the_court_wants_values_capitalized_and_punctuation_removed__should_return_a_valid_notification_with_populated_and_formatted_address()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements
				                                          {
					                                          CapitalizePartyNamesAndAddressesWhenFiling = true,
					                                          RemovePunctuationFromPartyNamesAndAddressesWhenFiling = true
				                                          };
				var mailingAddress = new AddressWithCountry
				                     {
					                     CareOf = "c/o",
					                     Street = "700 Jeffrey Way #100",
					                     City = "Round & Rock",
					                     State = State.Texas,
					                     CountryType = Country.UnitedStates,
					                     ZipCode = "78665",
					                     ZipPlus = "1231"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				var mapperTester = new MappingTester<SuitSystem.Core.Service.eFileTexas.Model.Address>();
				var mapResult = mapperTester.Verify(result.Item1, new SuitSystem.Core.Service.eFileTexas.Model.Address
				                                                 {
					                                                 Street = new string(mailingAddress.CareOf.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray()).ToUpper(),
					                                                 Street2 = new string(mailingAddress.Street.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray()).ToUpper(),
					                                                 City = new string(mailingAddress.City.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray()).ToUpper(),
					                                                 StateCode = State.Texas.StateCode,
					                                                 PostalCode = mailingAddress.ZipCode,
					                                                 ZipPlus = mailingAddress.ZipPlus,
					                                                 CountryCode = Country.UnitedStates.CountryCode
				                                                 });
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString);
			}

			[Test][Retry(2)]
			public void Given_fully_populated_address_and_no_Country_should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var mailingAddress = new AddressWithCountry
				                     {
					                     CareOf = "c/o",
					                     Street = "700 Jeffrey Way",
					                     City = "Round Rock",
					                     State = State.Texas,
					                     ZipCode = "78665",
					                     ZipPlus = "1231"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_fully_populated_non_US_address_and_State_that_is_not_accepted_by_eFileTexas__should_not_include_the_state()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var mailingAddress = new AddressWithCountry
				                     {
					                     Street = "700 Jeffrey Way",
					                     City = "Round Rock",
					                     State = State.Queensland,
					                     CountryType = Country.Australia,
					                     PostalCode = "4665"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldNotBeNull();
				result.Item1.CountryCode.ShouldBeEqualTo(Country.Australia.CountryCode);
				result.Item1.StateCode.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_fully_populated_non_US_address_and_no_PostalCode_should_return_a_valid_notification_with_null_item()
			{
				var courtSpecificFormattingRequirements = new CourtSpecificFormattingRequirements();
				var mailingAddress = new AddressWithCountry
				                     {
					                     CareOf = "c/o",
					                     Street = "700 Jeffrey Way",
					                     City = "Round Rock",
					                     State = State.Alberta,
					                     CountryType = Country.Canada,
					                     ZipCode = "78665",
					                     ZipPlus = "1231"
				                     };
				var result = _converter.CreateAddress(mailingAddress, courtSpecificFormattingRequirements);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_format_the_state_code : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_return_the_input_uppercased()
			{
				const string input = "abc";
				var result = ConvertCaseToCivilCaseFiling.FormatStateCode(input);
				result.ShouldBeEqualTo(input.ToUpper());
			}
		}
	}
}