using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web;

namespace SuitSystem.Web.Tests
{
	[UsedImplicitly]
	public class PlaintiffsAddedToLockedCaseWarningMessageTests
	{
		[TestFixture]
		public class When_asked_to_create_the_message_text
		{
			private const string OriginalText = "Original.";
			private int _newPlaintiffCount;
			private string _result;

			[Test][Retry(2)]
			public void Given_multiple_plaintiffs_were_added__should_return_the_original_message_text_with_warning_to_amend_due_to_multiple_plaintiffs_added()
			{
				Test.Verify(
					with_multiple_plaintiffs_were_added,
					when_asked_to_create_the_message_text,
					should_return_the_original_message_text_with_warning_to_amend_due_to_multiple_plaintiffs_added
					);
			}

			[Test][Retry(2)]
			public void Given_no_plaintiffs_were_added__should_return_the_original_message_text()
			{
				Test.Verify(
					with_no_plaintiffs_added,
					when_asked_to_create_the_message_text,
					should_return_the_original_message_text
					);
			}

			[Test][Retry(2)]
			public void Given_one_plaintiff_was_added__should_return_the_original_message_text_with_warning_to_amend_due_to_1_plaintiff_added()
			{
				Test.Verify(
					with_one_plaintiff_was_added,
					when_asked_to_create_the_message_text,
					should_return_the_original_message_text_with_warning_to_amend_due_to_1_plaintiff_added
					);
			}

			private void should_return_the_original_message_text()
			{
				_result.ShouldBeEqualTo(OriginalText);
			}

			private void should_return_the_original_message_text_with_warning_to_amend_due_to_1_plaintiff_added()
			{
				_result.ShouldBeEqualTo(OriginalText + " Also note that 1 Plaintiff was just added to the case and it has already been filed so it should be amended.");
			}

			private void should_return_the_original_message_text_with_warning_to_amend_due_to_multiple_plaintiffs_added()
			{
				_result.ShouldBeEqualTo(OriginalText + " Also note that 2 Plaintiffs were just added to the case and it has already been filed so it should be amended.");
			}

			private void when_asked_to_create_the_message_text()
			{
				_result = PlaintiffsAddedToLockedCaseWarningMessage.Create(OriginalText, _newPlaintiffCount).Text;
			}

			private void with_multiple_plaintiffs_were_added()
			{
				_newPlaintiffCount = 2;
			}

			private void with_no_plaintiffs_added()
			{
				_newPlaintiffCount = 0;
			}

			private void with_one_plaintiff_was_added()
			{
				_newPlaintiffCount = 1;
			}
		}
	}
}