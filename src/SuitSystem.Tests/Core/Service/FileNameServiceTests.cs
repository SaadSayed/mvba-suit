using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class FileNameServiceTests
	{
		[TestFixture]
		public class When_asked_to_clean_a_file_name
		{
			[Test][Retry(2)]
			public void Given_a_string_that_contains_characters_that_cannot_be_used_in_file_names__should_remove_those_characters()
			{
				var input = "foo" + new string(Path.GetInvalidFileNameChars()) + "bar";
				var result = GetValidFileName.CleanFileName(input);
				result.ShouldBeEqualTo("foobar");
			}
		}
	}
}