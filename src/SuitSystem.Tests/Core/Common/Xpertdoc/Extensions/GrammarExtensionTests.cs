using System.Collections.Generic;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Tests.Core.Common.Xpertdoc.Extensions
{
	public class GrammarExtensionTests
	{
		[TestFixture]
		public class When_asked_to_choose_between_singular_or_plural_values
		{
			private const string Are = "are";
			private const string Is = "is";
			private List<string> _list;

			[SetUp]
			public void SetUp()
			{
				_list = new List<string>();
			}

			[Test][Retry(2)]
			public void Should_return_plural_value_if_the_list_contains_more_than_one_element()
			{
				_list.Add("One");
				_list.Add("Two");
				_list.ChooseSingularOrPlural(Is, Are).ShouldBeEqualTo(Are);
			}

			[Test][Retry(2)]
			public void Should_return_singular_and_plural_value_if_the_list_is_empty()
			{
				_list.ChooseSingularOrPlural(Is, Are).ShouldBeEqualTo(Is + "/" + Are);
			}

			[Test][Retry(2)]
			public void Should_return_singular_and_plural_value_if_the_list_is_null()
			{
				_list = null;
				_list.ChooseSingularOrPlural(Is, Are).ShouldBeEqualTo(Is + "/" + Are);
			}

			[Test][Retry(2)]
			public void Should_return_singular_value_if_the_list_contains_one_element()
			{
				_list.Add("One");
				_list.ChooseSingularOrPlural(Is, Are).ShouldBeEqualTo(Is);
			}
		}

		[TestFixture]
		public class When_asked_to_choose_between_singular_possessive_or_plural_possessive
		{
			private const string PluralPossessive = "Plaintiffs'";
			private const string SingularPossessive = "Plaintiff's";
			private List<string> _list;

			[SetUp]
			public void SetUp()
			{
				_list = new List<string>();
			}

			[Test][Retry(2)]
			public void Should_return_plural_possessive_value_if_the_list_contains_more_than_one_element()
			{
				_list.Add("One");
				_list.Add("Two");
				_list.ChoosePossessive(SingularPossessive, PluralPossessive).ShouldBeEqualTo(PluralPossessive);
			}

			[Test][Retry(2)]
			public void Should_return_singular_possessive_and_plural_possessive_value_if_the_list_is_empty()
			{
				_list.ChoosePossessive(SingularPossessive, PluralPossessive).ShouldBeEqualTo(SingularPossessive + "/" + PluralPossessive);
			}

			[Test][Retry(2)]
			public void Should_return_singular_possessive_and_plural_possessive_value_if_the_list_is_null()
			{
				_list = null;
				_list.ChoosePossessive(SingularPossessive, PluralPossessive).ShouldBeEqualTo(SingularPossessive + "/" + PluralPossessive);
			}

			[Test][Retry(2)]
			public void Should_return_singular_possessive_value_if_the_list_contains_one_element()
			{
				_list.Add("One");
				_list.ChoosePossessive(SingularPossessive, PluralPossessive).ShouldBeEqualTo(SingularPossessive);
			}
		}
	}
}