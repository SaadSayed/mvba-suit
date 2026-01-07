using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class JurisdictionTests
	{
		[TestFixture]
		public class When_asked_if_Lis_Pendens_is_generated
		{
			private Jurisdiction _jurisdiction;
			private bool _result;

			[Test][Retry(2)]
			public void Given_a_Jurisdiction_where_the_value_is_false()
			{
				Test.Verify(
					with_a_new_Jurisdiction,
					where_the_value_is_false,
					when_asked_if_Lis_Pendens_is_generated,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_a_Jurisdiction_where_the_value_is_true()
			{
				Test.Verify(
					with_a_new_Jurisdiction,
					where_the_value_is_true,
					when_asked_if_Lis_Pendens_is_generated,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_a_new_Jurisdiction()
			{
				Test.Verify(
					with_a_new_Jurisdiction,
					when_asked_if_Lis_Pendens_is_generated,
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

			private void when_asked_if_Lis_Pendens_is_generated()
			{
				_result = _jurisdiction.GenerateLisPendens;
			}

			private void where_the_value_is_false()
			{
				_jurisdiction.GenerateLisPendens = false;
			}

			private void where_the_value_is_true()
			{
				_jurisdiction.GenerateLisPendens = true;
			}

			private void with_a_new_Jurisdiction()
			{
				_jurisdiction = new Jurisdiction();
			}
		}

		[TestFixture]
		public class When_asked_if_subjurisdictions_are_plaintiffs
		{
			private Jurisdiction _jurisdiction;
			private bool _result;

			[Test][Retry(2)]
			public void Given_a_Jurisdiction_where_the_value_is_false()
			{
				Test.Verify(
					with_a_new_Jurisdiction,
					where_the_value_is_false,
					when_asked_if_subjurisdictions_can_be_plaintiffs,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_a_Jurisdiction_where_the_value_is_true()
			{
				Test.Verify(
					with_a_new_Jurisdiction,
					where_the_value_is_true,
					when_asked_if_subjurisdictions_can_be_plaintiffs,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_a_new_Jurisdiction()
			{
				Test.Verify(
					with_a_new_Jurisdiction,
					when_asked_if_subjurisdictions_can_be_plaintiffs,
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

			private void when_asked_if_subjurisdictions_can_be_plaintiffs()
			{
				_result = _jurisdiction.SubjurisdictionsArePlaintiffs;
			}

			private void where_the_value_is_false()
			{
				_jurisdiction.SubjurisdictionsArePlaintiffs = false;
			}

			private void where_the_value_is_true()
			{
				_jurisdiction.SubjurisdictionsArePlaintiffs = true;
			}

			private void with_a_new_Jurisdiction()
			{
				_jurisdiction = new Jurisdiction();
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_subjurisdiction
		{
			private Jurisdiction _jurisdiction;
			private int _preCallSubjurisdictionCount;
			private Subjurisdiction _subjurisdiction;

			[SetUp]
			public void BeforeEachTest()
			{
				_jurisdiction = new Jurisdiction();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_subjurisdiction()
			{
				Test.Given(_jurisdiction)
					.When(Adding_a_subjurisdiction)
					.With(A_non_null_subjurisdiction)
					.Should(Add_the_subjurisdiction_to_the_subjurisdiction_list)
					.Should(Set_the_jurisdiction_property_to_the_containing_defendant)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_subjurisdiction()
			{
				Test.Given(_jurisdiction)
					.When(Adding_a_subjurisdiction)
					.With(A_null_subjurisdiction)
					.Should(Not_add_the_subjurisdiction_to_the_subjurisdiction_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_subjurisdiction_that_is_already_in_the_subjurisdiction_list()
			{
				Test.Given(_jurisdiction)
					.When(Adding_a_subjurisdiction)
					.With(A_non_null_subjurisdiction)
					.With(The_subjurisdiction_already_in_the_subjurisdiction_list)
					.Should(Not_add_the_subjurisdiction_to_the_subjurisdiction_list)
					.Verify();
			}

			private void A_non_null_subjurisdiction()
			{
				_subjurisdiction = new Subjurisdiction
					{
						SubjurisdictionCode = "code"
					};
			}

			private void A_null_subjurisdiction()
			{
				_subjurisdiction = null;
			}

			private void Add_the_subjurisdiction_to_the_subjurisdiction_list()
			{
				_jurisdiction.Subjurisdictions.Count.ShouldBeEqualTo(_preCallSubjurisdictionCount + 1);
			}

			private void Adding_a_subjurisdiction()
			{
				_preCallSubjurisdictionCount = _jurisdiction.Subjurisdictions.Count;
				_jurisdiction.Subjurisdictions.Add(_subjurisdiction);
			}

			private void Not_add_the_subjurisdiction_to_the_subjurisdiction_list()
			{
				_jurisdiction.Subjurisdictions.Count.ShouldBeEqualTo(_preCallSubjurisdictionCount);
			}

			private void Set_the_jurisdiction_property_to_the_containing_defendant()
			{
				_jurisdiction.Subjurisdictions.ForEach(x => x.Jurisdiction.ShouldBeSameInstanceAs(_jurisdiction));
			}

			private void The_subjurisdiction_already_in_the_subjurisdiction_list()
			{
				_jurisdiction.Subjurisdictions.Add(_subjurisdiction);
				_jurisdiction.Subjurisdictions.Count.ShouldBeEqualTo(1);
			}
		}

		[TestFixture]
		public class When_asked_to_add_an_entity
		{
			private Entity _entity;
			private Jurisdiction _jurisdiction;
			private int _preCallEntityCount;

			[SetUp]
			public void BeforeEachTest()
			{
				_jurisdiction = new Jurisdiction();
			}

			[Test][Retry(2)]
			public void Given_a_entity_that_is_already_in_the_entity_list()
			{
				Test.Given(_jurisdiction)
					.When(Adding_a_entity)
					.With(A_non_null_entity)
					.With(The_entity_already_in_the_entity_list)
					.Should(Not_add_the_entity_to_the_entity_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_entity()
			{
				Test.Given(_jurisdiction)
					.When(Adding_a_entity)
					.With(A_non_null_entity)
					.Should(Add_the_entity_to_the_entity_list)
					.Should(Set_the_jurisdiction_property_to_the_containing_defendant)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_entity()
			{
				Test.Given(_jurisdiction)
					.When(Adding_a_entity)
					.With(A_null_entity)
					.Should(Not_add_the_entity_to_the_entity_list)
					.Verify();
			}

			private void A_non_null_entity()
			{
				_entity = new Entity
					{
						EntityCode = "code"
					};
			}

			private void A_null_entity()
			{
				_entity = null;
			}

			private void Add_the_entity_to_the_entity_list()
			{
				_jurisdiction.Entities.Count.ShouldBeEqualTo(_preCallEntityCount + 1);
			}

			private void Adding_a_entity()
			{
				_preCallEntityCount = _jurisdiction.Entities.Count;
				_jurisdiction.Entities.Add(_entity);
			}

			private void Not_add_the_entity_to_the_entity_list()
			{
				_jurisdiction.Entities.Count.ShouldBeEqualTo(_preCallEntityCount);
			}

			private void Set_the_jurisdiction_property_to_the_containing_defendant()
			{
				_jurisdiction.Entities.ForEach(x => x.Jurisdiction.ShouldBeSameInstanceAs(_jurisdiction));
			}

			private void The_entity_already_in_the_entity_list()
			{
				_jurisdiction.Entities.Add(_entity);
				_jurisdiction.Entities.Count.ShouldBeEqualTo(1);
			}
		}
	}
}