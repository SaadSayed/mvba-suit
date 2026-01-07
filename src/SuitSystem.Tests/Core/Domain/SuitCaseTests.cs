using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class SuitCaseTests
	{
		[TestFixture]
		public class When_asked_to_get_signing_attorney
		{
			private Case _case;
			private Attorney _attorney1;
			private Attorney _attorney2;
			private County _county1;
			private County _filingCounty;
			private Jurisdiction _jurisdiction1;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
				{
					Id = 2
				};

				_attorney1 = new Attorney
				{
					Id = 1,
					BarNumber = "B1234",
					Name = "Mvba Attorney",
                    EFileTexasGuid = "y", // so that CanFileCases is true,
                    Active = true
                };
				_attorney2 = new Attorney
				{
					Id = 3,
					BarNumber = "D4325",
					Name = "Mvba Attorney 3",
                    EFileTexasGuid = "x", // so that CanFileCases is true,
                    Active = true
                };
				_county1 = new County
				{
					Id = 1,
					Name = "C1"
				};
				_filingCounty = new County
				{
					Id = 3,
					Name = "C3"
				};
				_jurisdiction1 = new Jurisdiction
				{
					Id = 1,
					JurisdictionCode = "L002",
					County = _county1,
					SigningAttorney = _attorney1
				};
			}

			private static void Asked_to_get_signing_attorney()
			{
			}

			private static void Case_with_no_parties()
			{
				
			}

			private static void Case_with_no_filing_county()
			{
				
			}

			private void Case_with_filing_county()
			{
				_case.FilingCounty = _filingCounty;
			}

			private void Case_with_two_mvba_parties_in_jurisdictions_represented_by_same_signing_attorneys()
			{
				Case_with_one_mvba_party();
				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba3",
					Id = 3,
					DisplayOrderNumber = 3,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 3,
						Jurisdiction = new Jurisdiction
						{
							Id = 2,
							ContractSortName = "J2",
							County = _county1,
							SigningAttorney = _attorney1
						}
					}
				};
				_case.Parties.Add(party);
			}

			private void Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_signing_attorneys()
			{
				Case_with_one_mvba_party();

				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba3",
					Id = 3,
					DisplayOrderNumber = 3,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 3,
						Jurisdiction = new Jurisdiction
						{
							Id = 2,
							ContractSortName = "J2",
							County = _filingCounty,
							SigningAttorney = _attorney2
						}
					}
				};
				_case.Parties.Add(party);
			}

			private void Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_signing_attorneys_in_the_same_filing_county()
			{
				Case_with_one_mvba_party();
                var firstParty = _case.Parties.First();
                Debug.Assert(!(firstParty.ClientSubjurisdiction is null));
                firstParty.ClientSubjurisdiction.Jurisdiction.County = _filingCounty;

				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba3",
					Id = 3,
					DisplayOrderNumber = 3,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 3,
						Jurisdiction = new Jurisdiction
						{
							Id = 2,
							ContractSortName = "J2",
							County = _filingCounty,
							SigningAttorney = _attorney2
						}
					}
				};
				_case.Parties.Add(party);
			}

			private void Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_the_same_attorney()
			{
				_jurisdiction1.County = _filingCounty;
				_jurisdiction1.SigningAttorney = _attorney1;
				var jurisdiction = new Jurisdiction
				{
					Id = 2,
					JurisdictionCode = "L001",
					ContractSortName = "J2",
					County = _filingCounty,
					SigningAttorney = _attorney1
				};
				// ReSharper disable once PossibleNullReferenceException
				_case.FilingCounty.CollectableJurisdictions.Add(_jurisdiction1);
				_case.FilingCounty.CollectableJurisdictions.Add(jurisdiction);
			}

			private void Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_different_attorneys()
			{
				_jurisdiction1.County = _filingCounty;
				_jurisdiction1.SigningAttorney = _attorney1;
				var jurisdiction = new Jurisdiction
				{
					Id = 2,
					JurisdictionCode = "L001",
					ContractSortName = "J2",
					County = _filingCounty,
					SigningAttorney = _attorney2
				};
				// ReSharper disable once PossibleNullReferenceException
				_case.FilingCounty.CollectableJurisdictions.Add(_jurisdiction1);
				_case.FilingCounty.CollectableJurisdictions.Add(jurisdiction);
			}

			private void Case_with_one_mvba_party()
			{
				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba1",
					Id = 1,
					DisplayOrderNumber = 1,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 1,
						Jurisdiction = _jurisdiction1
					}
				};
				party.ClientSubjurisdiction.Jurisdiction.County = _county1;

				_case.Parties.Add(party);
			}

			private void Return_null_signing_attorney()
			{
				_case.SigningAttorney.ShouldBeNull();
			}

			private void Return_attorney1()
			{
				_case.SigningAttorney.ShouldBeEqualTo(_attorney1);
			}

			private void Return_attorney2()
			{
				_case.SigningAttorney.ShouldBeEqualTo(_attorney2);
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_filing_county_and_no_parties()
			{
				Test.Given(_case)
					.When(Asked_to_get_signing_attorney)
					.With(Case_with_no_filing_county)
					.With(Case_with_no_parties)
					.Should(Return_null_signing_attorney)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_two_mvba_parties_in_jurisdictions_represented_by_same_signing_attorney()
			{
				Test.Given(_case)
					.When(Asked_to_get_signing_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_two_mvba_parties_in_jurisdictions_represented_by_same_signing_attorneys)
					.Should(Return_attorney1)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_signing_attorneys_should_return_attorney_from_jurisdiction_in_county_same_as_filing_county()
			{
				Test.Given(_case)
					.When(Asked_to_get_signing_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_signing_attorneys)
					.Should(Return_attorney2)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_signing_attorneys_with_counties_same_as_filing_county_should_return_null_attorney()
			{
				Test.Given(_case)
					.When(Asked_to_get_signing_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_signing_attorneys_in_the_same_filing_county)
					.Should(Return_null_signing_attorney)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_mvba_parties_should_return_signing_attorney_if_all_the_jurisdictions_in_the_county_have_same_signing_attorney()
			{
				Test.Given(_case)
					.When(Asked_to_get_signing_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_the_same_attorney)
					.Should(Return_attorney1)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_mvba_parties_should_return_null_attorney_if_all_the_jurisdictions_in_the_county_have_different_signing_attorneys()
			{
				Test.Given(_case)
					.When(Asked_to_get_signing_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_different_attorneys)
					.Should(Return_null_signing_attorney)
					.Verify();
			}
		}

		[TestFixture]
		public class When_asked_to_get_secondary_attorney
		{
			private Case _case;
			private Attorney _attorney1;
			private Attorney _attorney2;
			private County _county1;
			private County _filingCounty;
			private Jurisdiction _jurisdiction1;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
				{
					Id = 2
				};

				_attorney1 = new Attorney
				{
					Id = 1,
					BarNumber = "B1234",
					Name = "Mvba Attorney",
                    EFileTexasGuid = "y", // so that CanFileCases is true,
                    Active = true
                };
				_attorney2 = new Attorney
				{
					Id = 3,
					BarNumber = "D4325",
					Name = "Mvba Attorney 3",
                    EFileTexasGuid = "x", // so that CanFileCases is true,
                    Active = true
                };
				_county1 = new County
				{
					Id = 1,
					Name = "C1"
				};
				_filingCounty = new County
				{
					Id = 3,
					Name = "C3"
				};
				_jurisdiction1 = new Jurisdiction
				{
					Id = 1,
					JurisdictionCode = "L002",
					County = _county1,
					SecondaryAttorney = _attorney1
				};
			}

			private static void Asked_to_get_secondary_attorney()
			{
			}

			private static void Case_with_no_parties()
			{
				
			}

			private static void Case_with_no_filing_county()
			{
				
			}

			private void Case_with_filing_county()
			{
				_case.FilingCounty = _filingCounty;
			}

			private void Case_with_two_mvba_parties_in_jurisdictions_represented_by_same_secondary_attorneys()
			{
				Case_with_one_mvba_party();
				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba3",
					Id = 3,
					DisplayOrderNumber = 3,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 3,
						Jurisdiction = new Jurisdiction
						{
							Id = 2,
							ContractSortName = "J2",
							County = _county1,
							SecondaryAttorney = _attorney1
						}
					}
				};
				_case.Parties.Add(party);
			}

			private void Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_secondary_attorneys()
			{
				Case_with_one_mvba_party();

				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba3",
					Id = 3,
					DisplayOrderNumber = 3,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 3,
						Jurisdiction = new Jurisdiction
						{
							Id = 2,
							ContractSortName = "J2",
							County = _filingCounty,
							SecondaryAttorney = _attorney2
						}
					}
				};
				_case.Parties.Add(party);
			}

			private void Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_secondary_attorneys_in_the_same_filing_county()
			{
				Case_with_one_mvba_party();
                var firstParty = _case.Parties.First();
                Debug.Assert(!(firstParty.ClientSubjurisdiction is null));
                firstParty.ClientSubjurisdiction.Jurisdiction.County = _filingCounty;

				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba3",
					Id = 3,
					DisplayOrderNumber = 3,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 3,
						Jurisdiction = new Jurisdiction
						{
							Id = 2,
							ContractSortName = "J2",
							County = _filingCounty,
							SecondaryAttorney = _attorney2
						}
					}
				};
				_case.Parties.Add(party);
			}

			private void Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_the_same_attorney()
			{
				_jurisdiction1.County = _filingCounty;
				_jurisdiction1.SecondaryAttorney = _attorney1;
				var jurisdiction = new Jurisdiction
				{
					Id = 2,
					JurisdictionCode = "L001",
					ContractSortName = "J2",
					County = _filingCounty,
					SecondaryAttorney = _attorney1
				};
				// ReSharper disable once PossibleNullReferenceException
				_case.FilingCounty.CollectableJurisdictions.Add(_jurisdiction1);
				_case.FilingCounty.CollectableJurisdictions.Add(jurisdiction);
			}

			private void Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_different_attorneys()
			{
				_jurisdiction1.County = _filingCounty;
				_jurisdiction1.SecondaryAttorney = _attorney1;
				var jurisdiction = new Jurisdiction
				{
					Id = 2,
					JurisdictionCode = "L001",
					ContractSortName = "J2",
					County = _filingCounty,
					SecondaryAttorney = _attorney2
				};
				// ReSharper disable once PossibleNullReferenceException
				_case.FilingCounty.CollectableJurisdictions.Add(_jurisdiction1);
				_case.FilingCounty.CollectableJurisdictions.Add(jurisdiction);
			}

			private void Case_with_one_mvba_party()
			{
				var party = new Party
				{
					ClientType = ClientType.MvbaClient,
					Name = "Mvba1",
					Id = 1,
					DisplayOrderNumber = 1,
					Case = _case,
					ClientSubjurisdiction = new Subjurisdiction
					{
						Id = 1,
						Jurisdiction = _jurisdiction1
					}
				};
				party.ClientSubjurisdiction.Jurisdiction.County = _county1;

				_case.Parties.Add(party);
			}

			private void Return_null_secondary_attorney()
			{
				_case.SecondaryAttorney.ShouldBeNull();
			}

			private void Return_attorney1()
			{
				_case.SecondaryAttorney.ShouldBeEqualTo(_attorney1);
			}

			private void Return_attorney2()
			{
				_case.SecondaryAttorney.ShouldBeEqualTo(_attorney2);
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_filing_county_and_no_parties()
			{
				Test.Given(_case)
					.When(Asked_to_get_secondary_attorney)
					.With(Case_with_no_filing_county)
					.With(Case_with_no_parties)
					.Should(Return_null_secondary_attorney)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_two_mvba_parties_in_jurisdictions_represented_by_same_secondary_attorney()
			{
				Test.Given(_case)
					.When(Asked_to_get_secondary_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_two_mvba_parties_in_jurisdictions_represented_by_same_secondary_attorneys)
					.Should(Return_attorney1)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_secondary_attorneys_should_return_attorney_from_jurisdiction_in_county_same_as_filing_county()
			{
				Test.Given(_case)
					.When(Asked_to_get_secondary_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_secondary_attorneys)
					.Should(Return_attorney2)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_secondary_attorneys_with_counties_same_as_filing_county_should_return_null_attorney()
			{
				Test.Given(_case)
					.When(Asked_to_get_secondary_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_two_mvba_parties_in_jurisdictions_represented_by_different_secondary_attorneys_in_the_same_filing_county)
					.Should(Return_null_secondary_attorney)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_mvba_parties__should_return_secondary_attorney_if_all_the_jurisdictions_in_the_county_have_same_secondary_attorney()
			{
				Test.Given(_case)
					.When(Asked_to_get_secondary_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_the_same_attorney)
					.Should(Return_attorney1)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_mvba_parties_should_return_null_attorney_if_all_the_jurisdictions_in_the_county_have_different_secondary_attorneys()
			{
				Test.Given(_case)
					.When(Asked_to_get_secondary_attorney)
					.With(Case_with_filing_county)
					.With(Case_with_no_mvba_parties_but_filing_county_jurisdictions_are_represented_by_different_attorneys)
					.Should(Return_null_secondary_attorney)
					.Verify();
			}
		}

		[TestFixture]
	    public class When_asked_to_get_last_action_cause_number
	    {
            private Case _case;
            private string _expectedResult;
            private string _lastActionCauseNumber;
            
            [Test][Retry(2)]
            public void Given_a_Case_with_suit_not_filed()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_cause_number)
                    .With(Case_with_no_cause_number)
                    .Should(Return_last_action_cause_number)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_Case_with_suit_filed_and_no_judgment__Should_return_cause_number()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_cause_number)
                    .With(Case_with_cause_number_and_no_judgment)
                    .Should(Return_last_action_cause_number)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_an_inactive_Case__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_cause_number)
                    .With(Inactive_case)
                    .Should(Return_last_action_cause_number)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_Case_with_court_cost_judgment_taken__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_cause_number)
                    .With(Case_with_court_costs_judgment)
                    .Should(Return_last_action_cause_number)
                    .Verify();
            }
            
            [Test][Retry(2)]
            public void Given_a_Case_with_take_nothing_judgment_taken__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_cause_number)
                    .With(Case_with_take_nothing_judgment)
                    .Should(Return_last_action_cause_number)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_Case_with_suit_judgment_taken__Should_return_cause_number()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_cause_number)
                    .With(Case_with_suit_judgment)
                    .Should(Return_last_action_cause_number)
                    .Verify();
            }

            private void Asked_to_get_last_action_cause_number()
            {
                _lastActionCauseNumber = _case.GetLastActionCauseNumber();
            }

            private void Return_last_action_cause_number()
            {
                _lastActionCauseNumber.ShouldBeEqualTo(_expectedResult);
            }

            private void Case_with_no_cause_number()
            {
                _case = new Case
                {
                    Id = 1,
                    ControlNumber = "AGDTE"
                };
                _expectedResult = null;
            }

            private void Inactive_case()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    Inactive = true
                };
                _expectedResult = null;
            }

            private void Case_with_court_costs_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.CourtCostsJudgment
                };
                _expectedResult = null;
            }

            private void Case_with_cause_number_and_no_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    FileDate = new DateTime(2014, 2, 1),
                    JudgmentType = JudgmentType.CourtCostsJudgment,
                    FilingCounty = NewTestObject.County()
                };
                _expectedResult = _case.CauseNumber;
            }

            private void Case_with_take_nothing_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.TakeNothingJudgment
                };
                _expectedResult = null;
            }

            private void Case_with_suit_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.Judgment
                };
                _expectedResult = _case.CauseNumber;
            }
	    }

        [TestFixture]
	    public class When_asked_to_get_last_action_judgment_date
	    {
            private Case _case;
            private DateTime? _expectedResult;
            private DateTime? _lastActionJudgmentDate;
            
            [Test][Retry(2)]
            public void Given_a_Case_with_no_judgment_date__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_judgment_date)
                    .With(Case_with_no_judgment_date)
                    .Should(Return_last_action_judgment_date)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_inactive_Case__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_judgment_date)
                    .With(Inactive_case)
                    .Should(Return_last_action_judgment_date)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_Case_with_court_cost_judgment_taken__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_judgment_date)
                    .With(Case_with_court_costs_judgment)
                    .Should(Return_last_action_judgment_date)
                    .Verify();
            }
            
            [Test][Retry(2)]
            public void Given_a_Case_with_take_nothing_judgment_taken__Should_return_null()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_judgment_date)
                    .With(Case_with_take_nothing_judgment)
                    .Should(Return_last_action_judgment_date)
                    .Verify();
            }

            [Test][Retry(2)]
            public void Given_a_Case_with_suit_judgment_taken__Should_return_judgment_date()
            {
                Test.Given(_case)
                    .When(Asked_to_get_last_action_judgment_date)
                    .With(Case_with_suit_judgment)
                    .Should(Return_last_action_judgment_date)
                    .Verify();
            }

            private void Asked_to_get_last_action_judgment_date()
            {
                _lastActionJudgmentDate = _case.GetLastActionJudgmentDate();
            }

            private void Return_last_action_judgment_date()
            {
                _lastActionJudgmentDate.ShouldBeEqualTo(_expectedResult);
            }

            private void Case_with_no_judgment_date()
            {
                _case = new Case
                {
                    Id = 1,
                    ControlNumber = "AGDTE"
                };
                _expectedResult = null;
            }

            private void Inactive_case()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.Judgment,
                    Inactive = true
                };
                _expectedResult = null;
            }

            private void Case_with_court_costs_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.CourtCostsJudgment
                };
                _expectedResult = null;
            }

            private void Case_with_take_nothing_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.TakeNothingJudgment
                };
                _expectedResult = null;
            }

            private void Case_with_suit_judgment()
            {
                _case = new Case
                {
                    Id = 1,
                    CauseNumber = "C1234",
                    JudgmentDate = new DateTime(2014, 2, 3),
                    JudgmentType = JudgmentType.Judgment
                };
                _expectedResult = _case.JudgmentDate;
            }
	    }

		[TestFixture]
		public class When_asked_for_the_Attorney_jurisdiction
		{
			private Case _case;
			private Jurisdiction _jurisdiction;
			private Jurisdiction _jurisdiction1;
			private Jurisdiction _jurisdiction2;
			private Jurisdiction _jurisdiction3;

			[SetUp]
			public void BeforeEachTest()
			{
				_jurisdiction1 = new Jurisdiction
				                 {
					                 Id = 1,
					                 JurisdictionCode = "L001"
				                 };

				_jurisdiction2 = new Jurisdiction
				                 {
					                 Id = 2,
					                 JurisdictionCode = "L002"
				                 };

				_jurisdiction3 = new Jurisdiction
				                 {
					                 Id = 3,
					                 JurisdictionCode = "L003"
				                 };
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_multiple_tracts_with_multiple_property_accounts()
			{
				Test.Given(_case)
					.When(Asked_to_get_jurisdiction)
					.With(Case_with_multiple_tract_with_multiple_property_accounts)
					.Should(Return_jurisdiction_of_the_first_property_account_of_the_first_tract)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_no_property_accounts()
			{
				Test.Given(_case)
					.When(Asked_to_get_jurisdiction)
					.With(Case_with_no_property_accounts)
					.Should(Return_empty_jurisdiction)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_one_tract_with_multiple_property_accounts()
			{
				Test.Given(_case)
					.When(Asked_to_get_jurisdiction)
					.With(Case_with_one_tract_with_multiple_property_accounts)
					.Should(Return_jurisdiction_of_the_first_property_account)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_one_tract_with_one_property_account()
			{
				Test.Given(_case)
					.When(Asked_to_get_jurisdiction)
					.With(Case_with_one_tract_with_one_property_account)
					.Should(Return_jurisdiction_of_the_property_account)
					.Verify();
			}

			private void Asked_to_get_jurisdiction()
			{
				_jurisdiction = _case.TryGetAttorneyJurisdiction();
			}

			private void Case_with_multiple_tract_with_multiple_property_accounts()
			{
				_case = new Case();
				var tract = NewTestObject.Tract(x => x.DisplayOrderNumber = 1);

				tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x => x.Jurisdiction = _jurisdiction1
					));
				_case.Tracts.Add(tract);
				tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x =>
						{
							x.Jurisdiction = new Jurisdiction
							                 {
								                 Id = 99,
								                 JurisdictionCode = "L99"
							                 };
							x.Inactive = true;
						}
					));
				_case.Tracts.Add(tract);

				var tract1 = NewTestObject.Tract(x => x.DisplayOrderNumber = 2);
				tract1.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x => x.Jurisdiction = _jurisdiction2
					));
				tract1.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x => x.Jurisdiction = _jurisdiction3
					));
				tract1.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x =>
						{
							x.Jurisdiction = new Jurisdiction
							                 {
								                 Id = 999,
								                 JurisdictionCode = "L999"
							                 };
							x.Inactive = true;
						}
					));
				_case.Tracts.Add(tract1);
			}

			private void Case_with_no_property_accounts()
			{
				_case = new Case();
				_case.Tracts.Add(NewTestObject.Tract());
			}

			private void Case_with_one_tract_with_multiple_property_accounts()
			{
				_case = new Case();
				var tract = NewTestObject.Tract();

				tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x => x.Jurisdiction = _jurisdiction1
					));
				tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x => x.Jurisdiction = _jurisdiction2
					));
				tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x => x.Jurisdiction = _jurisdiction3
					));
				tract.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount
					(
						x =>
						{
							x.Jurisdiction = new Jurisdiction
							                 {
								                 Id = 99,
								                 JurisdictionCode = "L99"
							                 };
							x.Inactive = true;
						}
					));
				_case.Tracts.Add(tract);
			}

			private void Case_with_one_tract_with_one_property_account()
			{
				_case = NewTestObject.Case
					(
						x => x.Tracts.Add(NewTestObject.Tract(
							y => y.TractPropertyAccounts.Add(NewTestObject.TractPropertyAccount(
								z => z.Jurisdiction = _jurisdiction1))))
					);
			}

			private void Return_empty_jurisdiction()
			{
                (_jurisdiction?.Id ?? 0).ShouldBeEqualTo(0);
			}

			private void Return_jurisdiction_of_the_first_property_account()
			{
				_jurisdiction1.ShouldBeEqualTo(_case.TryGetAttorneyJurisdiction());
			}

			private void Return_jurisdiction_of_the_first_property_account_of_the_first_tract()
			{
				_jurisdiction1.ShouldBeEqualTo(_case.TryGetAttorneyJurisdiction());
			}

			private void Return_jurisdiction_of_the_property_account()
			{
				_jurisdiction1.ShouldBeEqualTo(_case.TryGetAttorneyJurisdiction());
			}
		}

		[TestFixture]
		public class When_asked_for_the_Case_JudgmentType
		{
			[Test][Retry(2)]
			public void Given_a_Case_with_non_null_Judgment_date_and_non_null_JudgmentType__should_return_the_JudgmentType()
			{
				var @case = new Case
				            {
					            JudgmentDate = new DateTime(2013, 2, 12),
					            JudgmentType = JudgmentType.CourtCostsJudgment
				            };
				@case.JudgmentType.ShouldBeEqualTo(JudgmentType.CourtCostsJudgment);
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_non_null_Judgment_date_and_null_JudgmentType__should_return_Judgment()
			{
				var @case = new Case
				            {
					            JudgmentDate = new DateTime(2013, 2, 12),
					            JudgmentType = null
				            };
				@case.JudgmentType.ShouldBeEqualTo(JudgmentType.Judgment);
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_null_Judgment_date_and_non_null_JudgmentType__should_return_the_JudgmentType()
			{
				var @case = new Case
				            {
					            JudgmentDate = null,
					            JudgmentType = JudgmentType.CourtCostsJudgment
				            };
				@case.JudgmentType.ShouldBeEqualTo(JudgmentType.CourtCostsJudgment);
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_null_Judgment_date_and_null_JudgmentType__should_return_null()
			{
				var @case = new Case
				            {
					            JudgmentDate = null,
					            JudgmentType = null
				            };
				@case.JudgmentType.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_for_the_list_of_defendants
		{
			private Case _case;
			private IList<Defendant> _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_the_defendants_are_not_ordered_by_display_order_number()
			{
				Test.Verify(
					with_defendants_that_are_not_ordered_by_display_order_number,
					when_asked_for_the_list_of_defendants,
					should_return_the_defendants_ordered_by_display_order_number
					);
			}

			private void should_return_the_defendants_ordered_by_display_order_number()
			{
				_result[0].Id.ShouldBeEqualTo(1);
				_result[1].Id.ShouldBeEqualTo(2);
				_result[2].Id.ShouldBeEqualTo(3);
			}

			private void when_asked_for_the_list_of_defendants()
			{
				_result = _case.Defendants;
			}

			private void with_defendants_that_are_not_ordered_by_display_order_number()
			{
				var defendant3 = new Defendant
				                 {
					                 Name = "mary",
					                 Id = 3
				                 };
				var defendant1 = new Defendant
				                 {
					                 Name = "john",
					                 Id = 1
				                 };
				var defendant2 = new Defendant
				                 {
					                 Name = "luke",
					                 Id = 2
				                 };
				_case.Defendants.Add(defendant3);
				_case.Defendants.Add(defendant1);
				_case.Defendants.Add(defendant2);
				defendant1.DisplayOrderNumber = 1;
				defendant2.DisplayOrderNumber = 2;
				defendant3.DisplayOrderNumber = 3;
			}
		}

		[TestFixture]
		public class When_asked_if_a_Case_has_a_judgment
		{
			[Test][Retry(2)]
			public void Given_a_Case_with_non_null_Judgment_date_and_non_null_JudgmentType__should_return_true()
			{
				var @case = new Case
				            {
					            JudgmentDate = new DateTime(2013, 2, 12),
					            JudgmentType = JudgmentType.Judgment
				            };
				@case.HasJudgment.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_non_null_Judgment_date_and_null_JudgmentType__should_return_true()
			{
				var @case = new Case
				            {
					            JudgmentDate = new DateTime(2013, 2, 12),
					            JudgmentType = null
				            };
				@case.HasJudgment.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_null_Judgment_date_and_non_null_JudgmentType__should_return_false()
			{
				var @case = new Case
				            {
					            JudgmentDate = null,
					            JudgmentType = JudgmentType.Judgment
				            };
				@case.HasJudgment.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_null_Judgment_date_and_null_JudgmentType__should_return_false()
			{
				var @case = new Case
				            {
					            JudgmentDate = null,
					            JudgmentType = null
				            };
				@case.HasJudgment.ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_if_the_Plaintiffs_are_locked
		{
			private Case _case;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_the_cause_number_is_empty_and_the_file_date_is_non_null()
			{
				Test.Verify(
					with_an_empty_cause_number,
					with_a_non_null_file_date,
					when_asked_if_the_Plaintiffs_are_locked,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_cause_number_is_empty_and_the_file_date_is_null()
			{
				Test.Verify(
					with_an_empty_cause_number,
					with_a_null_file_date,
					when_asked_if_the_Plaintiffs_are_locked,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_cause_number_is_non_empty_and_the_file_date_is_non_null()
			{
				Test.Verify(
					with_a_non_empty_cause_number,
					with_a_non_null_file_date,
					when_asked_if_the_Plaintiffs_are_locked,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_the_cause_number_is_non_empty_and_the_file_date_is_null()
			{
				Test.Verify(
					with_a_non_empty_cause_number,
					with_a_null_file_date,
					when_asked_if_the_Plaintiffs_are_locked,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_cause_number_is_null_and_the_file_date_is_non_null()
			{
				Test.Verify(
					with_a_null_cause_number,
					with_a_non_null_file_date,
					when_asked_if_the_Plaintiffs_are_locked,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_cause_number_is_null_and_the_file_date_is_null()
			{
				Test.Verify(
					with_a_null_cause_number,
					with_a_null_file_date,
					when_asked_if_the_Plaintiffs_are_locked,
					should_return_false
					);
			}

			private void should_return_false()
			{
				_result.ShouldBeFalse();
			}

			private void should_return_true()
			{
				_result.ShouldBeTrue();
			}

			private void when_asked_if_the_Plaintiffs_are_locked()
			{
				_result = _case.ArePlaintiffsLocked;
			}

			private void with_a_non_empty_cause_number()
			{
				_case.CauseNumber = "cause6";
			}

			private void with_a_non_null_file_date()
			{
				_case.FileDate = new DateTime(2010, 7, 27);
			}

			private void with_a_null_cause_number()
			{
				_case.CauseNumber = null;
			}

			private void with_a_null_file_date()
			{
				_case.FileDate = null;
			}

			private void with_an_empty_cause_number()
			{
				_case.CauseNumber = "";
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_case_event
		{
			private Case _case;
			private CaseEvent _caseEvent;
			private int _preCallCaseEventCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_a_case_event_object_that_is_already_in_the_case_event_list()
			{
				Test.Given(_case)
					.When(Adding_a_case_event)
					.With(A_non_null_case_event)
					.With(The_case_event_object_already_in_the_case_event_list)
					.Should(Not_add_the_case_event_to_the_case_event_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_event_that_is_equal_to_one_that_is_already_in_the_case_event_list()
			{
				Test.Given(_case)
					.When(Adding_a_case_event)
					.With(A_non_null_case_event)
					.With(A_case_event_that_is_equal_to_one_that_is_already_in_the_case_event_list)
					.Should(Not_add_the_case_event_to_the_case_event_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_case_event()
			{
				Test.Given(_case)
					.When(Adding_a_case_event)
					.With(A_non_null_case_event)
					.Should(Add_the_case_event_to_the_case_event_list)
					.Should(Set_the_case_property_on_the_case_event_to_the_containing_case)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_case_event()
			{
				Test.Given(_case)
					.When(Adding_a_case_event)
					.With(A_null_case_event)
					.Should(Not_add_the_case_event_to_the_case_event_list)
					.Verify();
			}

			private void A_case_event_that_is_equal_to_one_that_is_already_in_the_case_event_list()
			{
				var otherCaseEvent = _caseEvent.MapTo<CaseEvent>();
				_case.CaseHistory.Add(otherCaseEvent);
				_case.CaseHistory.Count.ShouldBeEqualTo(1);
			}

			private void A_non_null_case_event()
			{
				_caseEvent = new CaseEvent
				             {
					             Event = SuitCaseEventType.CaseCreated,
					             EventDate = new DateTime(2011, 4, 1)
				             };
			}

			private void A_null_case_event()
			{
				_caseEvent = null;
			}

			private void Add_the_case_event_to_the_case_event_list()
			{
				_case.CaseHistory.Count.ShouldBeEqualTo(_preCallCaseEventCount + 1);
			}

			private void Adding_a_case_event()
			{
				_preCallCaseEventCount = _case.CaseHistory.Count;
				_case.CaseHistory.Add(_caseEvent);
			}

			private void Not_add_the_case_event_to_the_case_event_list()
			{
				_case.CaseHistory.Count.ShouldBeEqualTo(_preCallCaseEventCount);
			}

			private void Set_the_case_property_on_the_case_event_to_the_containing_case()
			{
				_case.CaseHistory.ForEach(x => x.Case.ShouldBeSameInstanceAs(_case));
			}

			private void The_case_event_object_already_in_the_case_event_list()
			{
				_case.CaseHistory.Add(_caseEvent);
				_case.CaseHistory.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_case_fee
		{
			private Case _case;
			private CaseFee _caseFee;
			private int _preCallCaseFeeCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_a_case_fee_object_that_is_already_in_the_case_fee_list()
			{
				Test.Given(_case)
					.When(Adding_a_case_fee)
					.With(A_non_null_case_fee)
					.With(The_case_fee_object_already_in_the_case_fee_list)
					.Should(Not_add_the_case_fee_to_the_case_fee_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_fee_that_is_equal_to_one_that_is_already_in_the_case_fee_list()
			{
				Test.Given(_case)
					.When(Adding_a_case_fee)
					.With(A_non_null_case_fee)
					.With(A_case_fee_that_is_equal_to_one_that_is_already_in_the_case_fee_list)
					.Should(Not_add_the_case_fee_to_the_case_fee_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_case_fee()
			{
				Test.Given(_case)
					.When(Adding_a_case_fee)
					.With(A_non_null_case_fee)
					.Should(Add_the_case_fee_to_the_case_fee_list)
					.Should(Set_the_case_property_on_the_case_fee_to_the_containing_case)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_case_fee()
			{
				Test.Given(_case)
					.When(Adding_a_case_fee)
					.With(A_null_case_fee)
					.Should(Not_add_the_case_fee_to_the_case_fee_list)
					.Verify();
			}

			private void A_case_fee_that_is_equal_to_one_that_is_already_in_the_case_fee_list()
			{
				var otherCaseFee = _caseFee.MapTo<CaseFee>();
				_case.CaseFees.Add(otherCaseFee);
				_case.CaseFees.Count.ShouldBeEqualTo(1);
			}

			private void A_non_null_case_fee()
			{
				_caseFee = new CaseFee
				           {
					           Type = SuitCaseFeeType.CourtCosts
				           };
			}

			private void A_null_case_fee()
			{
				_caseFee = null;
			}

			private void Add_the_case_fee_to_the_case_fee_list()
			{
				_case.CaseFees.Count.ShouldBeEqualTo(_preCallCaseFeeCount + 1);
			}

			private void Adding_a_case_fee()
			{
				_preCallCaseFeeCount = _case.CaseFees.Count;
				_case.CaseFees.Add(_caseFee);
			}

			private void Not_add_the_case_fee_to_the_case_fee_list()
			{
				_case.CaseFees.Count.ShouldBeEqualTo(_preCallCaseFeeCount);
			}

			private void Set_the_case_property_on_the_case_fee_to_the_containing_case()
			{
				_case.CaseFees.ForEach(x => x.Case.ShouldBeSameInstanceAs(_case));
			}

			private void The_case_fee_object_already_in_the_case_fee_list()
			{
				_case.CaseFees.Add(_caseFee);
				_case.CaseFees.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_defendant
		{
			private Case _case;
			private Defendant _defendant;
			private int _preCallDefendantCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_object_that_is_already_in_the_defendant_list()
			{
				Test.Given(_case)
					.When(Adding_a_defendant)
					.With(A_non_null_defendant)
					.With(The_defendant_object_already_in_the_defendant_list)
					.Should(Not_add_the_defendant_to_the_defendant_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_is_equal_to_one_that_is_already_in_the_defendant_list()
			{
				Test.Given(_case)
					.When(Adding_a_defendant)
					.With(A_non_null_defendant)
					.With(A_defendant_that_is_equal_to_one_that_is_already_in_the_defendant_list)
					.Should(Not_add_the_defendant_to_the_defendant_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_defendant()
			{
				Test.Given(_case)
					.When(Adding_a_defendant)
					.With(A_non_null_defendant)
					.Should(Add_the_defendant_to_the_defendant_list)
					.Should(Set_the_case_property_on_the_defendant_to_the_containing_case)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_defendant()
			{
				Test.Given(_case)
					.When(Adding_a_defendant)
					.With(A_null_defendant)
					.Should(Not_add_the_defendant_to_the_defendant_list)
					.Verify();
			}

			private void A_defendant_that_is_equal_to_one_that_is_already_in_the_defendant_list()
			{
				var otherDefendant = _defendant.MapTo<Defendant>();
				_case.Defendants.Add(otherDefendant);
				_case.Defendants.Count.ShouldBeEqualTo(1);
			}

			private void A_non_null_defendant()
			{
				_defendant = new Defendant
				             {
					             Name = "D1"
				             };
			}

			private void A_null_defendant()
			{
				_defendant = null;
			}

			private void Add_the_defendant_to_the_defendant_list()
			{
				_case.Defendants.Count.ShouldBeEqualTo(_preCallDefendantCount + 1);
			}

			private void Adding_a_defendant()
			{
				_preCallDefendantCount = _case.Defendants.Count;
				_case.Defendants.Add(_defendant);
			}

			private void Not_add_the_defendant_to_the_defendant_list()
			{
				_case.Defendants.Count.ShouldBeEqualTo(_preCallDefendantCount);
			}

			private void Set_the_case_property_on_the_defendant_to_the_containing_case()
			{
				_case.Defendants.ForEach(x => x.Case.ShouldBeSameInstanceAs(_case));
			}

			private void The_defendant_object_already_in_the_defendant_list()
			{
				_case.Defendants.Add(_defendant);
				_case.Defendants.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_party
		{
			private Case _case;
			private Party _party;
			private int _preCallPartyCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_a_Plaintiff_and_an_Intervenor_with_the_same_name_is_already_in_the_party_list()
			{
				Test.Verify(
					with_a_non_null_plaintiff,
					with_an_intervenor_with_the_same_natural_keys_is_already_in_the_party_list,
					when_adding_a_party,
					should_add_the_party_to_the_party_list);
			}

			[Test][Retry(2)]
			public void Given_a_non_null_party()
			{
				Test.Verify(
					with_a_non_null_plaintiff,
					when_adding_a_party,
					should_add_the_party_to_the_party_list,
					should_set_the_case_property_on_the_party_to_the_containing_case);
			}

			[Test][Retry(2)]
			public void Given_a_null_party()
			{
				Test.Verify(
					with_a_null_party,
					when_adding_a_party,
					should_not_add_the_party_to_the_party_list);
			}

			[Test][Retry(2)]
			public void Given_a_party_object_that_is_already_in_the_party_list()
			{
				Test.Verify(
					with_a_non_null_plaintiff,
					with_the_same_party_object_already_in_the_party_list,
					when_adding_a_party,
					should_not_add_the_party_to_the_party_list);
			}

			[Test][Retry(2)]
			public void Given_a_party_that_is_equal_to_one_that_is_already_in_the_party_list()
			{
				Test.Verify(
					with_a_non_null_plaintiff,
					with_a_party_that_is_equal_to_one_that_is_already_in_the_party_list,
					when_adding_a_party,
					should_not_add_the_party_to_the_party_list);
			}

			private void should_add_the_party_to_the_party_list()
			{
				_case.Parties.Count.ShouldBeEqualTo(_preCallPartyCount + 1);
			}

			private void should_not_add_the_party_to_the_party_list()
			{
				_case.Parties.Count.ShouldBeEqualTo(_preCallPartyCount);
			}

			private void should_set_the_case_property_on_the_party_to_the_containing_case()
			{
				_case.Parties.ForEach(x => x.Case.ShouldBeSameInstanceAs(_case));
			}

			private void when_adding_a_party()
			{
				_preCallPartyCount = _case.Parties.Count;
				_case.Parties.Add(_party);
			}

			private void with_a_non_null_plaintiff()
			{
				_party = new Party
				         {
					         PartyType = SuitCaseEntityType.Plaintiff,
					         Name = "Bob"
				         };
			}

			private void with_a_null_party()
			{
				_party = null;
			}

			private void with_a_party_that_is_equal_to_one_that_is_already_in_the_party_list()
			{
				var equalParty = _party.MapTo<Party>();
				_case.Parties.Add(equalParty);
				_case.Parties.Count.ShouldBeEqualTo(1);
			}

			private void with_an_intervenor_with_the_same_natural_keys_is_already_in_the_party_list()
			{
				var equalParty = _party.MapTo<Party>();
				equalParty.PartyType = SuitCaseEntityType.Intervenor;
				_case.Parties.Add(equalParty);
				_case.Parties.Count.ShouldBeEqualTo(1);
			}

			private void with_the_same_party_object_already_in_the_party_list()
			{
				_case.Parties.Add(_party);
				_case.Parties.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_tract
		{
			private Case _case;
			private int _preCallTractCount;
			private Tract _tract;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_tract()
			{
				Test.Given(_case)
					.When(Adding_a_tract)
					.With(A_non_null_tract)
					.Should(Add_the_tract_to_the_tract_list)
					.Should(Set_the_case_property_on_the_tract_to_the_containing_case)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_tract()
			{
				Test.Given(_case)
					.When(Adding_a_tract)
					.With(A_null_tract)
					.Should(Not_add_the_tract_to_the_tract_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_object_that_is_already_in_the_tract_list()
			{
				Test.Given(_case)
					.When(Adding_a_tract)
					.With(A_non_null_tract)
					.With(The_tract_object_already_in_the_tract_list)
					.Should(Not_add_the_tract_to_the_tract_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_that_is_equal_to_the_one_that_is_already_in_the_tract_list()
			{
				Test.Given(_case)
					.When(Adding_a_tract)
					.With(A_non_null_tract)
					.With(A_tract_that_is_equal_to_the_one_that_is_already_in_the_tract_list)
					.Should(Not_add_the_tract_to_the_tract_list)
					.Verify();
			}

			private void A_non_null_tract()
			{
				_tract = NewTestObject.Tract();
			}

			private void A_null_tract()
			{
				_tract = null;
			}

			private void A_tract_that_is_equal_to_the_one_that_is_already_in_the_tract_list()
			{
				var otherTract = _tract.MapTo<Tract>();
				_case.Tracts.Add(otherTract);
				_case.Tracts.Count.ShouldBeEqualTo(1);
			}

			private void Add_the_tract_to_the_tract_list()
			{
				_case.Tracts.Count.ShouldBeEqualTo(_preCallTractCount + 1);
			}

			private void Adding_a_tract()
			{
				_preCallTractCount = _case.Tracts.Count;
				_case.Tracts.Add(_tract);
			}

			private void Not_add_the_tract_to_the_tract_list()
			{
				_case.Tracts.Count.ShouldBeEqualTo(_preCallTractCount);
			}

			private void Set_the_case_property_on_the_tract_to_the_containing_case()
			{
				_case.Tracts.ForEach(x => x.Case.ShouldBeSameInstanceAs(_case));
			}

			private void The_tract_object_already_in_the_tract_list()
			{
				_case.Tracts.Add(_tract);
				_case.Tracts.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_an_answer
		{
			private Answer _answer;
			private Case _case;
			private int _preCallAnswerCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_answer()
			{
				Test.Given(_case)
					.When(Adding_an_answer)
					.With(A_non_null_answer)
					.Should(Add_the_answer_to_the_answer_list)
					.Should(Set_the_case_property_on_the_answer_to_the_containing_case)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_answer()
			{
				Test.Given(_case)
					.When(Adding_an_answer)
					.With(A_null_answer)
					.Should(Not_add_the_answer_to_the_answer_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_answer_that_is_already_in_the_answer_list()
			{
				Test.Given(_case)
					.When(Adding_an_answer)
					.With(A_non_null_answer)
					.With(The_answer_already_in_the_answer_list)
					.Should(Not_add_the_answer_to_the_answer_list)
					.Verify();
			}

			private void A_non_null_answer()
			{
				_answer = new Answer();
			}

			private void A_null_answer()
			{
				_answer = null;
			}

			private void Add_the_answer_to_the_answer_list()
			{
				_case.Answers.Count.ShouldBeEqualTo(_preCallAnswerCount + 1);
			}

			private void Adding_an_answer()
			{
				_preCallAnswerCount = _case.Answers.Count;
				_case.Answers.Add(_answer);
			}

			private void Not_add_the_answer_to_the_answer_list()
			{
				_case.Answers.Count.ShouldBeEqualTo(_preCallAnswerCount);
			}

			private void Set_the_case_property_on_the_answer_to_the_containing_case()
			{
				_case.Answers.ForEach(x => x.Case.ShouldBeSameInstanceAs(_case));
			}

			private void The_answer_already_in_the_answer_list()
			{
				_case.Answers.Add(_answer);
				_case.Answers.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_get_case_status
		{
			private Case _case;
			private CaseEvent _caseStatus;
			private DateTime _eventDate;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
				        {
					        Id = 1
				        };
				_eventDate = DateTime.Now;
			}

			[Test][Retry(2)]
			public void Given_judgment_removed_as_the_last_case_event()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_status)
					.With(Judgment_removed_as_the_last_case_event)
					.Should(Return_suit_filed_case_status)
					.Should(Return_event_date)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_judgment_taken_as_the_last_case_event()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_status)
					.With(Judgment_taken_as_the_last_case_event)
					.Should(Return_judgment_taken_case_status)
					.Should(Return_event_date)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_no_case_events()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_status)
					.With(No_case_events)
					.Should(Return_empty_case_status)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_suit_filed_as_the_last_case_event()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_status)
					.With(Suit_filed_as_the_last_case_event)
					.Should(Return_suit_filed_case_status)
					.Should(Return_event_date)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_suit_removed_and_judgment_removed_as_the_last_case_events()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_status)
					.With(Suit_removed_as_the_last_case_event)
					.With(Judgment_removed_as_the_last_case_event)
					.Should(Return_case_created_case_status)
					.Should(Return_event_date)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_suit_removed_as_the_last_case_event()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_status)
					.With(Suit_removed_as_the_last_case_event)
					.Should(Return_case_created_case_status)
					.Should(Return_event_date)
					.Verify();
			}

			private void Asked_to_get_case_status()
			{
				_caseStatus = _case.LastCaseEvent;
			}

			private void Judgment_removed_as_the_last_case_event()
			{
				Judgment_taken_as_the_last_case_event();
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(50));
				_case.CaseHistory.Add(new CaseEvent
				                      {
					                      Id = 4,
					                      Event = SuitCaseEventType.JudgmentRemoved,
					                      EventDate = _eventDate,
					                      CreateDate = DateTime.Now
				                      });
			}

			private void Judgment_taken_as_the_last_case_event()
			{
				Suit_filed_as_the_last_case_event();
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(50));
				_case.CaseHistory.Add(new CaseEvent
				                      {
					                      Id = 3,
					                      Event = SuitCaseEventType.JudgmentTaken,
					                      EventDate = _eventDate,
					                      CreateDate = DateTime.Now
				                      });
			}

			private static void No_case_events()
			{
			}

			private void Return_case_created_case_status()
			{
				_caseStatus.Event.ShouldBeEqualTo(SuitCaseEventType.CaseCreated);
			}

			private void Return_empty_case_status()
			{
				_caseStatus.ShouldBeNull();
			}

			private void Return_event_date()
			{
				_caseStatus.EventDate.ShouldBeEqualTo(_eventDate);
			}

			private void Return_judgment_taken_case_status()
			{
				_caseStatus.Event.ShouldBeEqualTo(SuitCaseEventType.JudgmentTaken);
			}

			private void Return_suit_filed_case_status()
			{
				_caseStatus.Event.ShouldBeEqualTo(SuitCaseEventType.SuitFiled);
			}

			private void Suit_filed_as_the_last_case_event()
			{
				_case.CaseHistory.Add(new CaseEvent
				                      {
					                      Id = 1,
					                      Event = SuitCaseEventType.CaseCreated,
					                      EventDate = _eventDate,
					                      CreateDate = DateTime.Now
				                      });
				_case.CaseHistory.Add(new CaseEvent
				                      {
					                      Id = 2,
					                      Event = SuitCaseEventType.SuitFiled,
					                      EventDate = _eventDate,
					                      CreateDate = DateTime.Now
				                      });
			}

			private void Suit_removed_as_the_last_case_event()
			{
				Suit_filed_as_the_last_case_event();
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(50));
				_case.CaseHistory.Add(new CaseEvent
				                      {
					                      Id = 3,
					                      Event = SuitCaseEventType.SuitRemoved,
					                      EventDate = _eventDate,
					                      CreateDate = DateTime.Now
				                      });
			}
		}

		[TestFixture]
		public class When_asked_to_get_filing_court_details
		{
			private Case _case;
			private County _filingCounty;
			private StateCourt _filingCourt;
			private string _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
				        {
					        Id = 1
				        };

				_filingCounty = new County
				                {
					                Id = 2,
					                Name = "Anderson"
				                };
				_filingCourt = new StateCourt
				               {
					               CourtNumber = "C1234",
					               Id = 2
				               };
				_filingCourt.Counties.Add(_filingCounty);
			}

			[Test][Retry(2)]
			public void Given_case_with_county_court_at_law()
			{
				Test.Given(_case)
					.When(Asked_to_get_filing_court_details)
					.With(Case_with_county_court_at_law)
					.Should(return_county_court_at_law_details)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_case_with_district_court()
			{
				Test.Given(_case)
					.When(Asked_to_get_filing_court_details)
					.With(Case_with_district_court)
					.Should(return_district_court_details)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_case_with_no_filing_county()
			{
				Test.Given(_case)
					.When(Asked_to_get_filing_court_details)
					.With(Case_with_no_filing_county)
					.Should(return_empty_string)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_case_with_no_filing_court()
			{
				Test.Given(_case)
					.When(Asked_to_get_filing_court_details)
					.With(Case_with_no_filing_court)
					.Should(return_filing_county_only)
					.Verify();
			}

			private void Asked_to_get_filing_court_details()
			{
				_result = _case.FilingCourtDetails;
			}

			private void Case_with_county_court_at_law()
			{
				Case_with_no_filing_court();
				_filingCourt.CourtType = CourtType.CountyCourtAtLaw;
				_case.FilingCourtType = _filingCourt.CourtType;
				_case.FilingCourt = _filingCourt;
			}

			private void Case_with_district_court()
			{
				Case_with_no_filing_court();
				_filingCourt.CourtType = CourtType.District;
				_case.FilingCourtType = _filingCourt.CourtType;
				_case.FilingCourt = _filingCourt;
			}

			private static void Case_with_no_filing_county()
			{
			}

			private void Case_with_no_filing_court()
			{
				_case = new Case
				        {
					        FilingCounty = _filingCounty
				        };
			}

			private void return_county_court_at_law_details()
			{
				_result.ShouldBeEqualTo($"County Court At Law No. {_filingCourt.CourtNumber}, {_filingCounty.Name} County, Texas");
			}

			private void return_district_court_details()
			{
				_result.ShouldBeEqualTo($"{_filingCourt.CourtNumber} Judicial District, {_filingCounty.Name} County, Texas");
			}

			private void return_empty_string()
			{
				_result.ShouldBeEqualTo("");
			}

			private void return_filing_county_only()
			{
				_result.ShouldBeEqualTo($"{_filingCounty.Name} County, Texas");
			}
		}

		[TestFixture]
		public class When_asked_to_remove_a_defendant
		{
			private Case _case;
			private int _defendantId;
			private Defendant _defendantToBeDeleted;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
				        {
					        Id = 1
				        };
			}

			[Test][Retry(2)]
			public void Given_a_defendant_that_has_the_lowest_display_order_number()
			{
				Test.Verify(
					with_a_defendant_that_has_the_lowest_display_order_number,
					when_asked_to_remove_the_defendant,
					should_remove_the_defendant_from_the_case,
					should_update_the_display_order_numbers_of_the_remaining_defendants
					);
			}

			private void should_remove_the_defendant_from_the_case()
			{
				_case.Defendants.Contains(_defendantToBeDeleted).ShouldBeFalse();
			}

			private void should_update_the_display_order_numbers_of_the_remaining_defendants()
			{
				_case.Defendants.First().DisplayOrderNumber.ShouldBeEqualTo(1);
			}

			private void when_asked_to_remove_the_defendant()
			{
				_case.Defendants.Remove(_defendantToBeDeleted);
			}

			private void with_a_defendant_that_has_the_lowest_display_order_number()
			{
				_defendantId = 6;
				_defendantToBeDeleted = new Defendant
				                        {
					                        Id = _defendantId,
					                        Case = _case
				                        };
				_case.Defendants.Add(_defendantToBeDeleted);
				_case.Defendants.Add(new Defendant
				                     {
					                     Id = 4,
					                     Case = _case
				                     });
			}
		}
	}
}