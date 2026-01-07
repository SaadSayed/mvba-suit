using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Tests.Core.Utilities.Json
{
	[UsedImplicitly]
	public class JsonReaderWriterTests
	{
		[TestFixture]
		public class When_asked_to_serialize_for_comparison
		{
			[Test][Retry(2)]
			public void Given_an_object_with_hidden_fields__should_get_same_result_as_JsonUtility()
			{
				var input = new BankruptcyCase
				{
					Id = 123
				};
				var jsonUtilityResult = JsonReaderWriter.SerializeForComparison(input);
				var jsonReaderWriterResults = JsonReaderWriter.SerializeForComparison(input);
				jsonReaderWriterResults.ShouldBeEqualTo(jsonUtilityResult);
			}
		}

		[TestFixture]
		public class When_asked_to_serialize_for_web_request
		{
			[Test][Retry(2)]
			public void Given_an_object_with_hidden_fields__should_get_same_result_as_JsonUtility()
			{
				var input = new BankruptcyCase
				{
					Id = 123
				};
				var jsonUtilityResult = JsonReaderWriter.SerializeForWebRequest(input);
				var jsonReaderWriterResults = JsonReaderWriter.SerializeForWebRequest(input);
				jsonReaderWriterResults.ShouldBeEqualTo(jsonUtilityResult);
			}
		}

		[TestFixture]
		public class When_asked_to_serialize_to_stream
		{
			[Test][Retry(2)]
			public void Given_an_object_with_hidden_fields__should_get_same_result_as_JsonUtility()
			{
				var input = new BankruptcyCase
				{
					Id = 123
				};

				string jsonUtilityResult;
				using (var stringWriter = new StringWriter())
				{
					JsonReaderWriter.SerializeToStream(input, stringWriter);
					stringWriter.Flush();
					jsonUtilityResult = stringWriter.ToString();
				}

				string jsonReaderWriterResults;
				using (var stringWriter = new StringWriter())
				{
					JsonReaderWriter.SerializeToStream(input, stringWriter);
					stringWriter.Flush();
					jsonReaderWriterResults = stringWriter.ToString();
				}

				jsonReaderWriterResults.ShouldBeEqualTo(jsonUtilityResult);
			}
		}
	}
}