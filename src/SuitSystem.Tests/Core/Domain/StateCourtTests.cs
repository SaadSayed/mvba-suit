using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class StateCourtTests
	{
		[TestFixture]
		public class When_asked_to_add_a_county
		{
			private County _county;
			private int _preCallCountyCount;
			private StateCourt _stateCourt;

			[SetUp]
			public void BeforeEachTest()
			{
				_stateCourt = new StateCourt();
			}

			[Test][Retry(2)]
			public void Given_a_county_that_is_already_in_the_county_list()
			{
				Test.Given(_stateCourt)
					.When(Adding_a_county)
					.With(A_non_null_county)
					.With(The_county_already_in_the_county_list)
					.Should(Not_add_the_county_to_the_county_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_county()
			{
				Test.Given(_stateCourt)
					.When(Adding_a_county)
					.With(A_non_null_county)
					.Should(Add_the_county_to_the_county_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_county()
			{
				Test.Given(_stateCourt)
					.When(Adding_a_county)
					.With(A_null_county)
					.Should(Not_add_the_county_to_the_county_list)
					.Verify();
			}

			private void A_non_null_county()
			{
				_county = new County
					{
						Name = "Williamson"
					};
			}

			private void A_null_county()
			{
				_county = null;
			}

			private void Add_the_county_to_the_county_list()
			{
				_stateCourt.Counties.Count.ShouldBeEqualTo(_preCallCountyCount + 1);
			}

			private void Adding_a_county()
			{
				_preCallCountyCount = _stateCourt.Counties.Count;
				_stateCourt.Counties.Add(_county);
			}

			private void Not_add_the_county_to_the_county_list()
			{
				_stateCourt.Counties.Count.ShouldBeEqualTo(_preCallCountyCount);
			}

			private void The_county_already_in_the_county_list()
			{
				_stateCourt.Counties.Add(_county);
				_stateCourt.Counties.Count.ShouldBeEqualTo(1);
			}
		}
	}
}