using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Uploads;

namespace SuitSystem.Tests.Core.Service.Uploads
{
	public class FileDetailTests
	{
		[TestFixture]
		public class When_asked_if_the_file_name_contains_the_control_number_or_cause_number
		{
			[Test][Retry(2)]
			public void Given_the_file_name_contains_the_cause_number_lowercased__should_return_true()
			{
				var fileDetail = new FileDetail
				                 {
					                 name = "abc"
				                 };
				var @case = new Case
				            {
					            ControlNumber = "AAA",
					            CauseNumber = "ABC"
				            };
				var result = fileDetail.FileNameContainsControlNumberOrCauseNumber(@case);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_file_name_contains_the_cause_number_uppercased__should_return_true()
			{
				var fileDetail = new FileDetail
				                 {
					                 name = "ABC"
				                 };
				var @case = new Case
				            {
					            ControlNumber = "AAA",
					            CauseNumber = "abc"
				            };
				var result = fileDetail.FileNameContainsControlNumberOrCauseNumber(@case);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_file_name_contains_the_control_number_lowercased__should_return_true()
			{
				var fileDetail = new FileDetail
				                 {
					                 name = "abc"
				                 };
				var @case = new Case
				            {
					            ControlNumber = "ABC",
					            CauseNumber = "BBB"
				            };
				var result = fileDetail.FileNameContainsControlNumberOrCauseNumber(@case);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_file_name_contains_the_control_number_uppercased__should_return_true()
			{
				var fileDetail = new FileDetail
				                 {
					                 name = "ABC"
				                 };
				var @case = new Case
				            {
					            ControlNumber = "abc",
					            CauseNumber = "BBB"
				            };
				var result = fileDetail.FileNameContainsControlNumberOrCauseNumber(@case);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_file_name_does_not_contain_the_control_number_and_the_cause_number_is_null__should_return_false()
			{
				var fileDetail = new FileDetail
				                 {
					                 name = "abc"
				                 };
				var @case = new Case
				            {
					            ControlNumber = "AAA",
					            CauseNumber = null
				            };
				var result = fileDetail.FileNameContainsControlNumberOrCauseNumber(@case);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_file_name_does_not_contain_the_control_number_or_cause_number__should_return_false()
			{
				var fileDetail = new FileDetail
				                 {
					                 name = "abc"
				                 };
				var @case = new Case
				            {
					            ControlNumber = "AAA",
					            CauseNumber = "BBB"
				            };
				var result = fileDetail.FileNameContainsControlNumberOrCauseNumber(@case);
				result.ShouldBeFalse();
			}
		}
	}
}