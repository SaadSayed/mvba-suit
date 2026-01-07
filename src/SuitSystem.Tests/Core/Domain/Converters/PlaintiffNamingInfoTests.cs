using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;

namespace SuitSystem.Tests.Core.Domain.Converters
{
	[UsedImplicitly]
	public class PlaintiffNamingInfoTests
	{
		[TestFixture]
		public class When_asked_if_two_PlaintiffNamingInfos_are_equal
		{
			private PlaintiffNamingInfo _other;
			private PlaintiffNamingInfo _plaintiffNamingInfo;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_plaintiffNamingInfo = new PlaintiffNamingInfo
					{
						IsSelfCollecting = true,
						JurisdictionPlaintiffName = "Foo",
						ProcessingSequence = 9,
						SubjurisdictionPlaintiffName = "Bar",
						SubjurisdictionsArePlaintiffs = true
					};

				_other = _plaintiffNamingInfo.MapTo<PlaintiffNamingInfo>();
			}

			[Test][Retry(2)]
			public void Given_the_only_difference_is_the_jurisdiction_plaintiff_name()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_having_a_different_jurisdiction_plaintiff_name_value,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_only_difference_is_the_processing_sequence()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_having_a_different_processing_sequence_value,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_only_difference_is_the_self_collecting_flag()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_having_a_different_self_collecting_value,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_only_difference_is_the_subjurisdiction_plaintiff_name()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_having_a_different_subjurisdiction_plaintiff_name_value,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_only_difference_is_the_subjurisdictions_are_plaintiffs_flag()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_having_a_different_subjurisdictions_are_plaintiffs_value,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_other_PlaintiffNamingInfo_is_a_different_object_with_the_same_field_values()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_being_a_different_object_with_the_same_field_values,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_true
					);
			}

			[Test][Retry(2)]
			public void Given_the_other_PlaintiffNamingInfo_is_null()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_being_null,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_other_PlaintiffNamingInfo_is_the_same_object()
			{
				Test.Verify(
					with_the_comparison_PlaintiffNamingInfo_being_the_same_object,
					when_asked_if_two_PlaintiffNamingInfos_are_equal,
					should_return_true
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

			private void when_asked_if_two_PlaintiffNamingInfos_are_equal()
			{
				_result = _plaintiffNamingInfo.Equals(_other);
			}

			private void with_the_comparison_PlaintiffNamingInfo_being_a_different_object_with_the_same_field_values()
			{
				_other = _plaintiffNamingInfo.MapTo<PlaintiffNamingInfo>();
			}

			private void with_the_comparison_PlaintiffNamingInfo_being_null()
			{
				_other = null;
			}

			private void with_the_comparison_PlaintiffNamingInfo_being_the_same_object()
			{
				_other = _plaintiffNamingInfo;
			}

			private void with_the_comparison_PlaintiffNamingInfo_having_a_different_jurisdiction_plaintiff_name_value()
			{
				_other.JurisdictionPlaintiffName = _plaintiffNamingInfo.JurisdictionPlaintiffName + 10;
			}

			private void with_the_comparison_PlaintiffNamingInfo_having_a_different_processing_sequence_value()
			{
				_other.ProcessingSequence = _plaintiffNamingInfo.ProcessingSequence + 10;
			}

			private void with_the_comparison_PlaintiffNamingInfo_having_a_different_self_collecting_value()
			{
				_other.IsSelfCollecting = !_plaintiffNamingInfo.IsSelfCollecting;
			}

			private void with_the_comparison_PlaintiffNamingInfo_having_a_different_subjurisdiction_plaintiff_name_value()
			{
				_other.SubjurisdictionPlaintiffName = _plaintiffNamingInfo.SubjurisdictionPlaintiffName + 10;
			}

			private void with_the_comparison_PlaintiffNamingInfo_having_a_different_subjurisdictions_are_plaintiffs_value()
			{
				_other.SubjurisdictionsArePlaintiffs = !_plaintiffNamingInfo.SubjurisdictionsArePlaintiffs;
			}
		}

		[TestFixture]
		public class When_asked_to_determine_the_Plaintiff_name
		{
			private string _jurisdictionPlaintiffName;
			private PlaintiffNamingInfo _plaintiffNamingInfo;
			private string _result;
			private string _subjurisdictionPlaintiffName;

			[SetUp]
			public void BeforeEachTest()
			{
				_subjurisdictionPlaintiffName = "Subj";
				_jurisdictionPlaintiffName = "Jur";
				_plaintiffNamingInfo = new PlaintiffNamingInfo
					{
						SubjurisdictionPlaintiffName = _subjurisdictionPlaintiffName,
						JurisdictionPlaintiffName = _jurisdictionPlaintiffName
					};
			}

			[Test][Retry(2)]
			public void Given_the_subjurisdictions_are_plaintiffs_flag_is_false()
			{
				Test.Verify(
					with_subjurisdictions_are_plaintiffs_flag_set_to_false,
					when_asked_to_determine_the_Plaintiff_name,
					should_return_the_jurisdiction_suit_name
					);
			}

			[Test][Retry(2)]
			public void Given_the_subjurisdictions_are_plaintiffs_flag_is_true()
			{
				Test.Verify(
					with_subjurisdictions_are_plaintiffs_flag_set_to_true,
					when_asked_to_determine_the_Plaintiff_name,
					should_return_the_subjurisdiction_suit_name
					);
			}

			private void should_return_the_jurisdiction_suit_name()
			{
				_result.ShouldBeEqualTo(_jurisdictionPlaintiffName);
			}

			private void should_return_the_subjurisdiction_suit_name()
			{
				_result.ShouldBeEqualTo(_subjurisdictionPlaintiffName);
			}

			private void when_asked_to_determine_the_Plaintiff_name()
			{
				_result = _plaintiffNamingInfo.GetPlaintiffName();
			}

			private void with_subjurisdictions_are_plaintiffs_flag_set_to_false()
			{
				_plaintiffNamingInfo.SubjurisdictionsArePlaintiffs = false;
			}

			private void with_subjurisdictions_are_plaintiffs_flag_set_to_true()
			{
				_plaintiffNamingInfo.SubjurisdictionsArePlaintiffs = true;
			}
		}

		[TestFixture]
		public class When_asked_to_map_the_plaintiff_naming_info
		{
			private string _plaintiffLongName;
			private int _processingSequence;
			private PlaintiffNamingInfo _result;
			private Subjurisdiction _subjurisdiction;
			private string _suitName;

			[SetUp]
			public void BeforeEachTest()
			{
				_subjurisdiction = new Subjurisdiction
					{
						Jurisdiction = new Jurisdiction()
					};
			}

			[Test][Retry(2)]
			public void Given_a_jurisdiction_indicating_that_its_subjurisdictions_are_not_plaintiffs()
			{
				Test.Verify(
					with_jurisdiction_indicating_that_its_subjurisdictions_are_not_plaintiffs,
					when_asked_to_build_the_plaintiff_naming_info,
					subjurisdictions_are_plaintiffs_flag_should_false
					);
			}

			[Test][Retry(2)]
			public void Given_a_jurisdiction_indicating_that_its_subjurisdictions_are_plaintiffs()
			{
				Test.Verify(
					with_jurisdiction_indicating_that_its_subjurisdictions_are_plaintiffs,
					when_asked_to_build_the_plaintiff_naming_info,
					subjurisdictions_are_plaintiffs_flag_should_true
					);
			}

			[Test][Retry(2)]
			public void Given_a_jurisdiction_plaintiff_name()
			{
				Test.Verify(
					with_a_jurisdiction_plaintiff_name,
					when_asked_to_build_the_plaintiff_naming_info,
					jurisdiction_plaintiff_name_should_contain_the_correct_value
					);
			}

			[Test][Retry(2)]
			public void Given_a_subjurisdiction_processing_sequence()
			{
				Test.Verify(
					with_a_subjurisdiction_processing_sequence,
					when_asked_to_build_the_plaintiff_naming_info,
					subjurisdiction_processing_sequence_should_contain_the_correct_value
					);
			}

			[Test][Retry(2)]
			public void Given_a_subjurisdiction_suit_name()
			{
				Test.Verify(
					with_a_subjurisdiction_suit_name,
					when_asked_to_build_the_plaintiff_naming_info,
					subjurisdiction_plaintiff_name_should_contain_the_correct_value
					);
			}

			[Test][Retry(2)]
			public void Given_the_subjurisdiction_is_not_self_collecting()
			{
				Test.Verify(
					with_self_collecting_set_to_false,
					when_asked_to_build_the_plaintiff_naming_info,
					self_collecting_flag_should_false
					);
			}

			[Test][Retry(2)]
			public void Given_the_subjurisdiction_is_self_collecting()
			{
				Test.Verify(
					with_self_collecting_set_to_true,
					when_asked_to_build_the_plaintiff_naming_info,
					self_collecting_flag_should_true
					);
			}

			private void jurisdiction_plaintiff_name_should_contain_the_correct_value()
			{
				_result.JurisdictionPlaintiffName.ShouldBeEqualTo(_plaintiffLongName);
			}

			private void self_collecting_flag_should_false()
			{
				_result.IsSelfCollecting.ShouldBeFalse();
			}

			private void self_collecting_flag_should_true()
			{
				_result.IsSelfCollecting.ShouldBeTrue();
			}

			private void subjurisdiction_plaintiff_name_should_contain_the_correct_value()
			{
				_result.SubjurisdictionPlaintiffName.ShouldBeEqualTo(_suitName);
			}

			private void subjurisdiction_processing_sequence_should_contain_the_correct_value()
			{
				_result.ProcessingSequence.ShouldBeEqualTo(_processingSequence);
			}

			private void subjurisdictions_are_plaintiffs_flag_should_false()
			{
				_result.SubjurisdictionsArePlaintiffs.ShouldBeFalse();
			}

			private void subjurisdictions_are_plaintiffs_flag_should_true()
			{
				_result.SubjurisdictionsArePlaintiffs.ShouldBeTrue();
			}

			private void when_asked_to_build_the_plaintiff_naming_info()
			{
				_result = new PlaintiffNamingInfo(_subjurisdiction);
			}

			private void with_a_jurisdiction_plaintiff_name()
			{
				_plaintiffLongName = "bar";
				_subjurisdiction.Jurisdiction.PlaintiffLongName = _plaintiffLongName;
			}

			private void with_a_subjurisdiction_processing_sequence()
			{
				_subjurisdiction.Jurisdiction.SubjurisdictionsArePlaintiffs = true;
				_processingSequence = 9;
				_subjurisdiction.DisplayOrderNumber = _processingSequence;
			}

			private void with_a_subjurisdiction_suit_name()
			{
				_suitName = "foo";
				_subjurisdiction.SuitName = _suitName;
			}

			private void with_jurisdiction_indicating_that_its_subjurisdictions_are_not_plaintiffs()
			{
				_subjurisdiction.Jurisdiction.SubjurisdictionsArePlaintiffs = false;
			}

			private void with_jurisdiction_indicating_that_its_subjurisdictions_are_plaintiffs()
			{
				_subjurisdiction.Jurisdiction.SubjurisdictionsArePlaintiffs = true;
			}

			private void with_self_collecting_set_to_false()
			{
				_subjurisdiction.SelfCollect = false;
			}

			private void with_self_collecting_set_to_true()
			{
				_subjurisdiction.SelfCollect = true;
			}
		}
	}
}