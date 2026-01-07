using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class Tests
	{
		[TestFixture]
		public class When_asked_to_add_a_collectable_Jurisdiction
		{
			private Jurisdiction _collectableJurisdiction;
			private County _county;
			private int _preCallJurisdictionCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_county = new County();
			}

			[Test][Retry(2)]
			public void Given_a_collectable_Jurisdiction_that_is_already_in_the_collectable_Jurisdiction_list()
			{
				Test.Given(_county)
					.When(Adding_a_collectable_Jurisdiction)
					.With(A_non_null_collectable_Jurisdiction)
					.With(The_collectable_Jurisdiction_already_in_the_collectable_Jurisdiction_list)
					.Should(Not_add_the_court_to_the_collectable_Jurisdiction_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_collectable_Jurisdiction()
			{
				Test.Given(_county)
					.When(Adding_a_collectable_Jurisdiction)
					.With(A_non_null_collectable_Jurisdiction)
					.Should(Add_the_court_to_the_collectable_Jurisdiction_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_collectable_Jurisdiction()
			{
				Test.Given(_county)
					.When(Adding_a_collectable_Jurisdiction)
					.With(A_null_collectable_Jurisdiction)
					.Should(Not_add_the_court_to_the_collectable_Jurisdiction_list)
					.Verify();
			}

			private void A_non_null_collectable_Jurisdiction()
			{
				_collectableJurisdiction = new Jurisdiction
					{
						JurisdictionCode = "6a"
					};
			}

			private void A_null_collectable_Jurisdiction()
			{
				_collectableJurisdiction = null;
			}

			private void Add_the_court_to_the_collectable_Jurisdiction_list()
			{
				_county.CollectableJurisdictions.Count.ShouldBeEqualTo(_preCallJurisdictionCount + 1);
			}

			private void Adding_a_collectable_Jurisdiction()
			{
				_preCallJurisdictionCount = _county.CollectableJurisdictions.Count;
				_county.CollectableJurisdictions.Add(_collectableJurisdiction);
			}

			private void Not_add_the_court_to_the_collectable_Jurisdiction_list()
			{
				_county.CollectableJurisdictions.Count.ShouldBeEqualTo(_preCallJurisdictionCount);
			}

			private void The_collectable_Jurisdiction_already_in_the_collectable_Jurisdiction_list()
			{
				_county.CollectableJurisdictions.Add(_collectableJurisdiction);
				_county.CollectableJurisdictions.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_state_court
		{
			private County _county;
			private int _preCallCourtCount;
			private StateCourt _stateCourt;

			[SetUp]
			public void BeforeEachTest()
			{
				_county = new County();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_state_court()
			{
				Test.Given(_county)
					.When(Adding_a_state_court)
					.With(A_non_null_state_court)
					.Should(Add_the_court_to_the_state_court_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_state_court()
			{
				Test.Given(_county)
					.When(Adding_a_state_court)
					.With(A_null_state_court)
					.Should(Not_add_the_court_to_the_state_court_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_state_court_that_is_already_in_the_state_court_list()
			{
				Test.Given(_county)
					.When(Adding_a_state_court)
					.With(A_non_null_state_court)
					.With(The_state_court_already_in_the_state_court_list)
					.Should(Not_add_the_court_to_the_state_court_list)
					.Verify();
			}

			private void A_non_null_state_court()
			{
				_stateCourt = new StateCourt
					{
						CourtNumber = "6a"
					};
			}

			private void A_null_state_court()
			{
				_stateCourt = null;
			}

			private void Add_the_court_to_the_state_court_list()
			{
				_county.Courts.Count.ShouldBeEqualTo(_preCallCourtCount + 1);
			}

			private void Adding_a_state_court()
			{
				_preCallCourtCount = _county.Courts.Count;
				_county.Courts.Add(_stateCourt);
			}

			private void Not_add_the_court_to_the_state_court_list()
			{
				_county.Courts.Count.ShouldBeEqualTo(_preCallCourtCount);
			}

			private void The_state_court_already_in_the_state_court_list()
			{
				_county.Courts.Add(_stateCourt);
				_county.Courts.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_clerk
		{
			private County _county;
			private Clerk _inputClerk;
			private int _preCallClerkCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_county = new County();
			}

			[Test][Retry(2)]
			public void Given_a_clerk_already_in_clerk_list()
			{
				Test.Given(_county)
					.When(when_adding_a_clerk)
					.With(a_non_null_clerk)
					.With(a_clerk_already_in_clerk_list)
					.Should(not_add_clerk_to_clerk_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_clerk()
			{
				Test.Given(_county)
					.When(when_adding_a_clerk)
					.With(a_non_null_clerk)
					.Should(add_clerk_to_clerk_list)
					.Should(set_county_property_on_clerk_to_itself)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_clerk()
			{
				Test.Given(_county)
					.When(when_adding_a_clerk)
					.With(a_null_clerk)
					.Should(not_add_clerk_to_clerk_list)
					.Verify();
			}

			private void a_clerk_already_in_clerk_list()
			{
				_county.Clerks.Add(_inputClerk);
				_county.Clerks.Count.ShouldBeEqualTo(1);
			}

			private void a_non_null_clerk()
			{
				_inputClerk = new Clerk
					{
						County = new County(),
						ClerkType = ClerkType.DistrictClerk
					};
			}

			private void a_null_clerk()
			{
				_inputClerk = null;
			}

			private void add_clerk_to_clerk_list()
			{
				_county.Clerks.Count.ShouldBeEqualTo(_preCallClerkCount + 1);
			}

			private void not_add_clerk_to_clerk_list()
			{
				_county.Clerks.Count.ShouldBeEqualTo(_preCallClerkCount);
			}

			private void set_county_property_on_clerk_to_itself()
			{
				ReferenceEquals(_inputClerk.County, _county).ShouldBeTrue();
			}

			private void when_adding_a_clerk()
			{
				_preCallClerkCount = _county.Clerks.Count;
				_county.Clerks.Add(_inputClerk);
			}
		}

		[TestFixture]
		public class When_asked_to_add_newspaper
		{
			private County _county;
			private Newspaper _inputNewspaper;
			private int _preCallNewspaperCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_county = new County();
			}

			[Test][Retry(2)]
			public void Given_a_newspaper_already_in_newspaper_list()
			{
				Test.Given(_county)
					.When(when_adding_a_newspaper)
					.With(a_non_null_newspaper)
					.With(a_newspaper_already_in_newspaper_list)
					.Should(not_add_newspaper_to_newspaper_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_newspaper()
			{
				Test.Given(_county)
					.When(when_adding_a_newspaper)
					.With(a_non_null_newspaper)
					.Should(add_newspaper_to_newspaper_list)
					.Should(set_county_property_on_newspaper_to_itself)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_newspaper()
			{
				Test.Given(_county)
					.When(when_adding_a_newspaper)
					.With(a_null_newspaper)
					.Should(not_add_newspaper_to_newspaper_list)
					.Verify();
			}

			private void a_newspaper_already_in_newspaper_list()
			{
				_county.Newspapers.Add(_inputNewspaper);
				_county.Newspapers.Count.ShouldBeEqualTo(1);
			}

			private void a_non_null_newspaper()
			{
				_inputNewspaper = new Newspaper
					{
						Name = "Bob"
					};
			}

			private void a_null_newspaper()
			{
				_inputNewspaper = null;
			}

			private void add_newspaper_to_newspaper_list()
			{
				_county.Newspapers.Count.ShouldBeEqualTo(_preCallNewspaperCount + 1);
			}

			private void not_add_newspaper_to_newspaper_list()
			{
				_county.Newspapers.Count.ShouldBeEqualTo(_preCallNewspaperCount);
			}

			private void set_county_property_on_newspaper_to_itself()
			{
				ReferenceEquals(_inputNewspaper.County, _county).ShouldBeTrue();
			}

			private void when_adding_a_newspaper()
			{
				_preCallNewspaperCount = _county.Newspapers.Count;
				_county.Newspapers.Add(_inputNewspaper);
			}
		}
	}
}